import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { DoctorProfile, DoctorSearchResult, DoctorsSearchRequest } from '../types/doctors.types';
import { PaginatedResult } from '../types/shared.api.types';

@Injectable({
  providedIn: 'root'
})
export class DoctorsApiService {
  private readonly http = inject(HttpClient);

  private readonly baseUrl = environment.apiUrl + '/api/users/doctors';

  search(request: DoctorsSearchRequest) {
    let params = new HttpParams();

    if (request.MaxConsultationFee !== undefined) {
      params = params.set('MaxConsultationFee', request.MaxConsultationFee.toString());
    }
    if (request.IsApproved !== undefined) {
      params = params.set('IsApproved', request.IsApproved.toString());
    }
    params = params.set('SearchQuery', request.SearchQuery);
    params = params.set('Page', request.Page.toString());
    params = params.set('PageSize', request.PageSize.toString());

    return this.http.get<PaginatedResult<DoctorSearchResult>>(`${this.baseUrl}/search`, { params, withCredentials: true });
  }

  profile(id: string) {
    return this.http.get<DoctorProfile>(`${this.baseUrl}/${id}`)
  }
}
