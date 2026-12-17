
import { DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';

import { CatalogService } from '../catalog.service';
import {
  CourseDetail,
  ExamType,
  PopularResource,
  PagedResult,
  ResourceListItem,
  ResourceType,
} from '../catalog.models';

@Component({
  selector: 'app-course-page',
  imports: [MatCardModule, DatePipe],
  templateUrl: './course-page.html',
})
export class CoursePage implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly catalogService = inject(CatalogService);

  readonly course = signal<CourseDetail | null>(null);

  readonly resources = signal<ResourceListItem[]>([]);
  readonly popularResources = signal<PopularResource[]>([]);

  readonly loadingCourse = signal(true);
  readonly loadingResources = signal(false);
  readonly loadingPopular = signal(false);

  readonly following = signal(false);
  readonly followLoading = signal(false);

  readonly error = signal<string | null>(null);
  readonly resourceError = signal<string | null>(null);
  readonly popularError = signal<string | null>(null);

  readonly totalResources = signal(0);
  readonly currentPage = signal(1);
  readonly pageSize = 20;

  readonly popularCurrentPage = signal(1);
  readonly totalPopularResources = signal(0);
  readonly popularPageSize = 20;

  readonly selectedType = signal<ResourceType | undefined>(undefined);
  readonly selectedExamType = signal<ExamType | undefined>(undefined);
  readonly selectedYear = signal<number | undefined>(undefined);
  readonly searchQuery = signal('');

  private courseId = '';

  ngOnInit(): void {
    this.courseId = this.route.snapshot.paramMap.get('id') ?? '';

    if (!this.courseId) {
      this.error.set('Course ID not found.');
      this.loadingCourse.set(false);
      return;
    }

    this.loadCourse();
    this.loadResources();
    this.loadPopularResources();
  }

  /** Load course details. */
  loadCourse(): void {
    this.loadingCourse.set(true);
    this.error.set(null);

    this.catalogService.getCourse(this.courseId).subscribe({
      next: (data) => {
        this.course.set(data);
        this.following.set(data.isFollowing);
        this.loadingCourse.set(false);
      },
      error: () => {
        this.error.set('Unable to load course details. Please try again.');
        this.loadingCourse.set(false);
      },
    });
  }

  /** Load approved resources with filters and pagination. */
  loadResources(): void {
    this.loadingResources.set(true);
    this.resourceError.set(null);

    this.catalogService.getResources(this.courseId, {
      type: this.selectedType(),
      examType: this.selectedExamType(),
      year: this.selectedYear(),
      q: this.searchQuery().trim() || undefined,
      page: this.currentPage(),
      pageSize: this.pageSize,
    }).subscribe({
      next: (result: PagedResult<ResourceListItem>) => {
        this.resources.set(result.items);
        this.totalResources.set(result.total);
        this.loadingResources.set(false);
      },
      error: () => {
        this.resourceError.set('Unable to load resources. Please try again.');
        this.loadingResources.set(false);
      },
    });
  }

  /** Load popular resources for this course. */
  loadPopularResources(): void {
    this.loadingPopular.set(true);
    this.popularError.set(null);

    this.catalogService.getPopularResources(
      this.courseId,
      this.popularCurrentPage(),
      this.popularPageSize,
    ).subscribe({
      next: (result: PagedResult<PopularResource>) => {
        this.popularResources.set(result.items);
        this.totalPopularResources.set(result.total);
        this.loadingPopular.set(false);
      },
      error: () => {
        this.popularError.set('Unable to load popular resources.');
        this.loadingPopular.set(false);
      },
    });
  }

  /** Move to another popular resources page. */
  goToPopularPage(page: number): void {
    const totalPages = this.totalPopularPages;

    if (
      page < 1 ||
      page > totalPages ||
      page === this.popularCurrentPage()
    ) {
      return;
    }

    this.popularCurrentPage.set(page);
    this.loadPopularResources();
  }

  /** Navigate to resource details. */
  openResource(resourceId: string): void {
    void this.router.navigate(['/resources', resourceId]);
  }

  /** Follow or unfollow this course. */
  toggleFollow(): void {
    if (this.followLoading()) return;

    this.followLoading.set(true);

    const request = this.following()
      ? this.catalogService.unfollowCourse(this.courseId)
      : this.catalogService.followCourse(this.courseId);

    request.subscribe({
      next: () => {
        const wasFollowing = this.following();
        this.following.set(!wasFollowing);

        this.course.update(course =>
          course
            ? {
                ...course,
                isFollowing: !wasFollowing,
                followerCount: course.followerCount +
                  (wasFollowing ? -1 : 1),
              }
            : null
        );

        this.followLoading.set(false);
      },
      error: () => {
        this.followLoading.set(false);
      },
    });
  }

  /** Apply resource type filter. */
  setType(type: ResourceType | undefined): void {
    this.selectedType.set(type);
    this.resetAndLoadResources();
  }

  /** Apply exam type filter. */
  setExamType(examType: ExamType | undefined): void {
    this.selectedExamType.set(examType);
    this.resetAndLoadResources();
  }

  /** Apply year filter. */
  setYear(year: number | undefined): void {
    this.selectedYear.set(year);
    this.resetAndLoadResources();
  }

  /** Update search query. */
  setSearchQuery(query: string): void {
    this.searchQuery.set(query);
    this.resetAndLoadResources();
  }

  /** Clear all resource filters. */
  clearFilters(): void {
    this.selectedType.set(undefined);
    this.selectedExamType.set(undefined);
    this.selectedYear.set(undefined);
    this.searchQuery.set('');
    this.resetAndLoadResources();
  }

  /** Move to another resource page. */
  goToPage(page: number): void {
    const totalPages = Math.ceil(this.totalResources() / this.pageSize);

    if (page < 1 || page > totalPages || page === this.currentPage()) {
      return;
    }

    this.currentPage.set(page);
    this.loadResources();
  }

  /** Reset pagination and reload resources after filter changes. */
  private resetAndLoadResources(): void {
    this.currentPage.set(1);
    this.loadResources();
  }

  get totalPages(): number {
    return Math.ceil(this.totalResources() / this.pageSize);
  }

  get totalPopularPages(): number {
    return Math.ceil(
      this.totalPopularResources() / this.popularPageSize,
    );
  }
}
