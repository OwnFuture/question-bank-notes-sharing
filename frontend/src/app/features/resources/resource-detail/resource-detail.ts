
import {
  Component,
  effect,
  inject,
  input,
  OnDestroy,
} from '@angular/core';
import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { Subject, takeUntil } from 'rxjs';

import { AuthService } from '../../../core/auth/auth.service';
import {
  ExamType,
  ResourceStatus,
  ResourceType,
} from '../../catalog/catalog.models';
import {
  ResourceDetailDto,
  ResourceService,
} from '../resource.service';
import { saveBlobResponse } from '../../../shared/save-blob';

@Component({
  selector: 'app-resource-detail',
  imports: [
    DatePipe,
    MatCardModule,
    MatButtonModule,
    MatProgressBarModule,
  ],
  templateUrl: './resource-detail.html',
})
export class ResourceDetailPage implements OnDestroy {
  private readonly resourceService = inject(ResourceService);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly destroy$ = new Subject<void>();

  readonly id = input<string>();

  readonly ResourceStatus = ResourceStatus;
  readonly ResourceType = ResourceType;
  readonly ExamType = ExamType;

  resource: ResourceDetailDto | null = null;

  loading = false;
  downloading = false;
  voting = false;
  deleting = false;

  errorMessage = '';
  successMessage = '';

  private readonly loadEffect = effect((onCleanup) => {
    const resourceId = this.id();

    this.resource = null;
    this.errorMessage = '';
    this.successMessage = '';

    if (!resourceId) {
      this.loading = false;
      this.errorMessage = 'Resource ID is missing.';
      return;
    }

    this.loading = true;

    const subscription = this.resourceService
      .getResourceDetail(resourceId)
      .subscribe({
        next: (result) => {
          this.resource = result;
          this.loading = false;
        },
        error: (error: HttpErrorResponse) => {
          this.loading = false;
          this.errorMessage = this.getErrorMessage(
            error,
            'Unable to load resource details.',
          );
        },
      });

    onCleanup(() => subscription.unsubscribe());
  });

  get isStudent(): boolean {
    return this.authService.role() === 'Student';
  }

  get canDelete(): boolean {
    return (
      this.authService.canModerate() &&
      this.resource?.status === ResourceStatus.Approved
    );
  }

  private getErrorMessage(
    error: HttpErrorResponse,
    fallback: string,
  ): string {
    if (error.status === 401) {
      return 'Your session has expired. Please log in again.';
    }

    if (error.status === 403) {
      return 'You do not have permission to perform this action. A Moderator can only manage resources in assigned courses.';
    }

    if (error.status === 404) {
      return 'Resource not found or you do not have access to it.';
    }

    if (error.status === 409) {
      return error.error?.detail ||
        error.error?.title ||
        'This resource cannot be modified in its current state.';
    }

    return (
      error.error?.detail ||
      error.error?.title ||
      fallback
    );
  }

  download(): void {
    if (
      !this.resource ||
      this.resource.status !== ResourceStatus.Approved ||
      this.downloading
    ) {
      return;
    }

    this.downloading = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.resourceService
      .downloadResource(this.resource.id)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (response) => {
          if (response.body) {
            saveBlobResponse(response, this.resource!.originalName);
            this.successMessage = 'Download started successfully.';
          } else {
            this.errorMessage = 'The downloaded file is empty.';
          }

          this.downloading = false;
        },
        error: (error: HttpErrorResponse) => {
          this.downloading = false;
          this.errorMessage = this.getErrorMessage(
            error,
            'Unable to download this resource.',
          );
        },
      });
  }

  toggleVote(): void {
    if (
      !this.resource ||
      !this.isStudent ||
      this.resource.status !== ResourceStatus.Approved ||
      this.voting
    ) {
      return;
    }

    this.voting = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.resourceService
      .toggleVote(this.resource.id)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (result) => {
          if (this.resource) {
            this.resource = {
              ...this.resource,
              hasUpvoted: result.hasUpvoted,
              upvoteCount: result.upvoteCount,
            };
          }

          this.voting = false;
          this.successMessage = result.hasUpvoted
            ? 'You upvoted this resource.'
            : 'Your upvote has been removed.';
        },
        error: (error: HttpErrorResponse) => {
          this.voting = false;

          if (error.status === 403) {
            this.errorMessage =
              'Only students with permission can vote on this resource.';
          } else if (error.status === 404) {
            this.errorMessage =
              'This resource is no longer available for voting.';
          } else {
            this.errorMessage = this.getErrorMessage(
              error,
              'Unable to update your vote.',
            );
          }
        },
      });
  }

  deleteResource(): void {
    if (!this.resource || !this.canDelete || this.deleting) {
      return;
    }

    const confirmed = window.confirm(
      `Are you sure you want to delete "${this.resource.title}"?`,
    );

    if (!confirmed) {
      return;
    }

    this.deleting = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.resourceService
      .deleteResource(this.resource.id)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.deleting = false;
          this.router.navigate(['/resources/search']);
        },
        error: (error: HttpErrorResponse) => {
          this.deleting = false;
          this.errorMessage = this.getErrorMessage(
            error,
            'Unable to delete this resource.',
          );
        },
      });
  }

  getTypeLabel(type: ResourceType): string {
    switch (type) {
      case ResourceType.Question:
        return 'Question';
      case ResourceType.Note:
        return 'Note';
      case ResourceType.Solution:
        return 'Solution';
      case ResourceType.Slide:
        return 'Slide';
      default:
        return 'Unknown';
    }
  }

  getExamTypeLabel(examType: ExamType | null): string {
    if (examType === null) {
      return '';
    }

    switch (examType) {
      case ExamType.ClassTest:
        return 'CT';
      case ExamType.Mid:
        return 'Mid';
      case ExamType.Final:
        return 'Final';
      default:
        return '';
    }
  }

  getStatusLabel(status: ResourceStatus): string {
    switch (status) {
      case ResourceStatus.Pending:
        return 'Pending';
      case ResourceStatus.Approved:
        return 'Approved';
      case ResourceStatus.Rejected:
        return 'Rejected';
      default:
        return 'Unknown';
    }
  }

  formatFileSize(sizeBytes: number): string {
    if (sizeBytes < 1024) {
      return `${sizeBytes} B`;
    }

    if (sizeBytes < 1024 * 1024) {
      return `${(sizeBytes / 1024).toFixed(2)} KB`;
    }

    return `${(sizeBytes / (1024 * 1024)).toFixed(2)} MB`;
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
