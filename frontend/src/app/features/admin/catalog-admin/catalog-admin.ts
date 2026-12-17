
import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';

import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatSelectModule } from '@angular/material/select';

import { CatalogService } from '../../catalog/catalog.service';

import {
  CourseSummary,
  CreateCourseRequest,
  CreateSemesterRequest,
  SemesterNode,
  UpdateCourseRequest,
  UpdateSemesterRequest,
} from '../../catalog/catalog.models';

@Component({
  selector: 'app-catalog-admin',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatSelectModule,
  ],
  templateUrl: './catalog-admin.html',
})
export class CatalogAdmin implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly catalogService = inject(CatalogService);

  readonly semesters = signal<SemesterNode[]>([]);
  readonly selectedSemesterId = signal<string>('');

  readonly loading = signal(false);
  readonly savingSemester = signal(false);
  readonly savingCourse = signal(false);

  readonly editingSemesterId = signal<string | null>(null);
  readonly editingCourseId = signal<string | null>(null);

  errorMessage = '';
  successMessage = '';

  readonly semesterForm = this.fb.nonNullable.group({
    number: [
      1,
      [Validators.required, Validators.min(1), Validators.max(8)],
    ],
    name: [
      '',
      [Validators.required, Validators.maxLength(100)],
    ],
  });

  readonly courseForm = this.fb.nonNullable.group({
    semesterId: ['', Validators.required],
    code: [
      '',
      [Validators.required, Validators.maxLength(20)],
    ],
    title: [
      '',
      [Validators.required, Validators.maxLength(200)],
    ],
  });

  ngOnInit(): void {
    this.loadCatalog();
  }

  get selectedSemester(): SemesterNode | undefined {
    return this.semesters().find(
      (semester) => semester.id === this.selectedSemesterId(),
    );
  }

  loadCatalog(): void {
    this.loading.set(true);
    this.errorMessage = '';

    this.catalogService.getCatalog().subscribe({
      next: (data) => {
        this.semesters.set(data);

        const currentId = this.selectedSemesterId();

        const selectedStillExists = data.some(
          (semester) => semester.id === currentId,
        );

        const nextId = selectedStillExists
          ? currentId
          : (data[0]?.id ?? '');

        this.selectedSemesterId.set(nextId);

        if (!this.courseForm.controls.semesterId.value && nextId) {
          this.courseForm.controls.semesterId.setValue(nextId);
        }

        this.loading.set(false);
      },
      error: (error) => {
        this.loading.set(false);

        this.errorMessage = this.getErrorMessage(
          error,
          'Failed to load the catalog.',
        );
      },
    });
  }

  selectSemester(semesterId: string): void {
    this.selectedSemesterId.set(semesterId);
    this.courseForm.controls.semesterId.setValue(semesterId);

    this.clearMessages();
  }

  startEditSemester(semester: SemesterNode): void {
    this.clearMessages();

    this.editingSemesterId.set(semester.id);

    this.semesterForm.setValue({
      number: semester.number,
      name: semester.name,
    });
  }

  cancelSemesterEdit(): void {
    this.editingSemesterId.set(null);

    this.semesterForm.reset({
      number: 1,
      name: '',
    });

    this.clearMessages();
  }

  saveSemester(): void {
    if (this.semesterForm.invalid || this.savingSemester()) {
      this.semesterForm.markAllAsTouched();
      return;
    }

    this.clearMessages();
    this.savingSemester.set(true);

    const request: CreateSemesterRequest = {
      number: this.semesterForm.controls.number.value,
      name: this.semesterForm.controls.name.value.trim(),
    };

    const editingId = this.editingSemesterId();

    const operation = editingId
      ? this.catalogService.updateSemester(
          editingId,
          request as UpdateSemesterRequest,
        )
      : this.catalogService.createSemester(request);

    operation.subscribe({
      next: () => {
        this.savingSemester.set(false);

        this.cancelSemesterEdit();

        this.successMessage = editingId
          ? 'Semester updated successfully.'
          : 'Semester created successfully.';

        this.loadCatalog();
      },
      error: (error) => {
        this.savingSemester.set(false);

        this.errorMessage = this.getErrorMessage(
          error,
          'Unable to save the semester. Please check for duplicate semester numbers.',
        );
      },
    });
  }

  startEditCourse(course: CourseSummary): void {
    const semesterId = this.selectedSemesterId();

    if (!semesterId) return;

    this.clearMessages();

    this.editingCourseId.set(course.id);

    this.courseForm.setValue({
      semesterId,
      code: course.code,
      title: course.title,
    });
  }

  cancelCourseEdit(): void {
    this.editingCourseId.set(null);

    this.courseForm.reset({
      semesterId: this.selectedSemesterId(),
      code: '',
      title: '',
    });

    this.clearMessages();
  }

  saveCourse(): void {
    if (this.courseForm.invalid || this.savingCourse()) {
      this.courseForm.markAllAsTouched();
      return;
    }

    this.clearMessages();
    this.savingCourse.set(true);

    const request: CreateCourseRequest = {
      semesterId: this.courseForm.controls.semesterId.value,
      code: this.courseForm.controls.code.value.trim(),
      title: this.courseForm.controls.title.value.trim(),
    };

    const editingId = this.editingCourseId();

    const operation = editingId
      ? this.catalogService.updateCourse(
          editingId,
          request as UpdateCourseRequest,
        )
      : this.catalogService.createCourse(request);

    operation.subscribe({
      next: () => {
        this.savingCourse.set(false);

        this.cancelCourseEdit();

        this.successMessage = editingId
          ? 'Course updated successfully.'
          : 'Course created successfully.';

        this.loadCatalog();
      },
      error: (error) => {
        this.savingCourse.set(false);

        this.errorMessage = this.getErrorMessage(
          error,
          'Unable to save the course. Please check for duplicate course codes.',
        );
      },
    });
  }

  private clearMessages(): void {
    this.errorMessage = '';
    this.successMessage = '';
  }

  private getErrorMessage(error: any, fallback: string): string {
    if (error?.status === 409) {
      return 'This semester or course already exists. Please check the information.';
    }

    if (error?.status === 400) {
      return (
        error?.error?.detail ??
        error?.error?.title ??
        'Invalid information. Please check the form fields.'
      );
    }

    if (error?.status === 401 || error?.status === 403) {
      return 'You are not authorized to perform this action.';
    }

    return (
      error?.error?.detail ??
      error?.error?.message ??
      fallback
    );
  }
}
