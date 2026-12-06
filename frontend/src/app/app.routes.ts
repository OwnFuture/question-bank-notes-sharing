import { Routes } from '@angular/router';
import { authGuard } from './core/auth/auth.guard';
import { roleGuard } from './core/auth/role.guard';
import { Shell } from './core/layout/shell';

/** Each feature owns its routes (features/<name>/<name>.routes.ts) and is lazy loaded. */
export const routes: Routes = [
  {
    path: '',
    component: Shell,
    canActivate: [authGuard],
    children: [
      { path: '', loadChildren: () => import('./features/catalog/catalog.routes').then((m) => m.CATALOG_ROUTES) },
      { path: 'resources', loadChildren: () => import('./features/resources/resources.routes').then((m) => m.RESOURCE_ROUTES) },
      {
        path: 'moderation',
        canActivate: [roleGuard],
        data: { roles: ['Moderator', 'Admin'] },
        loadChildren: () => import('./features/moderation/moderation.routes').then((m) => m.MODERATION_ROUTES),
      },
      {
        path: 'admin',
        canActivate: [roleGuard],
        data: { roles: ['Admin'] },
        loadChildren: () => import('./features/admin/admin.routes').then((m) => m.ADMIN_ROUTES),
      },
      { path: 'notifications', loadChildren: () => import('./features/notifications/notifications.routes').then((m) => m.NOTIFICATION_ROUTES) },
    ],
  },
  // Auth pages come after the shell: an empty-path parent listed first would match '/' with no child and render a blank page.
  { path: '', loadChildren: () => import('./features/auth/auth.routes').then((m) => m.AUTH_ROUTES) },
  { path: '**', redirectTo: '' },
];
