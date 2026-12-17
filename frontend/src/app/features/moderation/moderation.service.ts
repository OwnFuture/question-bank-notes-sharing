import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { PagedResult } from '../catalog/catalog.models';

import {
  QueueItemDto,
  RejectRequest,
  ReviewResultDto,
  UpdateResourceRequest,
} from './moderation.models';

@Injectable({ providedIn: 'root' })
export class ModerationService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/moderation`;

  // MOD-01: Get pending moderation queue
  getQueue(
    page = 1,
    pageSize = 20,
  ): Observable<PagedResult<QueueItemDto>> {
    const params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize);

    return this.http.get<PagedResult<QueueItemDto>>(
      `${this.baseUrl}/queue`,
      { params },
    );
  }

  // MOD-02: Approve a resource
  approveResource(id: string): Observable<ReviewResultDto> {
    return this.http.post<ReviewResultDto>(
      `${this.baseUrl}/${id}/approve`,
      {},
    );
  }

  // MOD-02: Reject a resource with a mandatory reason
  rejectResource(
    id: string,
    request: RejectRequest,
  ): Observable<ReviewResultDto> {
    return this.http.post<ReviewResultDto>(
      `${this.baseUrl}/${id}/reject`,
      request,
    );
  }

  // MOD-03: Update resource details
  updateResource(
    id: string,
    request: UpdateResourceRequest,
  ): Observable<ReviewResultDto> {
    return this.http.put<ReviewResultDto>(
      `${this.baseUrl}/${id}`,
      request,
    );
  }
}