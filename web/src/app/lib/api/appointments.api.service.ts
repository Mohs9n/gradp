import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { AppointmentStatus, AvailableSlotsResponse, BookAppointmentRequest, GetAppointmentResponse } from '../types/appointments.types';

@Injectable({
  providedIn: 'root'
})
export class AppointmentsApiService {
  private readonly http = inject(HttpClient);

  private readonly baseUrl = environment.apiUrl + '/api';

  bookAppointment(request: BookAppointmentRequest) {
    return this.http.post(`${this.baseUrl}/appointments/book`, request, { withCredentials: true });
  }

  doctorAvaliableSlots(doctorId: string, date: string) {
    return this.http.get<AvailableSlotsResponse>(`${this.baseUrl}/appointments/available-slots`, {
      params: {
        doctorId,
        date
      }
    });
  }

  cancelAppointment(appointmentId: string) {
    return this.http.post(`${this.baseUrl}/appointments/${appointmentId}/cancel`, {}, { withCredentials: true });
  }

  getAppointmentById(appointmentId: number) {
    return this.http.get<GetAppointmentResponse>(`${this.baseUrl}/appointments/${appointmentId}`, { withCredentials: true });
  }

  getCurrentUserAppointments(startDate?: string, endDate?: string, status?: AppointmentStatus) {
    return this.http.get<GetAppointmentResponse[]>(`${this.baseUrl}/appointments`, {
      params: {
        startDate: startDate || '',
        endDate: endDate || '',
        status: status ? AppointmentStatus[status] : ''
      }
    });
  }

  updateAppointmentStatus(appointmentId: number, status: AppointmentStatus) {
    return this.http.put(`${this.baseUrl}/appointments/${appointmentId}/status`, { status }, { withCredentials: true });
  }

  getPatientUpcomingAppointment() {
    return this.http.get<GetAppointmentResponse>(`${this.baseUrl}/appointments/upcoming/patient`, { withCredentials: true });
  }
}
