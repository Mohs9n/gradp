import { Component, OnInit, inject, input, signal } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { MLApiService } from '../../../../lib/api/ml.api.service';
import { MRIScanHistoryResponse } from '../../../../lib/types/ml.types';
import { AuthService } from '../../../../lib/services/auth.service';
import { ToastrService } from 'ngx-toastr';
import { finalize } from 'rxjs';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-scan.history',
  imports: [CommonModule, DatePipe, RouterModule],
  templateUrl: './scan.history.component.html',
  styleUrl: './scan.history.component.css'
})
export class ScanHistoryComponent implements OnInit {
  private mlService = inject(MLApiService);
  private authService = inject(AuthService);
  private toastr = inject(ToastrService);
  userId = input('userId');

  scanHistory = signal<MRIScanHistoryResponse[]>([]);
  loading = signal<boolean>(true);
  error = signal<string | null>(null);

  ngOnInit(): void {
    this.fetchScanHistory();
    console.log('patientId:', this.userId());
  }

  fetchScanHistory(): void {
    let userId: string | undefined = undefined;
    if (this.userId()) {
      userId = this.userId();
    }


    if (!userId) {
      const currentUser = this.authService.currentUser;
  
      if (!currentUser || !currentUser.id) {
        this.error.set('User not found');
        this.loading.set(false);
        return;
      }
      userId = currentUser.id;
    }

    this.loading.set(true);
    this.mlService.mriScanHistory(userId)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (response) => {
          this.scanHistory.set(response);
        },
        error: (err) => {
          console.error('Error fetching scan history:', err);
          this.error.set('Failed to load scan history');
          this.toastr.error(err.error?.message || 'Could not load scan history');
        }
      });
  }
}
