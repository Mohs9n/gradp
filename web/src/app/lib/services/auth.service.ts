import { inject, Injectable } from '@angular/core';
import { AuthApiService } from '../api/auth.api.service';
import { BehaviorSubject, Observable, tap, catchError, throwError, of } from 'rxjs';
import { BasicUserInfo, LoginRequest, LoginResponse } from '../types/auth.types';
import { HttpErrorResponse } from '@angular/common/http';
import { ApiError } from '../types/shared.api.types';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private readonly router = inject(Router);
  private readonly authApiService = inject(AuthApiService);
  private readonly toastr = inject(ToastrService);

  private readonly userSubject = new BehaviorSubject<BasicUserInfo | null>(null);
  readonly user$ = this.userSubject.asObservable();

  constructor() {
    const userJson = localStorage.getItem('loggedInUser');
    if (userJson) {
      try {
        const user = JSON.parse(userJson);
        this.userSubject.next(user);
      } catch (e) {
        console.error("Error parsing user from localStorage", e);
        this.clearLocalAuthState();
      }
    }
  }

  get currentUser(): BasicUserInfo | null {
    return this.userSubject.value;
  }

  get isLoggedIn(): boolean {
    return !!this.userSubject.value;
  }

  login(
    credentials: LoginRequest,
    returnUrl: string = '/'
  ): Observable<LoginResponse> {
    return this.authApiService.login(credentials).pipe(
      tap({
        next: (res) => {
          this.toastr.success('Login successful');
          this.storeAuthState(res);
          this.userSubject.next(res.user);
    
          if (!res.user.isProfileCompleted) {
            this.router.navigateByUrl('/profile/complete');
          } else {
            this.router.navigateByUrl(returnUrl);
          }
        },
      }),
      catchError(err => {
        this.handleAuthError(err, 'Login failed');
        return throwError(() => err);
      })
    );    
  }

  refreshToken(): Observable<LoginResponse> {
    return this.authApiService.refreshToken().pipe(
      tap((res: LoginResponse) => {
        console.log('Token refresh successful:', res);
        this.storeAuthState(res);
        this.userSubject.next(res.user);
      }),
      catchError((error: HttpErrorResponse) => {
        console.error('Token refresh failed:', error);
        this.logout();
        return throwError(() => error);
      })
    );
  }

  logout() {
    this.authApiService.logout().pipe(
        catchError(err => {
            console.warn("Logout API call failed, proceeding with client-side logout.", err);
            return of(null);
        })
    ).subscribe({
        complete: () => {
            this.clearLocalAuthState();
            this.userSubject.next(null);
            console.log('User logged out, navigating to home.');
            this.router.navigateByUrl('/');
        }
    });
  }

  private storeAuthState(res: LoginResponse): void {
    localStorage.setItem('accessTokenExpirationTime', res.accessTokenExpirationTime);
    localStorage.setItem('refreshTokenExpirationTime', res.refreshTokenExpirationTime);
    localStorage.setItem('loggedInUser', JSON.stringify(res.user));
    console.log('Auth state stored in localStorage.');
  }

  private clearLocalAuthState(): void {
    localStorage.removeItem('accessTokenExpirationTime');
    localStorage.removeItem('refreshTokenExpirationTime');
    localStorage.removeItem('loggedInUser');
    console.log('Local auth state cleared.');
  }

  private handleAuthError(err: HttpErrorResponse, context: string): void {
    const apiError = err.error as ApiError;
    console.error(`${context}: HTTP Status ${err.status}`, err);
    if (apiError && apiError.message) {
      console.error(`API Error: ${apiError.message}`);
      this.toastr.error(apiError.message);
    } else {
      console.error('An unexpected error occurred.');
    }
  }

  isAccessTokenExpired(): boolean {
    return this.isTokenExpired('accessTokenExpirationTime');
  }

  isRefreshTokenExpired(): boolean {
    return this.isTokenExpired('refreshTokenExpirationTime');
  }

  private isTokenExpired(tokenKey: string): boolean {
    const expirationTime = localStorage.getItem(tokenKey);
    if (!expirationTime) return true;
    try {
      const expirationDate = new Date(expirationTime);
      if (isNaN(expirationDate.getTime())) {
          console.warn(`Invalid date format found in localStorage for ${tokenKey}:`, expirationTime);
          return true;
      }
      return new Date() > expirationDate;
    } catch (e) {
        console.error(`Error parsing date from localStorage for ${tokenKey}:`, e);
        return true;
    }
  }
}