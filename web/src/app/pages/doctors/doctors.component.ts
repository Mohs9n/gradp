import { Component, inject, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { DoctorsApiService } from '../../lib/api/doctors.api.service';
import { DoctorsSearchRequest } from '../../lib/types/doctors.types';
import { Router } from '@angular/router';

@Component({
  selector: 'app-doctors',
  imports: [ReactiveFormsModule],
  templateUrl: './doctors.component.html',
  styleUrl: './doctors.component.css'
})
export class DoctorsComponent {
  toastr = inject(ToastrService)
  doctorsService = inject(DoctorsApiService)
  router = inject(Router)

  searchQuery = new FormControl('')

  submit() {
    if (this.searchQuery.invalid) {
      return;
    }
    this.router.navigate(['/doctors/search'], { queryParams: { searchQuery: this.searchQuery.getRawValue() } });
  }
}
