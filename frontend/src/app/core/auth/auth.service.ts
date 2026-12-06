import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { environment } from '../../../environments/environment';
import { Role, UserInfo } from './auth.models';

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
  readonly canModerate = computed(() => this.role() === 'Moderator' || this.role() === 'Admin');

  // TODO (AUTH-01): login(request) -> POST /auth/login; save the session (signal + localStorage).
  // TODO (AUTH-02): register(request) -> POST /auth/register.
  // TODO: restore the session from localStorage on startup (ignore expired tokens).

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
