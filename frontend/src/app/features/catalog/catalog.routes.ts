import { Routes } from '@angular/router';

export const CATALOG_ROUTES: Routes = [
  { path: '', pathMatch: 'full', loadComponent: () => import('./home/home').then((m) => m.Home) },
  { path: 'courses/:id', loadComponent: () => import('./course-page/course-page').then((m) => m.CoursePage) },
];
