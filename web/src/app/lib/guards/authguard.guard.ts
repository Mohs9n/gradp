import { inject } from '@angular/core';
import { CanActivateChildFn, CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { ToastrService } from 'ngx-toastr';

export const authguardGuard: CanActivateChildFn = (route, state) => {
  const authService = inject(AuthService);
  const toastr = inject(ToastrService);
  const router = inject(Router);

  if (!authService.isLoggedIn) {
    console.log(state.url);
    toastr.error('Please login to access this page');
    router.navigate(['/login'], { queryParams: { returnUrl: state.url } });
    return false;
  }

  return true;
};

export const adminAuthGuard: CanActivateChildFn = (route, state) => {
  const authService = inject(AuthService);
  const toastr = inject(ToastrService);
  const router = inject(Router);

  if (!authService.isLoggedIn || authService.currentUser?.role !== 'Admin') {
    console.log(state.url);
    toastr.error('You do not have permission to access this page');
    router.navigate(['/']);
    return false;
  }

  return true;
}