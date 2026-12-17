
import { Component, inject, OnDestroy, OnInit } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatButtonModule } from '@angular/material/button';

import { merge, of, Subject } from 'rxjs';
import {
  catchError,
  debounceTime,
  finalize,
  startWith,
  switchMap,
  takeUntil,
} from 'rxjs/operators';

import {
  ExamType,
  ResourceListItem,
  ResourceType,
} from '../../catalog/catalog.models';

import {
  ResourceSearchParams,
  ResourceService,
} from '../resource.service';

@Component({
  selector: 'app-search',
  imports: [
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatPaginatorModule,
    MatProgressSpinnerModule,
    MatButtonModule,
  ],
  templateUrl: './search.html',
})
export class Search implements OnInit, OnDestroy {
  private readonly resourceService = inject(ResourceService);
  private readonly destroy$ = new Subject<void>();
  private readonly searchTrigger$ = new Subject<void>();

  readonly searchControl = new FormControl('', { nonNullable: true });
  readonly typeControl = new FormControl<ResourceType | null>(null);
  readonly examTypeControl = new FormControl<ExamType | null>(null);
  readonly yearControl = new FormControl<number | null>(null);

  readonly resourceTypes = [
    { value: ResourceType.Question, label: 'Question' },
    { value: ResourceType.Note, label: 'Note' },
    { value: ResourceType.Solution, label: 'Solution' },
    { value: ResourceType.Slide, label: 'Slide' },
  ];

  readonly examTypes = [
    { value: ExamType.ClassTest, label: 'Class Test' },
    { value: ExamType.Mid, label: 'Mid' },
    { value: ExamType.Final, label: 'Final' },
  ];

  resources: ResourceListItem[] = [];
  total = 0;
  pageIndex = 0;
  pageSize = 10;
  loading = false;
  errorMessage = '';

  ngOnInit(): void {
    merge(
      this.searchControl.valueChanges,
      this.typeControl.valueChanges,
      this.examTypeControl.valueChanges,
      this.yearControl.valueChanges,
      this.searchTrigger$,
    )
      .pipe(
        startWith(undefined),
        debounceTime(300),
        switchMap(() => {
          this.loading = true;
          this.errorMessage = '';

          const filters: ResourceSearchParams = {
            q: this.searchControl.value,
            type: this.typeControl.value ?? undefined,
            examType: this.examTypeControl.value ?? undefined,
            year: this.yearControl.value ?? undefined,
            page: this.pageIndex + 1,
            pageSize: this.pageSize,
          };

          return this.resourceService.searchResources(filters).pipe(
            catchError(() => {
              this.errorMessage =
                'Unable to load resources. Please try again.';

              return of({
                items: [],
                page: this.pageIndex + 1,
                pageSize: this.pageSize,
                total: 0,
              });
            }),
            finalize(() => {
              this.loading = false;
            }),
          );
        }),
        takeUntil(this.destroy$),
      )
      .subscribe((result) => {
        this.resources = result.items;
        this.total = result.total;
      });

    merge(
      this.typeControl.valueChanges,
      this.examTypeControl.valueChanges,
      this.yearControl.valueChanges,
    )
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.pageIndex = 0;
      });

    this.searchControl.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.pageIndex = 0;
      });
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.searchTrigger$.next();
  }

  clearFilters(): void {
    this.searchControl.setValue('');
    this.typeControl.setValue(null);
    this.examTypeControl.setValue(null);
    this.yearControl.setValue(null);
    this.pageIndex = 0;
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
