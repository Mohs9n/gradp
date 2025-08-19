import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DoctorsApiService } from '../../../../lib/api/doctors.api.service';
import { DoctorSearchResult } from '../../../../lib/types/doctors.types';
import { DashboardsApiService } from '../../../../lib/api/dashboards.api.service';
import { PaginatedResult } from '../../../../lib/types/shared.api.types';
import { ToastrService } from 'ngx-toastr';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs';

@Component({
  selector: 'app-doctors-management',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './doctors.management.component.html',
  styleUrl: './doctors.management.component.css'
})
export class DoctorsManagementComponent implements OnInit {
  private doctorsService = inject(DoctorsApiService);
  private dashboardService = inject(DashboardsApiService);
  private toastr = inject(ToastrService);

  // Doctors data
  doctors = signal<DoctorSearchResult[]>([]);
  paginationInfo = signal<PaginatedResult<DoctorSearchResult>['paginationInfo'] | null>(null);
  loading = signal<boolean>(true);
  error = signal<string | null>(null);

  // Search and filter parameters
  searchQuery = signal<string>('');
  maxFee = signal<number | undefined>(undefined);
  showApproved = signal<boolean | undefined>(undefined);

  // Pagination parameters
  currentPage = signal<number>(1);
  pageSize = signal<number>(10);

  // Toggle approval tracking
  processingDoctorIds = new Set<string>();

  ngOnInit(): void {
    this.loadDoctors();
  }

  loadDoctors(): void {
    this.loading.set(true);

    this.doctorsService.search({
      SearchQuery: this.searchQuery(),
      MaxConsultationFee: this.maxFee(),
      IsApproved: this.showApproved(),
      Page: this.currentPage(),
      PageSize: this.pageSize()
    }).pipe(
      finalize(() => this.loading.set(false))
    ).subscribe({
      next: (result) => {
        this.doctors.set(result.data);
        this.paginationInfo.set(result.paginationInfo);
        this.error.set(null);
      },
      error: (err) => {
        console.error('Error fetching doctors:', err);
        this.error.set('Failed to load doctors data.');
        this.toastr.error(err.error?.message || 'Could not load doctors data.');
      }
    });
  }

  onSearch(query: string): void {
    this.searchQuery.set(query);
    this.currentPage.set(1); // Reset to first page when searching
    this.loadDoctors();
  }

  onMaxFeeChange(value: string): void {
    // Properly handle the max fee change by converting to number when needed
    this.maxFee.set(value ? Number(value) : undefined);
    this.onFilterChange();
  }

  onFilterChange(): void {
    this.currentPage.set(1); // Reset to first page when filters change
    this.loadDoctors();
  }

  onPageChange(page: number): void {
    this.currentPage.set(page);
    this.loadDoctors();
  }

  toggleDoctorApproval(doctor: DoctorSearchResult): void {
    if (this.processingDoctorIds.has(doctor.id)) {
      return; // Prevent double-clicking while processing
    }

    this.processingDoctorIds.add(doctor.id);
    const newApprovalStatus = !doctor.isApproved;

    this.dashboardService.adminToggleDoctorApproval(doctor.id, newApprovalStatus)
      .pipe(
        finalize(() => {
          this.processingDoctorIds.delete(doctor.id);
        })
      )
      .subscribe({
        next: () => {
          const actionText = newApprovalStatus ? 'approved' : 'unapproved';
          this.toastr.success(`Doctor ${doctor.fullname} has been ${actionText}.`);

          // Update local state
          this.doctors.update(doctors => doctors.map(d => {
            if (d.id === doctor.id) {
              return { ...d, isApproved: newApprovalStatus };
            }
            return d;
          }));
        },
        error: (err) => {
          console.error('Error toggling doctor approval:', err);
          this.toastr.error(err.error?.message || 'Failed to update doctor approval status.');
        }
      });
  }

  isProcessing(doctorId: string): boolean {
    return this.processingDoctorIds.has(doctorId);
  }

  getValueAsNumber(inputElement: HTMLInputElement): number | undefined {
    const value = inputElement.value;
    if (value === null || value.trim() === '') {
      return undefined;
    }
    const num = Number(value);
    return isNaN(num) ? undefined : num; // Or handle NaN as you see fit, e.g., return 0 or throw error
  }

}
