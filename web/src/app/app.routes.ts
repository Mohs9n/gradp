import { Routes } from '@angular/router';
import { HomeComponent } from './pages/home/home.component';
import { LoginComponent } from './pages/auth/login/login.component';
import { PagenotfoundComponent } from './pages/layout/pagenotfound/pagenotfound.component';
import { adminAuthGuard, authguardGuard } from './lib/guards/authguard.guard';
import { CompleteuserprofileComponent } from './pages/auth/completeuserprofile/completeuserprofile.component';
import { RegisterComponent } from './pages/auth/register/register.component';
import { ScanComponent } from './pages/ml/scan/scan.component';
import { DoctorsComponent } from './pages/doctors/doctors.component';
import { SymptomsComponent } from './pages/ml/symptoms/symptoms.component';
import { DoctorsSearchComponent } from './pages/doctors/doctors.search/doctors.search.component';
import { DoctorsProfileComponent } from './pages/doctors/doctors.profile/doctors.profile.component';
import { ScanHistoryComponent } from './pages/ml/scan/scan.history/scan.history.component';
import { SymptomPredectionHistoryComponent } from './pages/ml/symptoms/symptom-predection-history/symptom-predection-history.component';
import { SymptomPredectionDetailsComponent } from './pages/ml/symptoms/symptom-predection-details/symptom-predection-details.component';
import { DoctorsManagementComponent } from './pages/home/admin.dashboard/doctors.management/doctors.management.component';
import { AppointmentBookingComponent } from './pages/doctors/appointment.booking/appointment.booking.component';
import { AppointmentDetailsComponent } from './pages/appointments/appointment.details/appointment.details.component';

export const routes: Routes = [
  {
    path: '',
    component: HomeComponent
  },
  {
    path: 'ml',
    canActivateChild: [authguardGuard],
    children: [
      {
        path: 'symptoms',
        component: SymptomsComponent
      },
      {
        path: 'symptoms/history',
        component: SymptomPredectionHistoryComponent
      },
      {
        path: 'symptoms/details/:id',
        component: SymptomPredectionDetailsComponent
      },
      {
        path: 'scan',
        component: ScanComponent
      },
      {
        path: 'scan/history',
        component: ScanHistoryComponent
      }
    ]
  },
  {
    path: 'profile',
    canActivateChild: [authguardGuard],
    children: [
      {
        path: 'complete',
        component: CompleteuserprofileComponent
      }
    ]
  },
  {
    path: 'admin',
    canActivateChild: [adminAuthGuard],
    children: [
      {
        path: 'doctors',
        component: DoctorsManagementComponent
      }
    ]
  },
  {
    path: 'appointments/:id',
    canActivate: [authguardGuard],
    component: AppointmentDetailsComponent,
  },
  {
    path: 'doctors',
    component: DoctorsComponent
  },
  {
    path: 'doctors/search',
    component: DoctorsSearchComponent
  },
  {
    path: 'doctors/profile/:id',
    component: DoctorsProfileComponent
  },
  {
    path: 'doctors/appointment/:id',
    component: AppointmentBookingComponent,
    canActivate: [authguardGuard]
  },
  {
    path: 'login',
    component: LoginComponent
  },
  {
    path: 'register',
    component: RegisterComponent
  },
  {
    path: '**',
    component: PagenotfoundComponent
  }
];