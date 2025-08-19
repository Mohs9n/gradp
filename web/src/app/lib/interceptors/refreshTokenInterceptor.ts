import {
  HttpErrorResponse,
  HttpEvent,
  HttpHandlerFn,
  HttpInterceptorFn,
  HttpRequest,
} from '@angular/common/http';
import { inject } from '@angular/core';
import {
  Observable,
  throwError,
  BehaviorSubject,
  switchMap,
  catchError,
  filter,
  take,
  finalize,
} from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthService } from '../services/auth.service';
import { ToastrService } from 'ngx-toastr';

let isRefreshing = false;
const refreshTokenSubject: BehaviorSubject<boolean | null> = new BehaviorSubject<boolean | null>(null);

const handle401Error = (
  request: HttpRequest<any>,
  next: HttpHandlerFn,
  authService: AuthService,
  toastr: ToastrService
): Observable<HttpEvent<any>> => {
  if (!isRefreshing) {
    isRefreshing = true;
    refreshTokenSubject.next(null);

    return authService.refreshToken().pipe(
      switchMap((loginResponse) => {
        console.log('Interceptor:: Refresh token successful, retrying original request.');
        refreshTokenSubject.next(true);
        return next(request);
      }),
      catchError((error) => {
        console.log('Interceptor:: Retrying request failed, error propagated.');
        refreshTokenSubject.next(false);
        return throwError(() => error);
      }),
      finalize(() => {
        isRefreshing = false;
        console.log('Interceptor:: Refresh attempt finished.');
      })
    );

  } else {
    console.log('Interceptor:: Request queued, waiting for token refresh to complete.');
    return refreshTokenSubject.pipe(
      filter(result => result !== null),
      take(1),
      switchMap((result) => {
        if (result) {
          console.log('Interceptor:: Refresh succeeded, retrying queued request.');
          return next(request);
        } else {
          console.log('Interceptor:: Refresh failed, aborting queued request.');
          toastr.error('Session expired, please log in again.');
          return throwError(() => new Error('Token refresh failed, user logged out.'));
        }
      })
    );
  }
}


export const authInterceptor: HttpInterceptorFn = (
  req: HttpRequest<any>,
  next: HttpHandlerFn
): Observable<HttpEvent<any>> => {

  const authService = inject(AuthService);
  const toastr = inject(ToastrService);
  const refreshTokenUrl = `${environment.apiUrl}/api/auth/refresh-token`;
  const logoutUrl = `${environment.apiUrl}/api/auth/logout`;

  return next(req).pipe(
    catchError(error => {
      if (
        error instanceof HttpErrorResponse &&
        error.status === 401 &&
        req.url !== refreshTokenUrl &&
        req.url !== logoutUrl
      ) {
        console.log(`Interceptor:: Caught 401 for ${req.url}, attempting refresh.`);
        return handle401Error(req, next, authService, toastr);
      }
      return throwError(() => error);
    })
  );
};
