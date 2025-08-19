export enum AppointmentStatus {
    Scheduled = 'Scheduled',
    Confirmed = 'Confirmed',
    InProgress = 'InProgress',
    Completed = 'Completed',
    Cancelled = 'Cancelled',
    NoShow = 'NoShow'
}

export enum AppointmentType {
    InPerson = 'InPerson',
    Virtual = 'Virtual'
}

export interface BookAppointmentRequest {
    doctorId: string;
    appointmentDateTime: string; // ISO 8601 format
    duration: string; // Duration in HH:mm:ss format
    reasonForVisit?: string; // Optional reason for the visit
    patientNotes?: string; // Optional notes from the patient
    type: AppointmentType; // Type of appointment (in-person or virtual)
}

export interface CancelledAppointmentResponse {
    id: number;
    status: AppointmentStatus;
    message: string;
}


export interface GetAppointmentResponse {
    id: number;
    patient: {
        id: string;
        name: string;
    };
    doctor: {
        id: string;
        name: string;
    };
    appointmentDateTime: string; // ISO 8601 format
    duration: string; // Duration in HH:mm:ss format
    status: AppointmentStatus;
    type: AppointmentType; // Type of appointment (in-person or virtual)
    reasonForVisit?: string; // Optional reason for the visit
    patientNotes?: string; // Optional notes from the patient
    createdAt: string; // ISO 8601 format
}

export interface AvailableSlotsResponse {
    doctorId: string;
    doctorName: string;
    date: string; // ISO 8601 format
    workStart: string; // ISO 8601 format
    workEnd: string; // ISO 8601 format
    availableSlots: string[]; // Array of ISO 8601 formatted strings, always 30 minutes apart (15:30:00, 16:00:00, etc.)
}