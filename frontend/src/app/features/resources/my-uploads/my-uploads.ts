
import {
  Component,
  inject,
  OnDestroy,
  OnInit,
} from '@angular/core';
import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { Subject, takeUntil } from 'rxjs';

import {
  MyResourceDto,
  PagedResult,
  ResourceStatus,
  ResourceType,
  ExamType,
} from '../../catalog/catalog.models';
import { ResourceService } from '../resource.service';

@Component({
  selector: 'app-my-uploads',
  imports: [
    DatePipe,
    MatCardModule,
    MatButtonModule,
    MatProgressBarModule,
    MatPaginatorModule,
  ],
  templateUrl: './my-uploads.html',
})
export class MyUploads implements OnInit, OnDestroy {
  private readonly resourceService = inject(ResourceService);
  private readonly destroy$ = new Subject<void>();

  readonly ResourceStatus = ResourceStatus;
  readonly ResourceType = ResourceType;
  readonly ExamType = ExamType;

  uploads: MyResourceDto[] = [];

  loading = false;
  deletingId: string | null = null;

  errorMessage = '';
  successMessage = '';

  page = 1;
  pageSize = 20;
  total = 0;

  ngOnInit(): void {
    this.loadUploads();
  }

  loadUploads(): void {
    this.loading = true;
    this.errorMessage = '';

    this.resourceService
      .getMyUploads(this.page, this.pageSize)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (result: PagedResult<MyResourceDto>) => {
          this.uploads = result.items;
          this.page = result.page;
          this.pageSize = result.pageSize;
          this.total = result.total;
          this.loading = false;
        },
        error: (error: HttpErrorResponse) => {
          this.loading = false;
          this.errorMessage =
            error.error?.detail ||
            error.error?.title ||
            'Unable to load your uploads. Please try again.';
        },
      });
  }

  onPageChange(event: PageEvent): void {
    this.page = event.pageIndex + 1;
    this.pageSize = event.pageSize;
    this.loadUploads();
  }

  deleteUpload(upload: MyResourceDto): void {
    if (
      upload.status !== ResourceStatus.Pending ||
      this.deletingId !== null
    ) {
      return;
    }

    const confirmed = window.confirm(
      `Are you sure you want to delete "${upload.title}"?`,
    );

    if (!confirmed) {
      return;
    }

    this.deletingId = upload.id;
    this.errorMessage = '';
    this.successMessage = '';

    this.resourceService
      .deleteResource(upload.id)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.deletingId = null;
          this.successMessage = 'Upload deleted successfully.';

          if (this.uploads.length === 1 && this.page > 1) {
            this.page--;
          }

          this.loadUploads();
        },
        error: (error: HttpErrorResponse) => {
          this.deletingId = null;
          this.errorMessage =
            error.error?.detail ||
            error.error?.title ||
            'Unable to delete this upload.';
        },
      });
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

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
