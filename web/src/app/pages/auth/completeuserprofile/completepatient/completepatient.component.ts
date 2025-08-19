import { Component, CUSTOM_ELEMENTS_SCHEMA, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CompletePatienRequest } from '../../../../lib/types/auth.types';
import { AuthApiService } from '../../../../lib/api/auth.api.service';
import { Router } from '@angular/router';
import { NgClass, CommonModule } from '@angular/common';
import { AuthService } from '../../../../lib/services/auth.service';
import { ToastrService } from 'ngx-toastr';
import { ApiError } from '../../../../lib/types/shared.api.types';
import { finalize } from 'rxjs';
import { LoadingButtonComponent } from '../../../../lib/components/loading-button/loading-button.component';

@Component({
  selector: 'app-completepatient',
  imports: [ReactiveFormsModule, NgClass, CommonModule, LoadingButtonComponent],
  templateUrl: './completepatient.component.html',
  schemas: [],
})
export class CompletepatientComponent {
  private readonly authApiService = inject(AuthApiService);
  private readonly authService = inject(AuthService);
  private readonly toastr = inject(ToastrService);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder);

  isLoading = signal(false);
  currentDate = new Date().toISOString().split('T')[0]; // For date input max attribute

  form = this.fb.nonNullable.group({
    dateOfBirth: ['', Validators.required],
    gender: ['Male' as 'Male' | 'Female'],
    allergiesDescription: [''],
    chronicDiseasesDescription: [''],
    emergencyContactName: ['', Validators.required],
    emergencyContactPhone: ['', Validators.required],
  });

  submit(e: Event) {
    const dto: CompletePatienRequest = this.form.getRawValue();
    console.log(dto);

    const formattedDate = new Date(dto.dateOfBirth).toISOString();
    console.log('Formatted Date:', formattedDate);
    dto.dateOfBirth = formattedDate;

    this.isLoading.set(true);
    this.authApiService.completePatienProfile(dto)
    .pipe(finalize(() => this.isLoading.set(false)))
    .subscribe({
      next: (res) => {
        console.log(res);
        this.toastr.success('Profile completed successfully');
        this.authService.refreshToken().subscribe({
          next: (res) => {
            this.router.navigateByUrl('/');
          },
          error: (err) => {
            this.toastr.error(err.error?.message || 'Error refreshing session');
            console.error(err);
            this.router.navigateByUrl('/login');
          }
      });
      },
      error: (err) => {
        console.error(err);
        let e = err.error as ApiError;
        if (e) {
          this.toastr.error(e.message);
        } else {
          this.toastr.error('An error occurred');
        }
      },
    });
  }


  selectedDate: string = '';
  onDateChange(event: Event) {
    const input = event.target as HTMLInputElement;
    this.selectedDate = input.value;

    const formattedDate = new Date(this.selectedDate).toISOString();
    console.log('Selected Date:', formattedDate);
    this.form.patchValue({
      dateOfBirth: formattedDate,
    });
  }
}
