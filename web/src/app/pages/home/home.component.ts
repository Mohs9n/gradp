import { Component, OnInit, inject, signal } from '@angular/core';
import { AuthService } from '../../lib/services/auth.service';
import { AsyncPipe, CommonModule, DatePipe } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { AdminDashboardComponent } from './admin.dashboard/admin.dashboard.component';
import { DoctorDashboardComponent } from './doctor.dashboard/doctor.dashboard.component';
import { AppointmentsApiService } from '../../lib/api/appointments.api.service';
import { GetAppointmentResponse } from '../../lib/types/appointments.types';
import { catchError, of } from 'rxjs';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [
    AsyncPipe,
    CommonModule,
    DatePipe,
    AdminDashboardComponent,
    DoctorDashboardComponent,
    RouterModule
  ],
  templateUrl: './home.component.html'
})
export class HomeComponent implements OnInit {
  private readonly router = inject(Router);
  private readonly authService = inject(AuthService);
  private readonly appointmentsService = inject(AppointmentsApiService);

  user$ = this.authService.user$;
  upcomingAppointment = signal<GetAppointmentResponse | null>(null);
  loadingAppointment = signal<boolean>(false);

  ngOnInit(): void {
    if (this.isPatient()) {
      this.fetchUpcomingAppointment();
    }
  }

  fetchUpcomingAppointment(): void {
    this.loadingAppointment.set(true);

    this.appointmentsService.getPatientUpcomingAppointment()
      .pipe(
        catchError(() => {
          // If the API returns an error (like 404 NotFound), just return null
          this.loadingAppointment.set(false);
          return of(null);
        })
      )
      .subscribe(appointment => {
        this.upcomingAppointment.set(appointment);
        this.loadingAppointment.set(false);
      });
  }

  isAdmin() {
    const user = this.authService.currentUser;
    return user && user.role === 'Admin';
  }

  isDoctor() {
    const user = this.authService.currentUser;
    return user && user.role === 'Doctor';
  }

  isPatient() {
    const user = this.authService.currentUser;
    return user && user.role === 'Patient';
  }

  goToSymptoms() {
    this.router.navigate(['/ml/symptoms']);
  }
}
