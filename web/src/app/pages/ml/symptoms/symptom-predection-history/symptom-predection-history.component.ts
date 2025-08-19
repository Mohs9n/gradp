import { Component, OnInit, inject, input, signal } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { MLApiService } from '../../../../lib/api/ml.api.service';
import { ModelSymptomHistoryResponse } from '../../../../lib/types/ml.types';
import { AuthService } from '../../../../lib/services/auth.service';
import { ToastrService } from 'ngx-toastr';
import { finalize } from 'rxjs';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-symptom-predection-history',
  imports: [CommonModule, DatePipe, RouterModule],
  templateUrl: './symptom-predection-history.component.html',
  styleUrl: './symptom-predection-history.component.css'
})
export class SymptomPredectionHistoryComponent implements OnInit {
  private mlService = inject(MLApiService);
  private authService = inject(AuthService);
  private toastr = inject(ToastrService);
  userId = input('userId');

  symptomsHistory = signal<ModelSymptomHistoryResponse[]>([]);
  loading = signal<boolean>(true);
  error = signal<string | null>(null);

  ngOnInit(): void {
    this.fetchSymptomsHistory();
    console.log('patientId:', this.userId());
  }

  fetchSymptomsHistory(): void {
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
    this.mlService.symptomsHistory(userId)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (response) => {
          this.symptomsHistory.set(response);
        },
        error: (err) => {
          console.error('Error fetching symptoms history:', err);
          this.error.set('Failed to load symptoms history');
          this.toastr.error(err.error?.message || 'Could not load symptoms history');
        }
      });
  }
}
