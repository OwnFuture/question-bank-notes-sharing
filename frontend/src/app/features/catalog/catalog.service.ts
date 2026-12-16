
import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import {
  Course,
  CourseDetail,
  CreateCourseRequest,
  CreateSemesterRequest,
  ExamType,
  FollowedCourse,
  PagedResult,
  PopularResource,
  ResourceListItem,
  ResourceType,
  Semester,
  SemesterNode,
  UpdateCourseRequest,
  UpdateSemesterRequest
} from './catalog.models';

@Injectable({ providedIn: 'root' })
export class CatalogService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.apiUrl;

  /** CAT-02: Get all semesters and their courses. */
  getCatalog() {
    return this.http.get<SemesterNode[]>(`${this.baseUrl}/catalog`);
  }

  /** Get course page header information. */
  getCourse(id: string) {
    return this.http.get<CourseDetail>(`${this.baseUrl}/courses/${id}`);
  }

  /** CAT-01: Create a course (Admin only). */
  createCourse(request: CreateCourseRequest) {
    return this.http.post<Course>(
      `${this.baseUrl}/admin/courses`,
      request
    );
  }

  /** CAT-01: Update a course (Admin only). */
  updateCourse(id: string, request: UpdateCourseRequest) {
    return this.http.put<Course>(
      `${this.baseUrl}/admin/courses/${id}`,
      request
    );
  }

  /** CAT-01: Create a semester (Admin only). */
  createSemester(request: CreateSemesterRequest) {
    return this.http.post<Semester>(
      `${this.baseUrl}/admin/semesters`,
      request
    );
  }

  /** CAT-01: Update a semester (Admin only). */
  updateSemester(id: string, request: UpdateSemesterRequest) {
    return this.http.put<Semester>(
      `${this.baseUrl}/admin/semesters/${id}`,
      request
    );
  }

  /** BRW-01, BRW-02: Browse approved resources of a course. */
  getResources(
    courseId: string,
    filters?: {
      type?: ResourceType;
      examType?: ExamType;
      year?: number;
      q?: string;
      page?: number;
      pageSize?: number;
    }
  ) {
    const params: Record<string, string | number> = {
      courseId,
      page: filters?.page ?? 1,
      pageSize: filters?.pageSize ?? 20,
    };

    if (filters?.type !== undefined) params['type'] = filters.type;
    if (filters?.examType !== undefined) params['examType'] = filters.examType;
    if (filters?.year !== undefined) params['year'] = filters.year;
    if (filters?.q) params['q'] = filters.q;

    return this.http.get<PagedResult<ResourceListItem>>(
      `${this.baseUrl}/resources`,
      { params }
    );
  }

  /** FOL-01: Follow a course (Student only). */
  followCourse(id: string) {
    return this.http.put<void>(
      `${this.baseUrl}/courses/${id}/follow`,
      null
    );
  }

  /** FOL-01: Unfollow a course (Student only). */
  unfollowCourse(id: string) {
    return this.http.delete<void>(
      `${this.baseUrl}/courses/${id}/follow`
    );
  }

  /** FOL-01: Get followed courses (Student only). */
  getFollowedCourses() {
    return this.http.get<FollowedCourse[]>(
      `${this.baseUrl}/courses/followed`
    );
  }

  /** FOL-01: Get newest approved resources from followed courses. */
  getFollowedFeed(page = 1, pageSize = 20) {
    return this.http.get<PagedResult<ResourceListItem>>(
      `${this.baseUrl}/courses/followed/feed`,
      { params: { page, pageSize } }
    );
  }

  /** VOTE-02: Get popular resources of a course. */
  getPopularResources(id: string, page = 1, pageSize = 20) {
    return this.http.get<PagedResult<PopularResource>>(
      `${this.baseUrl}/courses/${id}/popular`,
      { params: { page, pageSize } }
    );
  }
}
