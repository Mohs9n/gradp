import { Component, inject } from '@angular/core';
import { AuthService } from '../../../lib/services/auth.service';
import { AsyncPipe } from '@angular/common';
import { CompletepatientComponent } from "./completepatient/completepatient.component";
import { CompletedoctorComponent } from "./completedoctor/completedoctor.component";
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-completeuserprofile',
  imports: [AsyncPipe, CompletepatientComponent, CompletedoctorComponent],
  templateUrl: './completeuserprofile.component.html'
})
export class CompleteuserprofileComponent {
  private readonly router = inject(Router);
  private readonly authService = inject(AuthService);
  private readonly toastr = inject(ToastrService);
  user$ = this.authService.user$;

  constructor() {
    this.user$.subscribe(user => {
      if (user) {
        // if (user.isProfileCompleted) {
        //   this.toastr.error('Profile already completed');
        //   this.router.navigateByUrl('/');
        // }
      }
    });
  }
}
