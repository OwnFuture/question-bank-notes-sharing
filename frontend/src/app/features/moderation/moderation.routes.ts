import { Routes } from '@angular/router';

export const MODERATION_ROUTES: Routes = [{ path: '', loadComponent: () => import('./queue/queue').then((m) => m.Queue) }];
