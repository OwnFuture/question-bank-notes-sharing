import { CanActivateFn } from '@angular/router';

/** TODO: logged-in users only; others go to /login. */
export const authGuard: CanActivateFn = () => true;
