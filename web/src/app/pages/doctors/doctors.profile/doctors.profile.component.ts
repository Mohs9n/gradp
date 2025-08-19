import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { DoctorsApiService } from '../../../lib/api/doctors.api.service';
import { DoctorProfile } from '../../../lib/types/doctors.types';
import { ToastrService } from 'ngx-toastr';
import { catchError, throwError } from 'rxjs';
import { format } from 'date-fns';

@Component({
  selector: 'app-doctors.profile',
  imports: [CommonModule, RouterModule],
  templateUrl: './doctors.profile.component.html',
  styleUrl: './doctors.profile.component.css'
})
export class DoctorsProfileComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private doctorsService = inject(DoctorsApiService);
  private toastr = inject(ToastrService);

  doctorProfile = signal<DoctorProfile | null>(null);
  loading = signal<boolean>(true);
  error = signal<string | null>(null);

  ngOnInit(): void {
    const doctorId = this.route.snapshot.paramMap.get('id');
    if (doctorId) {
      this.fetchDoctorProfile(doctorId);
    } else {
      this.error.set('Doctor ID not found');
      this.loading.set(false);
    }
  }

  fetchDoctorProfile(id: string): void {
    this.loading.set(true);
    this.doctorsService.profile(id)
      .pipe(
        catchError(err => {
          this.error.set('Failed to load doctor profile');
          this.loading.set(false);
          this.toastr.error('Could not load doctor profile');
          console.error('Error loading doctor profile:', err);
          return throwError(() => err);
        })
      )
      .subscribe(profile => {
        this.doctorProfile.set(profile);
        this.loading.set(false);
      });
  }


  formatTimeDisplay(timeUtc: string): string {
    try {
        const now = new Date();
        const today = `${now.getFullYear()}-${String(now.getMonth() + 1).padStart(2, '0')}-${String(now.getDate()).padStart(2, '0')}`;
        const dateString = `${today}T${timeUtc}Z`;
        const date = new Date(dateString);

        // Format the time in the user's local timezone
        return format(date, 'h:mm a');
    } catch (error) {
        console.error('Error formatting time:', error);
        return timeUtc; // Return original value if parsing fails
    }
  }
}
