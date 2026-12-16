import {
  HttpClient,
  HttpEvent,
  HttpParams,
  HttpResponse,
} from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import {
  ExamType,
  MyResourceDto,
  PagedResult,
  ResourceListItem,
  ResourceType,
} from '../catalog/catalog.models';

export interface ResourceSearchParams {
  courseId?: string;
  q?: string;
  type?: ResourceType;
  examType?: ExamType;
  year?: number;
  page?: number;
  pageSize?: number;
}

export interface UploadResourceRequest {
  file: File;
  courseId: string;
  type: ResourceType;
  examType?: ExamType;
  year: number;
  title: string;
  description?: string;
  tags?: string[];
}

export interface UploadResourceResult {
  id: string;
  status: number;
}

export interface ResourceDetailDto {
  id: string;
  courseId: string;
  courseCode: string;
  courseTitle: string;
  type: ResourceType;
  examType: ExamType | null;
  year: number;
  title: string;
  description: string | null;
  tags: string[];
  originalName: string;
  contentType: string;
  sizeBytes: number;
  uploaderName: string;
  status: number;
  rejectReason: string | null;
  upvoteCount: number;
  downloadCount: number;
  hasUpvoted: boolean;
  createdAt: string;
}

export interface VoteToggleResultDto {
  hasUpvoted: boolean;
  upvoteCount: number;
}

@Injectable({ providedIn: 'root' })
export class ResourceService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/resources`;

  searchResources(
    filters: ResourceSearchParams = {},
  ): Observable<PagedResult<ResourceListItem>> {
    let params = new HttpParams();

    if (filters.courseId) {
      params = params.set('courseId', filters.courseId);
    }

    if (filters.q?.trim()) {
      params = params.set('q', filters.q.trim());
    }

    if (filters.type !== undefined) {
      params = params.set('type', filters.type);
    }

    if (filters.examType !== undefined) {
      params = params.set('examType', filters.examType);
    }

    if (filters.year !== undefined) {
      params = params.set('year', filters.year);
    }

    if (filters.page !== undefined) {
      params = params.set('page', filters.page);
    }

    if (filters.pageSize !== undefined) {
      params = params.set('pageSize', filters.pageSize);
    }

    return this.http.get<PagedResult<ResourceListItem>>(
      this.baseUrl,
      { params },
    );
  }

  getMyUploads(
    page = 1,
    pageSize = 20,
  ): Observable<PagedResult<MyResourceDto>> {
    const params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize);

    return this.http.get<PagedResult<MyResourceDto>>(
      `${this.baseUrl}/mine`,
      { params },
    );
  }

  getResourceDetail(id: string): Observable<ResourceDetailDto> {
    return this.http.get<ResourceDetailDto>(
      `${this.baseUrl}/${id}`,
    );
  }

  downloadResource(id: string): Observable<HttpResponse<Blob>> {
    return this.http.get(
      `${this.baseUrl}/${id}/download`,
      {
        observe: 'response',
        responseType: 'blob',
      },
    );
  }

  toggleVote(id: string): Observable<VoteToggleResultDto> {
    return this.http.put<VoteToggleResultDto>(
      `${this.baseUrl}/${id}/vote`,
      {},
    );
  }

  deleteResource(id: string): Observable<void> {
    return this.http.delete<void>(
      `${this.baseUrl}/${id}`,
    );
  }

  uploadResource(
    request: UploadResourceRequest,
  ): Observable<HttpEvent<UploadResourceResult>> {
    const formData = new FormData();

    formData.append('File', request.file);
    formData.append('CourseId', request.courseId);
    formData.append('Type', String(request.type));
    formData.append('Year', String(request.year));
    formData.append('Title', request.title.trim());

    if (request.examType !== undefined) {
      formData.append('ExamType', String(request.examType));
    }

    if (request.description?.trim()) {
      formData.append('Description', request.description.trim());
    }

    request.tags?.forEach((tag) => {
      if (tag.trim()) {
        formData.append('Tags', tag.trim());
      }
    });

    return this.http.post<UploadResourceResult>(
      this.baseUrl,
      formData,
      {
        observe: 'events',
        reportProgress: true,
      },
    );
  }
}