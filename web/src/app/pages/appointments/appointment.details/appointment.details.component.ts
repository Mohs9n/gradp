import { Component, OnInit, inject, signal, ElementRef, ViewChild, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { AppointmentsApiService } from '../../../lib/api/appointments.api.service';
import { AppointmentStatus, AppointmentType, GetAppointmentResponse } from '../../../lib/types/appointments.types';
import { ToastrService } from 'ngx-toastr';
import { AuthService } from '../../../lib/services/auth.service';
import { finalize } from 'rxjs';
import { DomSanitizer } from '@angular/platform-browser';

// Define the JitsiMeetExternalAPI interface
declare global {
  interface Window {
    JitsiMeetExternalAPI: any;
  }
}

@Component({
  selector: 'app-appointment-details',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './appointment.details.component.html',
  styleUrl: './appointment.details.component.css'
})
export class AppointmentDetailsComponent implements OnInit, OnDestroy {
  @ViewChild('jitsiContainer') jitsiContainer!: ElementRef;

  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private appointmentsService = inject(AppointmentsApiService);
  private toastr = inject(ToastrService);
  private authService = inject(AuthService);
  private sanitizer = inject(DomSanitizer);

  appointment = signal<GetAppointmentResponse | null>(null);
  loading = signal<boolean>(true);
  error = signal<string | null>(null);
  processing = signal<boolean>(false);
  isConfirmCancelModalOpen = signal<boolean>(false);
  showJitsiFrame = signal<boolean>(false);
  jitsiApiLoaded = signal<boolean>(false);
  jitsiScriptLoading = signal<boolean>(false);

  private jitsiApi: any = null;
  private readonly JITSI_API_URL = 'https://8x8.vc/vpaas-magic-cookie-f241a3ea8ad443bd8a7ed5754b1cfdd7/external_api.js';
  private readonly JITSI_DOMAIN = '8x8.vc';

  // Expose enums to template
  readonly AppointmentStatus = AppointmentStatus;
  readonly AppointmentType = AppointmentType;

  // Status that a doctor can set the appointment to
  availableStatusOptions = [
    { value: AppointmentStatus.Confirmed, label: 'Confirm' },
    { value: AppointmentStatus.InProgress, label: 'Start Session' },
    { value: AppointmentStatus.Completed, label: 'Complete' },
    { value: AppointmentStatus.NoShow, label: 'Mark as No-Show' }
  ];

  selectedStatus: AppointmentStatus | null = null;

  ngOnInit(): void {
    const appointmentId = this.route.snapshot.paramMap.get('id');
    if (!appointmentId) {
      this.error.set('No appointment ID provided');
      this.loading.set(false);
      return;
    }

    this.loadAppointment(Number(appointmentId));
  }

  ngOnDestroy(): void {
    this.disposeJitsiMeeting();
  }

  loadAppointment(appointmentId: number): void {
    this.loading.set(true);
    this.error.set(null);

    this.appointmentsService.getAppointmentById(appointmentId)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (data) => {
          this.appointment.set(data);

          // If the appointment is already in a final state, don't show status change options
          if (this.isAppointmentInFinalState(data.status)) {
            this.selectedStatus = null;
          } else {
            // Preselect next logical status based on current status
            this.selectedStatus = this.getNextLogicalStatus(data.status);
          }
        },
        error: (err) => {
          console.error('Error fetching appointment details:', err);
          this.error.set('Could not load appointment details. Please try again later.');
          this.toastr.error(err.error?.message || 'Failed to load appointment details');
        }
      });
  }

  // Load the Jitsi API script dynamically
  loadJitsiScript(): Promise<void> {
    return new Promise<void>((resolve, reject) => {
      if (window.JitsiMeetExternalAPI) {
        this.jitsiApiLoaded.set(true);
        resolve();
        return;
      }

      if (this.jitsiScriptLoading()) {
        const checkInterval = setInterval(() => {
          if (window.JitsiMeetExternalAPI) {
            clearInterval(checkInterval);
            this.jitsiApiLoaded.set(true);
            resolve();
          }
        }, 100);
        return;
      }

      this.jitsiScriptLoading.set(true);

      const script = document.createElement('script');
      script.src = this.JITSI_API_URL;
      script.async = true;
      script.onload = () => {
        this.jitsiApiLoaded.set(true);
        this.jitsiScriptLoading.set(false);
        resolve();
      };
      script.onerror = (error) => {
        this.jitsiScriptLoading.set(false);
        console.error('Error loading Jitsi Meet API:', error);
        reject(new Error('Failed to load Jitsi Meet API'));
      };

      document.body.appendChild(script);
    });
  }

  // Initialize and start the Jitsi meeting
  initJitsiMeeting(): void {
    if (!this.appointment() || !this.jitsiContainer) return;

    const appointmentData = this.appointment()!;
    const currentUser = this.authService.currentUser;
    const userName = currentUser ? `${currentUser.firstname} ${currentUser.lastname}` : 'Anonymous';
    const roomName = `beam_appointment_${appointmentData.id}`;

    const options = {
      roomName: `vpaas-magic-cookie-f241a3ea8ad443bd8a7ed5754b1cfdd7/${roomName}`,
      width: '100%',
      height: '500px',
      parentNode: this.jitsiContainer.nativeElement,
      userInfo: {
        displayName: userName
      },
      configOverwrite: {
        prejoinPageEnabled: false,
        startWithAudioMuted: true,
        startWithVideoMuted: true,
      },
      interfaceConfigOverwrite: {
        TOOLBAR_BUTTONS: [
          'microphone', 'camera', 'desktop', 'fullscreen',
          'fodeviceselection', 'hangup', 'chat',
          'settings', 'raisehand', 'videoquality', 'tileview'
        ]
      }
    };

    this.jitsiApi = new window.JitsiMeetExternalAPI(this.JITSI_DOMAIN, options);

    // Event listeners
    this.jitsiApi.addListener('videoConferenceJoined', () => {
      console.log('User joined the video conference');
    });

    this.jitsiApi.addListener('videoConferenceLeft', () => {
      console.log('User left the video conference');
      this.showJitsiFrame.set(false);
      this.disposeJitsiMeeting();
    });
  }

  // Dispose the Jitsi API when closing the meeting or navigating away
  disposeJitsiMeeting(): void {
    if (this.jitsiApi) {
      this.jitsiApi.dispose();
      this.jitsiApi = null;
    }
  }

  // Start or join the virtual session
  async toggleVirtualSession(): Promise<void> {
    const currentValue = this.showJitsiFrame();

    if (!currentValue) {
      try {
        // Load script and create meeting
        await this.loadJitsiScript();
        this.showJitsiFrame.set(true);

        // We need to wait for the next render cycle before the container is available
        setTimeout(() => {
          this.initJitsiMeeting();
        }, 0);
      } catch (error) {
        console.error('Failed to initialize Jitsi meeting:', error);
        this.toastr.error('Failed to initialize video meeting. Please try again.');
      }
    } else {
      // End the session
      this.showJitsiFrame.set(false);
      this.disposeJitsiMeeting();
    }
  }

  // Check if the appointment can be joined as a virtual session
  canJoinVirtual(): boolean {
    if (!this.appointment()) return false;

    const appointmentData = this.appointment()!;
    return this.isAppointmentType(AppointmentType.Virtual) &&
      appointmentData.status !== AppointmentStatus.Cancelled &&
      appointmentData.status !== AppointmentStatus.NoShow;
  }

  // Check if the appointment is eligible for starting a virtual session (for doctors)
  canStartVirtual(): boolean {
    if (!this.appointment() || !this.isDoctor()) return false;
    const appointmentData = this.appointment()!;
    return this.isAppointmentType(AppointmentType.Virtual) &&
      (appointmentData.status === AppointmentStatus.Confirmed ||
        appointmentData.status === AppointmentStatus.InProgress);
  }

  isAppointmentInFinalState(status: AppointmentStatus): boolean {
    return status === AppointmentStatus.Completed ||
      status === AppointmentStatus.Cancelled ||
      status === AppointmentStatus.NoShow;
  }

  getNextLogicalStatus(currentStatus: AppointmentStatus): AppointmentStatus {
    switch (currentStatus) {
      case AppointmentStatus.Scheduled:
        return AppointmentStatus.Confirmed;
      case AppointmentStatus.Confirmed:
        return AppointmentStatus.InProgress;
      case AppointmentStatus.InProgress:
        return AppointmentStatus.Completed;
      default:
        return AppointmentStatus.Confirmed;
    }
  }

  updateAppointmentStatus(): void {
    if (!this.selectedStatus || !this.appointment() || this.processing()) {
      return;
    }

    const appointmentId = this.appointment()!.id;

    this.processing.set(true);
    this.appointmentsService.updateAppointmentStatus(appointmentId, this.selectedStatus)
      .pipe(finalize(() => this.processing.set(false)))
      .subscribe({
        next: () => {
          this.toastr.success('Appointment status updated successfully');
          this.loadAppointment(appointmentId); // Refresh appointment data
        },
        error: (err) => {
          console.error('Error updating appointment status:', err);
          this.toastr.error(err.error?.message || 'Failed to update appointment status');
        }
      });
  }

  cancelAppointment(): void {
    if (!this.appointment() || this.processing()) {
      return;
    }

    const appointmentId = this.appointment()!.id.toString();

    this.processing.set(true);
    this.appointmentsService.cancelAppointment(appointmentId)
      .pipe(finalize(() => {
        this.processing.set(false);
        this.isConfirmCancelModalOpen.set(false);
      }))
      .subscribe({
        next: () => {
          this.toastr.success('Appointment cancelled successfully');
          this.loadAppointment(Number(appointmentId)); // Refresh appointment data
        },
        error: (err) => {
          console.error('Error cancelling appointment:', err);
          this.toastr.error(err.error?.message || 'Failed to cancel appointment');
        }
      });
  }

  openCancelConfirmation(): void {
    this.isConfirmCancelModalOpen.set(true);
  }

  closeCancelConfirmation(): void {
    this.isConfirmCancelModalOpen.set(false);
  }

  goBack(): void {
    this.router.navigate(['/']);
  }

  isDoctor(): boolean {
    return this.authService.currentUser?.role === 'Doctor';
  }

  isPatient(): boolean {
    return this.authService.currentUser?.role === 'Patient';
  }

  // Helper method to check if the user can cancel the appointment (patients only, and not in final state)
  canCancelAppointment(): boolean {
    if (!this.appointment()) return false;

    return this.isPatient() &&
      this.appointment()!.status !== AppointmentStatus.Completed &&
      this.appointment()!.status !== AppointmentStatus.Cancelled &&
      this.appointment()!.status !== AppointmentStatus.NoShow;
  }

  // Helper method to check if the user can update the appointment status (doctors only, and not in final state)
  canUpdateStatus(): boolean {
    if (!this.appointment()) return false;

    return this.isDoctor() && !this.isAppointmentInFinalState(this.appointment()!.status);
  }

  getStatusBadgeClass(status: AppointmentStatus): string {
    switch (status) {
      case AppointmentStatus.Scheduled:
        return 'badge-primary';
      case AppointmentStatus.Confirmed:
        return 'badge-secondary';
      case AppointmentStatus.InProgress:
        return 'badge-accent';
      case AppointmentStatus.Completed:
        return 'badge-success';
      case AppointmentStatus.Cancelled:
        return 'badge-error';
      case AppointmentStatus.NoShow:
        return 'badge-warning';
      default:
        return 'badge-ghost';
    }
  }

  getStatusText(status: AppointmentStatus): string {
    return AppointmentStatus[status];
  }

  // isAppointmentType(type: AppointmentType): boolean {
  //   if (!this.appointment()) return false;

  //   // Check if the appointment type is a string (enum name) or number (enum value)
  //   const appointmentType = this.appointment()!.type;
  //   if (typeof appointmentType === 'string') {
  //     // If it's a string, convert the string to enum value for comparison
  //     return AppointmentType[appointmentType as keyof typeof AppointmentType] === type;
  //   } else {
  //     // If it's already a number (enum value), compare directly
  //     return appointmentType === type;
  //   }
  // }

  isAppointmentType(type: AppointmentType): boolean {
    if (!this.appointment()) return false;

    return this.appointment()!.type === type;
  }
}
