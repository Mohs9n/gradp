import { Component, inject, input, signal } from '@angular/core';
import { AuthApiService } from '../../../lib/api/auth.api.service';
import { AuthService } from '../../../lib/services/auth.service';
import { Router, RouterModule } from '@angular/router';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { passwordStrengthValidator } from '../../../lib/shared/validators';
import { NgClass, NgIf } from '@angular/common';
import { RegisterRequest } from '../../../lib/types/auth.types';
import { ConfirmemailComponent } from "./confirmemail/confirmemail.component";
import { ToastrService } from 'ngx-toastr';
import { LoadingButtonComponent } from '../../../lib/components/loading-button/loading-button.component';
import { finalize } from 'rxjs';

@Component({
  selector: 'app-register',
  imports: [ReactiveFormsModule, ConfirmemailComponent, LoadingButtonComponent, RouterModule, NgIf],
  templateUrl: './register.component.html'
})
export class RegisterComponent {
  readonly otpEmail = input<string>();

  private readonly authApiService = inject(AuthApiService);
  private readonly toastr = inject(ToastrService);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder);

  isLoading = signal(false);

  form = this.fb.nonNullable.group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, passwordStrengthValidator]],
    confirmPassword: ['', [Validators.required, passwordStrengthValidator]],
    role: ['Patient' as 'Patient' | 'Doctor' , Validators.required],
    termsAccepted: [false, Validators.requiredTrue],
  });

    submit(e: Event) {
      if (this.form.invalid) {
        this.form.markAllAsTouched();
        return;
      }

      const dto: RegisterRequest = this.form.getRawValue();
      console.log(dto);

      this.isLoading.set(true);
      this.authApiService.register(dto)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (res) => {
          console.log(res);
          this.toastr.success('Check your email for confirmation code');
          this.router.navigate(['/register'], { queryParams: { otpEmail: dto.email } });
        },
        error: (err) => {
          console.error(err);
          this.toastr.error(err.error?.message || 'Registration failed. Please try again.');
        }
      });
    }
}
