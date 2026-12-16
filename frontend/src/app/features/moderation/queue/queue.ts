
import {
  Component,
  inject,
  OnInit,
  OnDestroy,
} from '@angular/core';
import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';

import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';

import { Subject, takeUntil } from 'rxjs';

import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';

import {
  ExamType,
  ResourceType,
} from '../../catalog/catalog.models';

import { ModerationService } from '../moderation.service';
import {
  QueueItemDto,
  UpdateResourceRequest,
} from '../moderation.models';

@Component({
  selector: 'app-queue',
  imports: [
    DatePipe,
    ReactiveFormsModule,
    MatCardModule,
    MatButtonModule,
    MatProgressBarModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
  ],
  templateUrl: './queue.html',
})
export class Queue implements OnInit, OnDestroy {
  private readonly moderationService = inject(ModerationService);
  private readonly destroy$ = new Subject<void>();

  readonly ResourceType = ResourceType;
  readonly ExamType = ExamType;
  readonly currentYear = new Date().getFullYear();

  readonly resourceTypes = [
    { value: ResourceType.Question, label: 'Question' },
    { value: ResourceType.Note, label: 'Note' },
    { value: ResourceType.Solution, label: 'Solution' },
    { value: ResourceType.Slide, label: 'Slide' },
  ];

  readonly examTypes = [
    { value: ExamType.ClassTest, label: 'CT' },
    { value: ExamType.Mid, label: 'Mid' },
    { value: ExamType.Final, label: 'Final' },
  ];

  queueItems: QueueItemDto[] = [];

  loading = false;
  errorMessage = '';
  successMessage = '';

  page = 1;
  pageSize = 20;
  total = 0;

  submittingId: string | null = null;

  rejectingId: string | null = null;
  rejectReason = '';

  editingId: string | null = null;

