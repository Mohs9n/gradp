export interface LoginRequest {
    email: string;
    password: string;
}

export interface LoginResponse {
    accessToken: string;
    accessTokenExpirationTime: string;
    refreshToken: string;
    refreshTokenExpirationTime: string;
    user: BasicUserInfo;
}

export interface BasicUserInfo {
    id: string;
    role: string;
    firstname: string;
    lastname: string;
    email: string;
    emailConfirmed: boolean;
    isProfileCompleted: boolean;
}

export interface CompletePatienRequest {
    dateOfBirth: string;
    gender: 'Male' | 'Female',
    allergiesDescription: string;
    chronicDiseasesDescription: string;
    emergencyContactName: string;
    emergencyContactPhone: string;
}

export interface CompleteDoctorRequest {
    nationalId: string;
    pictureUrl: string;
    hospitalName: string;
    locationDescription: string;
    workStart: string;
    workEnd: string;
    specialization: string;
    qualifications: string;
    yearsOfExperience: number;
    consultationFee: number;
    biography: string;
}


export interface RegisterRequest {
    firstName: string;
    lastName: string;
    email: string;
    password: string;
    confirmPassword: string;
    role: 'Patient' | 'Doctor';
}

export interface ConfirmEmailRequest {
    email: string;
    token: string;
}