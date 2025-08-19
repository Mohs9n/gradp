export interface DoctorsSearchRequest {
    SearchQuery: string,
    MaxConsultationFee: number | undefined,
    IsApproved: boolean | undefined,
    Page: number,
    PageSize: number,
}

export interface DoctorSearchResult {
    id: string;
    fullname: string;
    pictureUrl: string;
    specialization: string;
    hospitalName: string;
    locationDescription: string;
    consultationFee: number;
    yearsOfExperience: number;
    isApproved: boolean;
    workStart: string;
    workEnd: string;
}


export interface DoctorProfile {
    id: string;
    email: string;
    firstname: string;
    lastname: string;
    role: string;
    nationalId: string;
    pictureUrl: string;
    hospitalName: string;
    locationDescription: string;
    workStart: string;
    workEnd: string;
    specialization: string;
    qualifications: string;
    yearsOfExperience: number;
    isApproved: boolean;
    consultationFee: number;
    biography: string;
}
  