  readonly editForm = new FormGroup({
    type: new FormControl(ResourceType.Note, {
      nonNullable: true,
      validators: [Validators.required],
    }),

    examType: new FormControl<ExamType | null>(null),

    year: new FormControl(this.currentYear, {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.min(2000),
        Validators.max(this.currentYear),
      ],
    }),

    title: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.maxLength(200),
      ],
    }),

    description: new FormControl('', {
      nonNullable: true,
      validators: [Validators.maxLength(2000)],
    }),
  });

  ngOnInit(): void {
    this.loadQueue();

    this.editForm.controls.type.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe((type) => {
        const examControl = this.editForm.controls.examType;

        if (type === ResourceType.Question) {
          examControl.setValidators([Validators.required]);
        } else {
          examControl.clearValidators();
          examControl.setValue(null);
        }

        examControl.updateValueAndValidity();
      });
  }

  // MOD-01: Load pending moderation queue
  loadQueue(preserveMessages = false): void {
    if (this.loading || this.submittingId !== null) {
      return;
    }

    this.loading = true;

    if (!preserveMessages) {
      this.errorMessage = '';
      this.successMessage = '';
    }

    this.moderationService
      .getQueue(this.page, this.pageSize)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (response) => {
          this.queueItems = response.items;
          this.total = response.total;
          this.loading = false;
        },
        error: (error: HttpErrorResponse) => {
          this.errorMessage = this.getErrorMessage(error);
          this.loading = false;
        },
      });
  }

  // MOD-02: Approve resource
  approveResource(item: QueueItemDto): void {
    if (
      this.loading ||
      this.submittingId !== null ||
      this.editingId !== null ||
      this.rejectingId !== null
    ) {
      return;
    }

    const confirmed = window.confirm(
      `Are you sure you want to approve "${item.title}"?`,
    );

    if (!confirmed) {
      return;
    }

    this.submittingId = item.id;
    this.errorMessage = '';
    this.successMessage = '';

    this.moderationService
      .approveResource(item.id)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.removeReviewedItem(item.id);
          this.successMessage = 'Resource approved successfully.';
          this.submittingId = null;
        },
        error: (error: HttpErrorResponse) => {
          this.errorMessage = this.getErrorMessage(error);
          this.submittingId = null;
        },
      });
  }

  // MOD-02: Start rejection
  startReject(item: QueueItemDto): void {
    if (
      this.loading ||
      this.submittingId !== null ||
      this.editingId !== null ||
      this.rejectingId !== null
    ) {
      return;
    }

    this.rejectingId = item.id;
    this.rejectReason = '';
    this.errorMessage = '';
    this.successMessage = '';
  }

  cancelReject(): void {
    if (this.submittingId !== null) {
      return;
    }

    this.rejectingId = null;
    this.rejectReason = '';
  }

  // MOD-02: Reject resource with mandatory reason
  rejectResource(item: QueueItemDto): void {
    if (
      this.loading ||
      this.submittingId !== null ||
      this.rejectingId !== item.id ||
      this.editingId !== null
    ) {
      return;
    }

    const reason = this.rejectReason.trim();

    if (!reason) {
      this.errorMessage = 'Please provide a rejection reason.';
      return;
    }

    if (reason.length > 1000) {
      this.errorMessage = 'Rejection reason cannot exceed 1000 characters.';
      return;
    }

    this.submittingId = item.id;
    this.errorMessage = '';
    this.successMessage = '';

    this.moderationService
      .rejectResource(item.id, { reason })
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.removeReviewedItem(item.id);
          this.rejectingId = null;
          this.rejectReason = '';
          this.successMessage = 'Resource rejected successfully.';
          this.submittingId = null;
        },
        error: (error: HttpErrorResponse) => {
          this.errorMessage = this.getErrorMessage(error);
          this.submittingId = null;
        },
      });
  }

  // MOD-03: Open edit form
  startEdit(item: QueueItemDto): void {
    if (
      this.loading ||
      this.submittingId !== null ||
      this.rejectingId !== null ||
      this.editingId !== null
    ) {
      return;
    }

    this.editingId = item.id;
    this.errorMessage = '';
    this.successMessage = '';

    this.editForm.reset({
      type: item.type,
      examType: item.examType,
      year: item.year,
      title: item.title,
      description: item.description ?? '',
    });

    if (item.type === ResourceType.Question) {
      this.editForm.controls.examType.setValidators([
        Validators.required,
      ]);
    } else {
      this.editForm.controls.examType.clearValidators();
    }

    this.editForm.controls.examType.updateValueAndValidity();
    this.editForm.updateValueAndValidity();
  }

  cancelEdit(): void {
    if (this.submittingId !== null) {
      return;
    }

    this.editingId = null;

    this.editForm.reset({
      type: ResourceType.Note,
      examType: null,
      year: this.currentYear,
      title: '',
      description: '',
    });

    this.errorMessage = '';
  }

  // MOD-03: Save edited resource
  saveEdit(item: QueueItemDto): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (
      this.loading ||
      this.editingId !== item.id ||
      this.submittingId !== null ||
      this.rejectingId !== null
    ) {
      return;
    }

    if (this.editForm.invalid) {
      this.editForm.markAllAsTouched();
      return;
    }

    const value = this.editForm.getRawValue();

    const request: UpdateResourceRequest = {
      type: value.type,
      examType:
        value.type === ResourceType.Question
          ? value.examType
          : null,
      year: value.year,
      title: value.title.trim(),
      description: value.description.trim() || null,
    };

    if (!request.title) {
      this.editForm.controls.title.setErrors({ required: true });
      return;
    }

    this.submittingId = item.id;

    this.moderationService
      .updateResource(item.id, request)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.queueItems = this.queueItems.map((current) =>
            current.id === item.id
              ? {
                  ...current,
                  type: request.type,
                  examType: request.examType,
                  year: request.year,
                  title: request.title,
                  description: request.description,
                }
              : current,
          );

          this.editingId = null;
          this.submittingId = null;

          this.successMessage = 'Resource details updated successfully.';
        },
        error: (error: HttpErrorResponse) => {
          this.errorMessage = this.getErrorMessage(error);
          this.submittingId = null;
        },
      });
  }

  // Remove reviewed item and reload the current page
  private removeReviewedItem(id: string): void {
    this.queueItems = this.queueItems.filter(
      (item) => item.id !== id,
    );

    this.total = Math.max(0, this.total - 1);

    if (this.queueItems.length === 0 && this.page > 1) {
      this.page--;
    }

    // Reload to fill the page with the next available pending resource.
    this.loadQueue(true);
  }

  previousPage(): void {
    if (
      this.page > 1 &&
      !this.loading &&
      this.submittingId === null &&
      this.editingId === null &&
      this.rejectingId === null
    ) {
      this.page--;
      this.loadQueue();
    }
  }

  nextPage(): void {
    if (
      this.page * this.pageSize < this.total &&
      !this.loading &&
      this.submittingId === null &&
      this.editingId === null &&
      this.rejectingId === null
    ) {
      this.page++;
      this.loadQueue();
    }
  }

  private getErrorMessage(error: HttpErrorResponse): string {
    if (error.status === 400) {
      return (
        error.error?.detail ??
        error.error?.title ??
        'Invalid request. Please check the submitted information.'
      );
    }

    if (error.status === 401) {
      return 'Your session has expired. Please log in again.';
    }

    if (error.status === 403) {
      return 'You do not have permission to perform this moderation action.';
    }

    if (error.status === 404) {
      return 'Resource not found. It may have already been reviewed.';
    }

    if (error.status === 409) {
      return (
        error.error?.detail ??
        error.error?.title ??
        'This resource has already been reviewed or cannot be processed.'
      );
    }

    if (error.status === 0) {
      return 'Unable to connect to the server. Please try again.';
    }

    return (
      error.error?.detail ??
      error.error?.title ??
      'An unexpected error occurred. Please try again.'
    );
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
