import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { MLMRIResponse, ModelSymptomHistoryResponse, MRIScanHistoryResponse, SymptomsModelDetailsResponse, SymptomsModelRequest, SymptomsModelResult } from '../types/ml.types';

@Injectable({
  providedIn: 'root'
})
export class MLApiService {
  private readonly http = inject(HttpClient);

  private readonly baseUrl = environment.apiUrl + '/api/predictions';

  mri(scanImageUrl: string) {
    const formData = new FormData();
    formData.append('scanUrl', scanImageUrl);
    return this.http.post<MLMRIResponse>(`${this.baseUrl}/mri`, formData, { withCredentials: true });
  }

  mriScanHistory(userId: string) {
    return this.http.get<MRIScanHistoryResponse[]>(`${this.baseUrl}/patient/${userId}/scans`, { withCredentials: true });
  }
  
  
  symptoms(request: SymptomsModelRequest) {
    return this.http.post<SymptomsModelResult>(`${this.baseUrl}/symptoms`, request, { withCredentials: true })
  }
  
  symptomsHistory(userId: string) {
    return this.http.get<ModelSymptomHistoryResponse[]>(`${this.baseUrl}/patient/${userId}/symptoms`, { withCredentials: true });
  }
  
  symptomsDetails(predictionId: number) {
    return this.http.get<SymptomsModelDetailsResponse>(`${this.baseUrl}/symptoms/${predictionId}`, { withCredentials: true });
  }
}
