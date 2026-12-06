import { Routes } from '@angular/router';

export const RESOURCE_ROUTES: Routes = [
  { path: 'search', loadComponent: () => import('./search/search').then((m) => m.Search) },
  { path: 'upload', loadComponent: () => import('./upload/upload').then((m) => m.Upload) },
  { path: 'mine', loadComponent: () => import('./my-uploads/my-uploads').then((m) => m.MyUploads) },
  { path: ':id', loadComponent: () => import('./resource-detail/resource-detail').then((m) => m.ResourceDetailPage) },
];
