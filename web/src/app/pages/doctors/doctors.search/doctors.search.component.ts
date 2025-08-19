import { Component, inject, input, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { DoctorsApiService } from '../../../lib/api/doctors.api.service';
import { DoctorSearchResult, DoctorsSearchRequest } from '../../../lib/types/doctors.types';
import { CommonModule } from '@angular/common';
import { PaginatedResult } from '../../../lib/types/shared.api.types';

@Component({
  selector: 'app-doctors.search',
  imports: [ReactiveFormsModule, CommonModule, RouterModule],
  templateUrl: './doctors.search.component.html',
  styleUrl: './doctors.search.component.css'
})
export class DoctorsSearchComponent {
  ngOnInit() {
    console.log(this.searchQuery());
    let val = this.searchQuery() ?? '';
    this.searchQueryInput.setValue(val)
    this.search()
  }
  readonly searchQuery = input('');

  toastr = inject(ToastrService)
  doctorsService = inject(DoctorsApiService)
  router = inject(Router)

  data = signal<DoctorSearchResult[]>([])
  paginationInfo = signal<{ page: number, pageSize: number, totalCount: number, totalPages: number }>({
    page: 1,
    pageSize: 10,
    totalCount: 0,
    totalPages: 0
  })
  loading = signal<boolean>(false)

  searchQueryInput = new FormControl('')

  search(page: number = 1) {
    let seachVal = this.searchQueryInput.getRawValue() ?? '';
    this.loading.set(true);

    let dto: DoctorsSearchRequest = {
      SearchQuery: seachVal,
      Page: page,
      PageSize: 10,
      IsApproved: undefined,
      MaxConsultationFee: undefined
    }

    this.doctorsService.search(dto)
      .subscribe({
        next: (res: PaginatedResult<DoctorSearchResult>) => {
          this.data.set(res.data);
          this.paginationInfo.set(res.paginationInfo);
          console.log(this.data());
          this.router.navigateByUrl('/doctors/search');
          this.loading.set(false);
        },
        error: (err) => {
          this.toastr.error(err.error?.message || 'Error fetching doctors.');
          console.error(err);
          this.loading.set(false);
        },
      });
  }

  changePage(page: number) {
    if (page >= 1 && page <= this.paginationInfo().totalPages) {
      this.search(page);
    }
  }

  get pages(): number[] {
    const totalPages = this.paginationInfo().totalPages;
    const currentPage = this.paginationInfo().page;

    let startPage = Math.max(1, currentPage - 2);
    let endPage = Math.min(totalPages, currentPage + 2);

    // Adjust if we're near the start or end
    if (currentPage <= 3) {
      endPage = Math.min(5, totalPages);
    } else if (currentPage >= totalPages - 2) {
      startPage = Math.max(1, totalPages - 4);
    }

    return Array.from({ length: (endPage - startPage + 1) }, (_, i) => startPage + i);
  }
}
