
import { Component, inject, OnInit, signal } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { CatalogService } from '../catalog.service';
import { SemesterNode } from '../catalog.models';

@Component({
  selector: 'app-home',
  imports: [MatCardModule],
  templateUrl: './home.html',
})
export class Home implements OnInit {
  private readonly catalogService = inject(CatalogService);

  readonly semesters = signal<SemesterNode[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  ngOnInit(): void {
    this.catalogService.getCatalog().subscribe({
      next: (data) => {
        this.semesters.set(data);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Unable to load semesters and courses. Please try again.');
        this.loading.set(false);
      },
    });
  }
}
