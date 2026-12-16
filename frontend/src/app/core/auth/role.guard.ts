
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';
import { Role } from './auth.models';

/** Enforce allowed roles passed through route data. */
export const roleGuard: CanActivateFn = (route) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  const allowedRoles = route.data['roles'] as Role[] | undefined;

  if (!authService.isLoggedIn()) {
    return router.createUrlTree(['/login']);
  }

  if (!allowedRoles || allowedRoles.length === 0) {
    return router.createUrlTree(['/']);
  }

  return authService.hasRole(...allowedRoles)
    ? true
    : router.createUrlTree(['/']);
};
