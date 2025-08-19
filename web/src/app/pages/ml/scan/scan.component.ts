import { NgClass } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MLApiService } from '../../../lib/api/ml.api.service';
import { MLMRIResponse } from '../../../lib/types/ml.types';
import { ToastrService } from 'ngx-toastr';
import { LoadingButtonComponent } from "../../../lib/components/loading-button/loading-button.component";
import { catchError, finalize, firstValueFrom, map, Observable, switchMap, tap, throwError } from 'rxjs';
import { ImagesApiService } from '../../../lib/api/images.api.service';
import { SingedImageUploadParams } from '../../../lib/types/images.types';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-scan',
  imports: [ReactiveFormsModule, NgClass, LoadingButtonComponent, RouterModule],
  templateUrl: './scan.component.html',
  styleUrls: ['./scan.component.css'],
})
export class ScanComponent {
  private readonly fb = inject(FormBuilder);
  private readonly ml = inject(MLApiService);
  private readonly toastr = inject(ToastrService);
  private readonly imagesApiService = inject(ImagesApiService);

  mriResponse = signal<MLMRIResponse | null>(null);
  isLoading = signal(false);
  isDragging = signal(false);

  uploadingImage = signal(false);
  selectedImage = signal<File | null>(null);
  scanImageUrl = signal<string | null>(null);

  imageSrc = signal<string | null>(null);

  onDragOver(event: DragEvent) {
    event.preventDefault();
    event.stopPropagation();
    this.isDragging.set(true);
  }

  onDragLeave(event: DragEvent) {
    event.preventDefault();
    event.stopPropagation();
    this.isDragging.set(false);
  }

  onDrop(event: DragEvent) {
    event.preventDefault();
    event.stopPropagation();
    this.isDragging.set(false);

    const files = event.dataTransfer?.files;
    if (!files?.length) return;

    this.processFile(files[0]);
  }

  onFileSelected(event: Event) {
    const input = event.target as HTMLInputElement;
    if (!input.files?.length) return;

    this.processFile(input.files[0]);
  }

  resetImage() {
    this.selectedImage.set(null);
    this.imageSrc.set(null);
    this.mriResponse.set(null);
    this.scanImageUrl.set(null);
  }

  processFile(file: File) {
    if (!file.type.startsWith('image/')) {
      this.toastr.error('Please upload an image file.');
      return;
    }
    if (file.size > 2 * 1024 * 1024) {
      this.toastr.error('File is too big (max 2MB).');
      return;
    }

    this.selectedImage.set(file);
    this.mriResponse.set(null);
    
    const reader = new FileReader();
    reader.onload = () => {
      this.imageSrc.set(reader.result as string);
    };
    reader.readAsDataURL(file);
  }

  getConfidenceLevel(confidence: number | undefined): 'high' | 'medium' | 'low' {
    if (confidence === undefined) return 'low';

    if (confidence >= 0.85) return 'high';
    if (confidence >= 0.70) return 'medium';
    return 'low';
  }

  async submit() {
    if (this.selectedImage() == null) {
      return;
    }
    this.mriResponse.set(null);
    this.isLoading.set(true);

    try {
      await firstValueFrom(this.uploadImage$());

      if (this.scanImageUrl() == null) {
        this.toastr.error('Failed to upload image');
        this.isLoading.set(false);
        return;
      }

      this.ml.mri(this.scanImageUrl()!)
        .pipe(finalize(() => this.isLoading.set(false)))
        .subscribe({
          next: (res) => {
            this.mriResponse.set(res);
          },
          error: (err) => {
            this.toastr.error(err.error?.message || 'Error processing the image.');
            console.error(err);
          },
        });
    } catch (error) {
      this.isLoading.set(false);
      this.toastr.error('An error occurred while processing your request.');
      console.error(error);
    }
  }

  uploadImage$(): Observable<string> {
    if (!this.selectedImage()) {
      this.toastr.error('Please select an image first');
      return throwError(() => new Error('No image selected'));
    }
  
    this.uploadingImage.set(true);
  
    return this.imagesApiService.signedParams('mri_scans').pipe(
      switchMap((params: SingedImageUploadParams) =>
        this.imagesApiService.uploadImage(params, this.selectedImage()!, 'mri_scans')
      ),
      tap((uploadResponse: any) => {
        const url = uploadResponse.secure_url;
        this.scanImageUrl.set(url);
      }),
      map((uploadResponse: any) => uploadResponse.secure_url),
      finalize(() => this.uploadingImage.set(false))
    );
  }
}
