import { Component, inject, signal } from '@angular/core';
import { AuthService } from '../../../../lib/services/auth.service';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NgClass, CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { finalize } from 'rxjs';
import { AuthApiService } from '../../../../lib/api/auth.api.service';
import { LoadingButtonComponent } from '../../../../lib/components/loading-button/loading-button.component';
import { ApiError } from '../../../../lib/types/shared.api.types';
import { ImagesApiService } from '../../../../lib/api/images.api.service';
import { SingedImageUploadParams } from '../../../../lib/types/images.types';

@Component({
  selector: 'app-completedoctor',
  imports: [ReactiveFormsModule, LoadingButtonComponent, CommonModule],
  templateUrl: './completedoctor.component.html'
})
export class CompletedoctorComponent {
  private readonly authApiService = inject(AuthApiService);
  private readonly authService = inject(AuthService);
  private readonly toastr = inject(ToastrService);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder);
  private readonly imagesApiService = inject(ImagesApiService);

  isLoading = signal(false);
  uploadingImage = signal(false);
  selectedImage = signal<File | null>(null);
  previewImageUrl = signal<string | null>(null);

  form = this.fb.nonNullable.group({
    nationalId: ['', Validators.required],
    pictureUrl: ['', Validators.required],
    hospitalName: ['', Validators.required],
    locationDescription: ['', Validators.required],
    workStart: ['', Validators.required],
    workEnd: ['', Validators.required],
    specialization: ['', Validators.required],
    qualifications: ['', Validators.required],
    yearsOfExperience: [0, [Validators.required, Validators.min(0)]],
    consultationFee: [0, [Validators.required, Validators.min(0)]],
    biography: ['', Validators.required],
  });

  onImageSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      const file = input.files[0];

      // Validate file type
      if (!file.type.match('image.*')) {
        this.toastr.error('Please select an image file');
        return;
      }

      // Validate file size (max 5MB)
      if (file.size > 5 * 1024 * 1024) {
        this.toastr.error('Image size should not exceed 5MB');
        return;
      }

      this.selectedImage.set(file);

      // Create preview
      const reader = new FileReader();
      reader.onload = (e) => {
        if (e.target?.result) {
          this.previewImageUrl.set(e.target.result as string);
        }
      };
      reader.readAsDataURL(file);
    }
  }

  uploadImage(): void {
    if (!this.selectedImage()) {
      this.toastr.error('Please select an image first');
      return;
    }

    this.uploadingImage.set(true);

    // First get signed params
    this.imagesApiService.signedParams('user_pictures')
      .subscribe({
        next: (response: any) => {
          const params = response as SingedImageUploadParams;

          // Then upload the image with the signed params
          this.imagesApiService.uploadImage(params, this.selectedImage()!, 'user_pictures')
            .subscribe({
              next: (uploadResponse: any) => {
                // Set the image URL in the form
                this.form.get('pictureUrl')!.setValue(uploadResponse.secure_url);
                this.uploadingImage.set(false);
                this.toastr.success('Image uploaded successfully');
              },
              error: (err) => {
                this.toastr.error(err.error?.message || 'Failed to upload image');
                console.error(err);
              }
            });
        },
        error: (err) => {
          this.toastr.error(err.error?.message || 'Failed to get upload parameters');
          console.error(err);
        }
      });
  }

  /**
   * Convert local time to UTC
   * @param localTime Time in format HH:MM (local timezone)
   * @returns The same time converted to UTC, still in HH:MM format
   */
  private convertLocalTimeToUTC(localTime: string): string {
    if (!localTime) return localTime;

    // Create a Date object using today's date and the provided time in local timezone
    const [hours, minutes] = localTime.split(':').map(Number);
    const localDate = new Date();
    localDate.setHours(hours, minutes, 0, 0); // Local time

    // Convert to UTC hours and minutes
    const utcHours = localDate.getUTCHours();
    const utcMinutes = localDate.getUTCMinutes();

    // Format as HH:MM
    return `${utcHours.toString().padStart(2, '0')}:${utcMinutes.toString().padStart(2, '0')}`;
  }

  submit(e: Event) {
    const formValues = this.form.getRawValue();

    if (!formValues.pictureUrl) {
      this.toastr.error('Please upload a profile picture');
      return;
    }

    // Create a copy of the form values for submission
    const dto = {
      ...formValues,
      // Convert local times to UTC before sending to backend
      workStart: this.convertLocalTimeToUTC(formValues.workStart),
      workEnd: this.convertLocalTimeToUTC(formValues.workEnd)
    };

    console.log('Submitting profile with UTC times:', dto);

    this.isLoading.set(true);
    this.authApiService.completeDoctorProfile(dto)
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
}
