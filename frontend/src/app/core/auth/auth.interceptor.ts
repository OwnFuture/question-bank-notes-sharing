import { HttpInterceptorFn } from '@angular/common/http';

/** TODO: add "Authorization: Bearer <token>" to requests that go to environment.apiUrl. */
export const authInterceptor: HttpInterceptorFn = (req, next) => next(req);
