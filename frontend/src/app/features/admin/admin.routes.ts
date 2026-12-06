import { Routes } from '@angular/router';

export const ADMIN_ROUTES: Routes = [
  { path: 'catalog', loadComponent: () => import('./catalog-admin/catalog-admin').then((m) => m.CatalogAdmin) },
  { path: 'moderators', loadComponent: () => import('./moderators/moderators').then((m) => m.Moderators) },
];
