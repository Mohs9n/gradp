import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { AdminDashboardData, DoctorDashboardData } from '../types/dashboards.types';

@Injectable({
  providedIn: 'root'
})
export class DashboardsApiService {
  private readonly http = inject(HttpClient);

  private readonly baseUrl = environment.apiUrl + '/api';

  getAdminDashboard() {
    return this.http.get<AdminDashboardData>(`${this.baseUrl}/dashboards/admin`, { withCredentials: true });
  }

  getDoctorDashboard() {
    return this.http.get<DoctorDashboardData>(`${this.baseUrl}/dashboards/doctor`, { withCredentials: true });
  }

  adminToggleDoctorApproval(doctorId: string, approve: boolean) {
    return this.http.patch(`${this.baseUrl}/users/doctors/${doctorId}/toggle-approval`, { doctorId, approve }, { withCredentials: true });
  }
}