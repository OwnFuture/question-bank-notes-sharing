
import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  LoginRequest,
  LoginResponse,
  RegisterRequest,
  Role,
  UserInfo
} from './auth.models';

const STORAGE_KEY = 'qb.session';

interface Session {
  token: string;
  expiresAt: string;
  user: UserInfo;
}

/** The layout already uses user(), role(), canModerate() and logout(). */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly baseUrl = `${environment.apiUrl}/auth`;
  private readonly session = signal<Session | null>(null);

  readonly user = computed(() => this.session()?.user ?? null);
  readonly token = computed(() => this.session()?.token ?? null);
  readonly isLoggedIn = computed(() => this.session() !== null);
  readonly role = computed<Role | null>(() => this.session()?.user.role ?? null);
  readonly canModerate = computed(
    () => this.role() === 'Moderator' || this.role() === 'Admin'
  );

  constructor() {
    this.restoreSession();
  }

  /** AUTH-01: Login using email or roll number and password. */
  login(request: LoginRequest) {
    return this.http
      .post<LoginResponse>(`${this.baseUrl}/login`, request)
      .pipe(tap(response => this.saveSession(response)));
  }

  /** AUTH-02: Register a new student account. */
  register(request: RegisterRequest) {
    return this.http
      .post<LoginResponse>(`${this.baseUrl}/register`, request)
      .pipe(tap(response => this.saveSession(response)));
  }

  private saveSession(response: LoginResponse): void {
    const session: Session = {
      token: response.token,
      expiresAt: response.expiresAt,
      user: response.user
    };

    this.session.set(session);
    localStorage.setItem(STORAGE_KEY, JSON.stringify(session));
  }

  /** Restore a valid session when the application starts. */
  private restoreSession(): void {
    const storedSession = localStorage.getItem(STORAGE_KEY);

    if (!storedSession) {
      return;
    }

    try {
      const session = JSON.parse(storedSession) as Session;
      const expiryTime = new Date(session.expiresAt).getTime();

      if (
        !session.token ||
        !session.user ||
        !session.expiresAt ||
        !Number.isFinite(expiryTime) ||
        expiryTime <= Date.now()
      ) {
        localStorage.removeItem(STORAGE_KEY);
        return;
      }

      this.session.set(session);
    } catch {
      localStorage.removeItem(STORAGE_KEY);
    }
  }

  logout(): void {
    localStorage.removeItem(STORAGE_KEY);
    this.session.set(null);
    this.router.navigateByUrl('/login');
  }

  hasRole(...roles: Role[]): boolean {
    const role = this.role();
    return role !== null && roles.includes(role);
  }
}
