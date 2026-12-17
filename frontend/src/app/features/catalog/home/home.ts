
import { Component, inject, OnInit, signal, computed } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { AuthService } from '../../../core/auth/auth.service';
import { CatalogService } from '../catalog.service';
import {
  FollowedCourse,
  ResourceListItem,
  SemesterNode,
} from '../catalog.models';

@Component({
  selector: 'app-home',
  imports: [MatCardModule],
  templateUrl: './home.html',
})
export class Home implements OnInit {
  private readonly catalogService = inject(CatalogService);
  private readonly auth = inject(AuthService);

  readonly isStudent = computed(() => this.auth.role() === 'Student');

  readonly semesters = signal<SemesterNode[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  readonly followedCourses = signal<FollowedCourse[]>([]);
  readonly loadingFollowed = signal(false);
  readonly followedError = signal<string | null>(null);

  readonly followedFeed = signal<ResourceListItem[]>([]);
  readonly loadingFeed = signal(false);
  readonly feedError = signal<string | null>(null);

  readonly feedPage = signal(1);
  readonly feedPageSize = 10;
  readonly feedTotal = signal(0);

  get totalFeedPages(): number {
    return Math.ceil(this.feedTotal() / this.feedPageSize);
  }

  ngOnInit(): void {
    this.loadCatalog();

    if (this.isStudent()) {
      this.loadFollowedCourses();
      this.loadFollowedFeed();
    }
  }

  loadCatalog(): void {
    this.loading.set(true);
    this.error.set(null);

    this.catalogService.getCatalog().subscribe({
      next: (data) => {
        this.semesters.set(data);
        this.loading.set(false);
      },
      error: () => {
        this.error.set(
          'Unable to load semesters and courses. Please try again.',
        );
        this.loading.set(false);
      },
    });
  }

  loadFollowedCourses(): void {
    if (!this.isStudent()) return;

    this.loadingFollowed.set(true);
    this.followedError.set(null);

    this.catalogService.getFollowedCourses().subscribe({
      next: (data) => {
        this.followedCourses.set(data);
        this.loadingFollowed.set(false);
      },
      error: () => {
        this.followedError.set(
          'Unable to load followed courses. Please try again.',
        );
        this.loadingFollowed.set(false);
      },
    });
  }

  loadFollowedFeed(): void {
    if (!this.isStudent()) return;

    this.loadingFeed.set(true);
    this.feedError.set(null);

    this.catalogService.getFollowedFeed(
      this.feedPage(),
      this.feedPageSize,
    ).subscribe({
      next: (result) => {
        this.followedFeed.set(result.items);
        this.feedTotal.set(result.total);
        this.loadingFeed.set(false);
      },
      error: () => {
        this.feedError.set(
          'Unable to load new resources from followed courses. Please try again.',
        );
        this.loadingFeed.set(false);
      },
    });
  }

  goToFeedPage(page: number): void {
    if (
      page < 1 ||
      page > this.totalFeedPages ||
      page === this.feedPage()
    ) {
      return;
    }

    this.feedPage.set(page);
    this.loadFollowedFeed();
  }
}
