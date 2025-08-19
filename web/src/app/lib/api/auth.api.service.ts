import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CompleteDoctorRequest, CompletePatienRequest, ConfirmEmailRequest, LoginRequest, LoginResponse, RegisterRequest } from '../types/auth.types';

@Injectable({
    providedIn: 'root',
})
export class AuthApiService {
    private readonly baseUrl = environment.apiUrl + '/api/auth';
    private readonly usersBaseUrl = environment.apiUrl + '/api/users';

    constructor(private http: HttpClient) {}

    login(credentials: LoginRequest) {
        return this.http.post<LoginResponse>(`${this.baseUrl}/login`, credentials, {withCredentials: true});
    }

    logout(): Observable<any> {
        return this.http.post(`${this.baseUrl}/logout`, null , {withCredentials: true});
    }

    refreshToken(): Observable<any> {
        return this.http.post(`${this.baseUrl}/refresh-token`, null, {withCredentials: true});
    }

    completePatienProfile(dto: CompletePatienRequest) {
        return this.http.put(`${this.usersBaseUrl}/complete-patient-profile`, dto, {withCredentials: true});
    }

    completeDoctorProfile(dto: CompleteDoctorRequest) {
        return this.http.put(`${this.usersBaseUrl}/complete-doctor-profile`, dto, {withCredentials: true});
    }

    register(dto: RegisterRequest) {
        return this.http.post(`${this.baseUrl}/register`, dto);
    }

    confirmEmail(dto: ConfirmEmailRequest) {
        return this.http.put(`${this.baseUrl}/confirm-email`, dto);
    }

    resendEmailConfirmation(email: string) {
        return this.http.post(`${this.baseUrl}/request-otp`, {type: 0, email: email });
    }
}