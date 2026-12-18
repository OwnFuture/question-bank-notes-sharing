
import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthService } from './auth.service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);

  const isApiRequest =
    req.url === environment.apiUrl ||
    req.url.startsWith(`${environment.apiUrl}/`);

  return next(req).pipe(
    catchError((error: unknown) => {
      if (
        isApiRequest &&
        error instanceof HttpErrorResponse &&
        error.status === 401 &&
        auth.isLoggedIn()
      ) {
        auth.logout();
      }

      return throwError(() => error);
    }),
  );
};
