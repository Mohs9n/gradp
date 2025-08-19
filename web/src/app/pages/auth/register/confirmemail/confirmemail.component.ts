import { NgClass } from '@angular/common';
import { Component, inject, input, signal } from '@angular/core';
import { FormBuilder, FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { NgOtpInputComponent } from 'ng-otp-input';
import { AuthApiService } from '../../../../lib/api/auth.api.service';
import { Router } from '@angular/router';
import { ConfirmEmailRequest } from '../../../../lib/types/auth.types';
import { LoadingButtonComponent } from '../../../../lib/components/loading-button/loading-button.component';
import { finalize } from 'rxjs';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-confirmemail',
  imports: [NgOtpInputComponent, ReactiveFormsModule, NgClass, LoadingButtonComponent],
  templateUrl: './confirmemail.component.html'
})
export class ConfirmemailComponent {
  email = input.required<string>();

  private readonly authApiService = inject(AuthApiService);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder);
  private readonly toastr = inject(ToastrService);

  isLoading = signal(false);


  form = this.fb.nonNullable.group({
    // email: [this.email(), [Validators.required, Validators.email]], // inputs are not guranteed to be available here
    otp: ['', [Validators.required, Validators.minLength(5), Validators.maxLength(5)]],
  });


  submit(e: Event) {
    e.preventDefault();
    if (this.form.invalid) {
      this.form.markAsTouched();
      return;
    }
    // const dto = this.form.getRawValue();
    const otp = this.form.getRawValue().otp;
    const dto: ConfirmEmailRequest = {
      email: this.email(),
      token: otp
    };

    console.log(dto);
    
    this.isLoading.set(true);
    this.authApiService.confirmEmail(dto)
    .pipe(finalize(() => this.isLoading.set(false)))
    .subscribe({
      next: (res) => {
        console.log(res);
        // this.router.navigate(['/login'], { queryParams: { email: dto.email } }); // maybe handle later in login component
        this.router.navigateByUrl('/login');
      },
      error: (err) => {
        console.error(err);
        this.toastr.error(err.error?.message || 'Email confirmation failed. Please try again.');
      }
    });
  }

  resendOtp() {
    this.authApiService.resendEmailConfirmation(this.email()).subscribe({
      next: (res) => {
        console.log(res);
      },
      error: (err) => {
        console.error(err);
        this.toastr.error(err.error?.message || 'Failed to resend confirmation code. Please try again.');
      }
    });
  }
}
