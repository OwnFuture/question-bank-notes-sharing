
import {
  Component,
  inject,
  OnDestroy,
  OnInit,
} from '@angular/core';
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { HttpEventType } from '@angular/common/http';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { Subject, takeUntil } from 'rxjs';

import {
  ExamType,
  ResourceType,
  CourseSummary,
} from '../../catalog/catalog.models';
import { CatalogService } from '../../catalog/catalog.service';
import {
  ResourceService,
  UploadResourceRequest,
} from '../resource.service';

@Component({
  selector: 'app-upload',
  imports: [
    ReactiveFormsModule,
    MatCardModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatProgressBarModule,
  ],
  templateUrl: './upload.html',
})
export class Upload implements OnInit, OnDestroy {
  private readonly catalogService = inject(CatalogService);
  private readonly resourceService = inject(ResourceService);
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

  courses: CourseSummary[] = [];
  selectedFile: File | null = null;

  loadingCourses = false;
  uploading = false;
  uploadProgress = 0;

  successMessage = '';
  errorMessage = '';

  readonly form = new FormGroup({
    courseId: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required],
    }),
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
    tags: new FormControl('', {
      nonNullable: true,
    }),
    file: new FormControl<File | null>(null, {
      validators: [Validators.required],
    }),
  });

  ngOnInit(): void {
    this.loadCourses();

    this.form.controls.type.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe((type) => {
        const examControl = this.form.controls.examType;

        if (type === ResourceType.Question) {
          examControl.setValidators([Validators.required]);
        } else {
          examControl.clearValidators();
          examControl.setValue(null);
        }

        examControl.updateValueAndValidity();
      });
  }

  private loadCourses(): void {
    this.loadingCourses = true;

    this.catalogService
      .getCatalog()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (semesters) => {
          this.courses = semesters.flatMap(
            (semester) => semester.courses,
          );
          this.loadingCourses = false;
        },
        error: () => {
          this.errorMessage = 'Unable to load courses.';
          this.loadingCourses = false;
        },
      });
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0] ?? null;

    this.selectedFile = file;
    this.form.controls.file.setValue(file);
    this.form.controls.file.markAsTouched();

    this.successMessage = '';
    this.errorMessage = '';

    if (!file) {
      return;
    }

    const allowedExtensions = ['.pdf', '.jpg', '.jpeg', '.png'];
    const extension = file.name
      .substring(file.name.lastIndexOf('.'))
      .toLowerCase();

    if (!allowedExtensions.includes(extension)) {
      this.form.controls.file.setErrors({ invalidFileType: true });
      this.selectedFile = null;
      return;
    }

    if (file.size === 0) {
      this.form.controls.file.setErrors({ emptyFile: true });
      this.selectedFile = null;
      return;
    }

    if (file.size > 20 * 1024 * 1024) {
      this.form.controls.file.setErrors({ maxSize: true });
      this.selectedFile = null;
    }
  }

  upload(): void {
    this.successMessage = '';
    this.errorMessage = '';

    if (this.form.invalid || !this.selectedFile || this.uploading) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();

    const request: UploadResourceRequest = {
      file: this.selectedFile,
      courseId: value.courseId,
      type: value.type,
      examType:
        value.type === ResourceType.Question
          ? value.examType ?? undefined
          : undefined,
      year: value.year,
      title: value.title,
      description: value.description,
      tags: value.tags
        .split(',')
        .map((tag) => tag.trim())
        .filter(Boolean),
    };

    this.uploading = true;
    this.uploadProgress = 0;

    this.resourceService
      .uploadResource(request)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (event) => {
          if (event.type === HttpEventType.UploadProgress) {
            if (event.total) {
              this.uploadProgress = Math.round(
                (event.loaded / event.total) * 100,
              );
            }
          }

          if (event.type === HttpEventType.Response) {
            this.uploading = false;
            this.uploadProgress = 100;
            this.successMessage =
              'Resource uploaded successfully. It is now Pending review.';

            this.form.reset({
              courseId: '',
              type: ResourceType.Note,
              examType: null,
              year: this.currentYear,
              title: '',
              description: '',
              tags: '',
              file: null,
            });

            this.selectedFile = null;
          }
        },
        error: (error) => {
          this.uploading = false;
          this.uploadProgress = 0;

          this.errorMessage =
            error.error?.detail ||
            error.error?.title ||
            'Upload failed. Please check your information and try again.';
        },
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
