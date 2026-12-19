
import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  AdminUserDto,
  ModeratorDto,
  SetModeratorCoursesRequest,
} from './admin.models';

import { PagedResult } from '../catalog/catalog.models';

@Injectable({ providedIn: 'root' })
export class AdminService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/admin`;

  // ADMIN-01: Search users with pagination
  searchUsers(
    query: string | null = null,
    page = 1,
    pageSize = 20,
  ): Observable<PagedResult<AdminUserDto>> {
    let params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize);

    if (query?.trim()) {
      params = params.set('q', query.trim());
    }

    return this.http.get<PagedResult<AdminUserDto>>(
      `${this.baseUrl}/users`,
      { params },
    );
  }

  // ADMIN-02: Get all moderators and their assigned courses
  getModerators(): Observable<ModeratorDto[]> {
    return this.http.get<ModeratorDto[]>(
      `${this.baseUrl}/moderators`,
    );
  }

  // ADMIN-03: Replace a moderator's complete course assignment
  setModeratorCourses(
    userId: string,
    request: SetModeratorCoursesRequest,
  ): Observable<ModeratorDto> {
    return this.http.put<ModeratorDto>(
      `${this.baseUrl}/moderators/${userId}/courses`,
      request,
    );
  }
}
