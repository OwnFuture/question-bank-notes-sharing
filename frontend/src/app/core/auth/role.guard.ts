import { CanActivateFn } from '@angular/router';

/** Routes pass allowed roles as data: { roles: [...] } (see app.routes.ts). TODO: enforce them. */
export const roleGuard: CanActivateFn = () => true;
