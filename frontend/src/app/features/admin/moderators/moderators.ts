
import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { forkJoin } from 'rxjs';

import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';

import { AdminService } from '../admin.service';
import { ModeratorDto } from '../admin.models';
import { CatalogService } from '../../catalog/catalog.service';
import { SemesterNode, CourseSummary } from '../../catalog/catalog.models';

@Component({
  selector: 'app-moderators',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatSelectModule,
    MatButtonModule,
  ],
  templateUrl: './moderators.html',
})
export class Moderators implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly adminService = inject(AdminService);
  private readonly catalogService = inject(CatalogService);

  readonly moderators = signal<ModeratorDto[]>([]);
  readonly semesters = signal<SemesterNode[]>([]);

  readonly selectedModeratorId = signal<string>('');

  readonly loading = signal(false);
  readonly saving = signal(false);

  errorMessage = '';
  successMessage = '';

  readonly assignmentForm = this.fb.nonNullable.group({
    courseIds: this.fb.nonNullable.control<string[]>(
      [],
      Validators.required,
    ),
  });

  ngOnInit(): void {
    this.loadData();
  }

  get selectedModerator(): ModeratorDto | undefined {
    return this.moderators().find(
      (moderator) => moderator.userId === this.selectedModeratorId(),
    );
  }

  get allCourses(): CourseSummary[] {
    return this.semesters().flatMap(
      (semester) => semester.courses,
    );
  }

  loadData(): void {
    this.loading.set(true);
    this.clearMessages();

    forkJoin({
      moderators: this.adminService.getModerators(),
      semesters: this.catalogService.getCatalog(),
    }).subscribe({
      next: ({ moderators, semesters }) => {
        this.moderators.set(moderators);
        this.semesters.set(semesters);

        const currentId = this.selectedModeratorId();

        const selectedStillExists = moderators.some(
          (moderator) => moderator.userId === currentId,
        );

        if (selectedStillExists) {
          this.selectModerator(currentId);
        } else if (moderators.length > 0) {
          this.selectModerator(moderators[0].userId);
        } else {
          this.selectedModeratorId.set('');
          this.assignmentForm.controls.courseIds.setValue([]);
        }

        this.loading.set(false);
      },
      error: (error) => {
        this.loading.set(false);
        this.errorMessage = this.getErrorMessage(
          error,
          'Unable to load moderator information.',
        );
      },
    });
  }

  selectModerator(userId: string): void {
    const moderator = this.moderators().find(
      (item) => item.userId === userId,
    );

    if (!moderator) return;

    this.selectedModeratorId.set(userId);

    this.assignmentForm.controls.courseIds.setValue(
      moderator.courses.map((course) => course.id),
    );

    this.clearMessages();
  }

  saveAssignments(): void {
    const moderator = this.selectedModerator;

    if (!moderator || this.saving()) {
      return;
    }

    const courseIds =
      this.assignmentForm.controls.courseIds.value;

    this.clearMessages();
    this.saving.set(true);

    this.adminService
      .setModeratorCourses(moderator.userId, { courseIds })
      .subscribe({
        next: (updatedModerator) => {
          this.moderators.update((items) =>
            items.map((item) =>
              item.userId === updatedModerator.userId
                ? updatedModerator
                : item,
            ),
          );

          this.assignmentForm.controls.courseIds.setValue(
            updatedModerator.courses.map((course) => course.id),
          );

          this.saving.set(false);
          this.successMessage =
            'Moderator course assignments updated successfully.';
        },
        error: (error) => {
          this.saving.set(false);
          this.errorMessage = this.getErrorMessage(
            error,
            'Unable to update moderator course assignments.',
          );
        },
      });
  }

  resetAssignments(): void {
    const moderator = this.selectedModerator;

    if (!moderator || this.saving()) return;

    this.assignmentForm.controls.courseIds.setValue(
      moderator.courses.map((course) => course.id),
    );

    this.clearMessages();
  }

  private clearMessages(): void {
    this.errorMessage = '';
    this.successMessage = '';
  }

  private getErrorMessage(error: any, fallback: string): string {
    if (error?.status === 400) {
      return (
        error?.error?.detail ??
        error?.error?.title ??
        'Invalid course assignment request.'
      );
    }

    if (error?.status === 401 || error?.status === 403) {
      return 'You are not authorized to manage moderator assignments.';
    }

    if (error?.status === 404) {
      return 'The selected moderator or one of the courses could not be found.';
    }

    return (
      error?.error?.detail ??
      error?.error?.message ??
      fallback
    );
  }
}
