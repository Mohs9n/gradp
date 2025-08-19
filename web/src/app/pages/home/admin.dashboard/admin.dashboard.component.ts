import { Component, OnDestroy, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DashboardsApiService } from '../../../lib/api/dashboards.api.service';
import { AdminDashboardData } from '../../../lib/types/dashboards.types';
import { Subscription, finalize, interval } from 'rxjs';
import { ToastrService } from 'ngx-toastr';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './admin.dashboard.component.html',
  styleUrl: './admin.dashboard.component.css'
})
export class AdminDashboardComponent implements OnInit, OnDestroy {
  private dashboardService = inject(DashboardsApiService);
  private toastr = inject(ToastrService);

  dashboardData = signal<AdminDashboardData | null>(null);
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

    this.dashboardService.getAdminDashboard()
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
          console.error('Error fetching admin dashboard data:', err);
          if (!this.dashboardData()) { // Only show error if we don't have any data yet
            this.error.set('Failed to load dashboard data');
            if (showLoading) {
              this.toastr.error(err.error?.message || 'Could not load dashboard data');
            }
          }
        }
      });
  }
}
