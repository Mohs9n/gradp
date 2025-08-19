import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { AppointmentsApiService } from '../../../lib/api/appointments.api.service';
import { DoctorsApiService } from '../../../lib/api/doctors.api.service';
import { ToastrService } from 'ngx-toastr';
import { AppointmentType, AvailableSlotsResponse, BookAppointmentRequest } from '../../../lib/types/appointments.types';
import { DoctorProfile } from '../../../lib/types/doctors.types';
import { format, parse } from 'date-fns';

@Component({
    selector: 'app-appointment-booking',
    standalone: true,
    imports: [CommonModule, RouterModule, ReactiveFormsModule],
    templateUrl: './appointment.booking.component.html',
    styleUrl: './appointment.booking.component.css'
})
export class AppointmentBookingComponent implements OnInit {
    private route = inject(ActivatedRoute);
    private router = inject(Router);
    private fb = inject(FormBuilder);
    private appointmentsService = inject(AppointmentsApiService);
    private doctorsService = inject(DoctorsApiService);
    private toastr = inject(ToastrService);

    // Doctor information
    doctorId = signal<string>('');
    doctorProfile = signal<DoctorProfile | null>(null);

    // Date and time selection
    // Initialize with today's date
    selectedDate = signal<Date>(new Date());
    // Available slots come from backend as ISO strings without Z (e.g., "2025-05-31T11:30:00")
    availableSlots = signal<string[]>([]);
    selectedSlot = signal<string | null>(null);

    // Loading and error states
    loading = signal<boolean>(false);
    loadingSlots = signal<boolean>(false);
    error = signal<string | null>(null);

    // Expose appointment types to template
    readonly appointmentTypes = AppointmentType;

    // Form
    bookingForm: FormGroup;

    constructor() {
        this.bookingForm = this.fb.group({
            reasonForVisit: ['', Validators.required],
            patientNotes: [''],
            appointmentType: [AppointmentType.InPerson, Validators.required]
        });
    }

    ngOnInit(): void {
        // Get doctor ID from route parameters
        this.route.params.subscribe(params => {
            const id = params['id'];
            if (id) {
                this.doctorId.set(id);
                this.loadDoctorProfile(id);
                this.loadAvailableSlots(id, format(this.selectedDate(), "yyyy-MM-dd'Z'"));
            } else {
                this.error.set('Doctor ID not found in URL');
            }
        });
    }

    loadDoctorProfile(doctorId: string): void {
        this.loading.set(true);
        this.doctorsService.profile(doctorId).subscribe({
            next: (profile) => {
                this.doctorProfile.set(profile);
                this.loading.set(false);
            },
            error: (err) => {
                console.error('Error loading doctor profile:', err);
                this.error.set('Failed to load doctor information');
                this.loading.set(false);
                this.toastr.error(err.error?.message || 'Could not load doctor profile');
            }
        });
    }

    loadAvailableSlots(doctorId: string, date: string): void {
        this.loadingSlots.set(true);
        this.availableSlots.set([]);
        this.selectedSlot.set(null);

        this.appointmentsService.doctorAvaliableSlots(doctorId, date).subscribe({
            next: (response: AvailableSlotsResponse) => {
                // Store the available slots from the backend
                // Note: The slots come in format "2025-05-31T11:30:00" without timezone info
                this.availableSlots.set(response.availableSlots);

                // Display a notice about timezone conversion if there are available slots
                if (response.availableSlots.length > 0) {
                    // Get the browser's timezone for display
                    const timezone = this.getUserTimezone();

                    // Only display the toast once per session to avoid spamming the user
                    const toastKey = `timezone_toast_${doctorId}_${date}`;
                    if (!sessionStorage.getItem(toastKey)) {
                        sessionStorage.setItem(toastKey, 'shown');
                        this.toastr.info(`Appointment times are converted to your local timezone (${timezone})`, 'Timezone Information');
                    }
                }

                this.loadingSlots.set(false);
            },
            error: (err) => {
                console.error('Error loading available slots:', err);
                this.loadingSlots.set(false);
                this.toastr.error(err.error?.message || 'Could not load available appointment slots');
            }
        });
    }

    onDateChange(event: Event): void {
        const value = (event.target as HTMLInputElement).value;
        if (value) {
            const newDate = new Date(value);
            this.selectedDate.set(newDate);

            // Format date in UTC for the API call
            // Use the date string only without timezone offset to ensure proper handling by backend
            this.loadAvailableSlots(this.doctorId(), format(newDate, "yyyy-MM-dd'Z'"));
        }
    }

    selectSlot(slot: string): void {
        this.selectedSlot.set(slot);
    }

    formatTimeDisplay(isoTime: string): string {
        try {
            // Based on the backend response, we know that available slots are in format: 
            // "2025-05-31T11:30:00" (ISO datetime without the Z UTC designator)

            // Adding 'Z' to treat the time as UTC
            const utcTime = isoTime.endsWith('Z') ? isoTime : `${isoTime}Z`;

            // Parse the datetime string to a Date object (which will convert to local)
            const dateTime = new Date(utcTime);

            // Format the time in the user's local timezone
            return format(dateTime, 'h:mm a');
        } catch (error) {
            console.error('Error formatting time:', error);
            return isoTime; // Return original value if parsing fails
        }
    }

    // Helper method to get the user's timezone for the template
    getUserTimezone(): string {
        return Intl.DateTimeFormat().resolvedOptions().timeZone;
    }

    bookAppointment(): void {
        if (!this.bookingForm.valid || !this.selectedSlot()) {
            this.toastr.warning('Please complete all required fields and select an appointment time');
            return;
        }

        const formValues = this.bookingForm.value;

        // Get the selected time slot (e.g., "2025-05-31T11:30:00") from the backend
        const timeSlot = this.selectedSlot() || '';

        // The backend expects the same format it provided, but we need to make sure 
        // it's valid for the API. Since the backend provides these without the "Z",
        // we need to send them back in the same format
        const request: BookAppointmentRequest = {
            doctorId: this.doctorId(),
            appointmentDateTime: timeSlot + 'Z', // Send as-is to match what the backend expects
            duration: '00:30:00', // 30-minute appointment
            reasonForVisit: formValues.reasonForVisit,
            patientNotes: formValues.patientNotes,
            type: formValues.appointmentType
        };

        this.loading.set(true);
        this.appointmentsService.bookAppointment(request).subscribe({
            next: () => {
                this.loading.set(false);
                this.toastr.success('Appointment booked successfully');
                // Navigate back to doctor profile or to appointment list
                this.router.navigate(['/doctors/profile', this.doctorId()]);
            },
            error: (err) => {
                console.error('Error booking appointment:', err);
                this.loading.set(false);
                this.toastr.error(err.error?.message || 'Failed to book appointment');
            }
        });
    }
}