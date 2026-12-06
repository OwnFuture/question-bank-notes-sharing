import { HttpInterceptorFn } from '@angular/common/http';

/** TODO: on 401 from the API, log out and go to /login. */
export const errorInterceptor: HttpInterceptorFn = (req, next) => next(req);
