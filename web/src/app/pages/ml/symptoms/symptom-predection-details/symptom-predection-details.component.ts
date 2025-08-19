import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { MLApiService } from '../../../../lib/api/ml.api.service';
import { SymptomsModelDetailsResponse } from '../../../../lib/types/ml.types';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { finalize } from 'rxjs';
import { AuthService } from '../../../../lib/services/auth.service';

@Component({
    selector: 'app-symptom-predection-details',
    imports: [CommonModule, DatePipe, RouterModule],
    templateUrl: './symptom-predection-details.component.html',
    styleUrl: './symptom-predection-details.component.css'
})
export class SymptomPredectionDetailsComponent implements OnInit {
    private mlService = inject(MLApiService);
    private toastr = inject(ToastrService);
    private route = inject(ActivatedRoute);
    private authService = inject(AuthService);

    symptomsDetails = signal<SymptomsModelDetailsResponse | null>(null);
    loading = signal<boolean>(true);
    error = signal<string | null>(null);

    ngOnInit(): void {
        this.fetchSymptomsDetails();
    }

    fetchSymptomsDetails(): void {
        const predictionId = Number(this.route.snapshot.paramMap.get('id'));

        if (isNaN(predictionId)) {
            this.error.set('Invalid prediction ID');
            this.loading.set(false);
            return;
        }

        this.loading.set(true);
        this.mlService.symptomsDetails(predictionId)
            .pipe(finalize(() => this.loading.set(false)))
            .subscribe({
                next: (response) => {
                    this.symptomsDetails.set(response);
                    console.log(this.symptomsDetails());
                },
                error: (err) => {
                    console.error('Error fetching symptoms details:', err);
                    this.error.set('Failed to load symptoms details');
                    this.toastr.error(err.error?.message || 'Could not load symptoms details');
                }
            });
    }

    getRiskClass(risk: string): string {
        switch (risk.toLowerCase()) {
            case 'low':
                return 'text-success';
            case 'moderate':
                return 'text-warning';
            case 'high':
                return 'text-error';
            default:
                return '';
        }
    }
    
    getHistoryLink() {
        if (this.symptomsDetails()?.patientId && this.authService.currentUser?.role !== 'Patient') {
            return ['/ml/symptoms/history', {userId: this.symptomsDetails()?.patientId}];
        }
        return ['/ml/symptoms/history'];
    }
}
