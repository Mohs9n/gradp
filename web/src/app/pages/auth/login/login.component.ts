import { NgClass } from '@angular/common';
import { Component, inject, input, signal, } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { passwordStrengthValidator } from '../../../lib/shared/validators';
import { AuthService } from '../../../lib/services/auth.service';
import { LoginRequest } from '../../../lib/types/auth.types';
import { Router, RouterModule } from '@angular/router';
import { LoadingButtonComponent } from '../../../lib/components/loading-button/loading-button.component';
import { finalize } from 'rxjs';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, NgClass, LoadingButtonComponent, RouterModule],
  templateUrl: './login.component.html'
})
export class LoginComponent {

  router = inject(Router);
  authService = inject(AuthService);
  fb = inject(FormBuilder);

  isLoading = signal(false);

  readonly returnUrl = input('/');

  form = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, passwordStrengthValidator]],
  });


  submit() {
    const dto: LoginRequest = this.form.getRawValue();

    this.isLoading.set(true);
    this.authService.login(dto, this.returnUrl())
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe();
  }
}
