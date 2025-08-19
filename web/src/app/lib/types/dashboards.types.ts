export interface AdminDashboardData {
    appointmentsCount: number;
    patientsCount: number;
    doctorsCount: number;
    scansCount: number;
};

export interface DoctorDashboardData {
    completedAppointmentsCount: number;
    activeAppointments: {
        id: number;
        patientId: string;
        patientName: string;
        appointmentDateTime: string; // ISO 8601 format
        status: string;
    }[]
}