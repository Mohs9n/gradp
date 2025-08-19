import { Component, OnDestroy, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DashboardsApiService } from '../../../lib/api/dashboards.api.service';
import { DoctorDashboardData } from '../../../lib/types/dashboards.types';
import { Subscription, finalize, interval } from 'rxjs';
import { ToastrService } from 'ngx-toastr';
import { RouterModule } from '@angular/router';
import { AuthService } from '../../../lib/services/auth.service';

@Component({
  selector: 'app-doctor-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './doctor.dashboard.component.html',
  styleUrl: './doctor.dashboard.component.css'
})
export class DoctorDashboardComponent implements OnInit, OnDestroy {
  private dashboardService = inject(DashboardsApiService);
  private authService = inject(AuthService);
  private toastr = inject(ToastrService);

  dashboardData = signal<DoctorDashboardData | null>(null);
  loading = signal<boolean>(true);
  error = signal<string | null>(null);

  // Auto-refresh related properties
  private refreshInterval = 30000; // 30 seconds
  private autoRefreshSubscription?: Subscription;
  lastUpdated = signal<Date>(new Date());

  ngOnInit(): void {
    this.fetchDashboardData();
    this.setupAutoRefresh();
  }

  ngOnDestroy(): void {
    // Clean up subscriptions to prevent memory leaks
    this.autoRefreshSubscription?.unsubscribe();
  }

  setupAutoRefresh(): void {
    // Set up interval for auto-refresh
    this.autoRefreshSubscription = interval(this.refreshInterval).subscribe(() => {
      if (!this.loading()) { // Only refresh if not currently loading
        this.fetchDashboardData(false); // Pass false to avoid showing loading indicator
      }
    });
  }

  fetchDashboardData(showLoading: boolean = true): void {
    if (showLoading) {
      this.loading.set(true);
    }

    const doctorId = this.authService.currentUser?.id;

    if (!doctorId) {
      this.error.set('Doctor ID not found');
      this.loading.set(false);
      this.toastr.error('Authentication error: Doctor ID not found');
      return;
    }

    this.dashboardService.getDoctorDashboard()
      .pipe(finalize(() => {
        if (showLoading) {
          this.loading.set(false);
        }
      }))
      .subscribe({
        next: (data) => {
          this.dashboardData.set(data);
          this.lastUpdated.set(new Date());
          this.error.set(null);
        },
        error: (err) => {
          console.error('Error fetching doctor dashboard data:', err);
          if (!this.dashboardData()) { // Only show error if we don't have any data yet
            this.error.set('Failed to load dashboard data');
            if (showLoading) {
              this.toastr.error(err.error?.message || 'Could not load dashboard data');
            }
          }
        }
      });
  }

  // Helper methods to safely access dashboard data
  getActiveAppointments() {
    return this.dashboardData()?.activeAppointments || [];
  }

  hasActiveAppointments() {
    return this.getActiveAppointments().length > 0;
  }
}
