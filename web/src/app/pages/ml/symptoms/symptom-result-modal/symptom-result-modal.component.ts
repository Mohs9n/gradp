import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { SymptomsModelResult } from '../../../../lib/types/ml.types';

@Component({
    selector: 'app-symptom-result-modal',
    standalone: true,
    imports: [CommonModule, RouterModule],
    templateUrl: './symptom-result-modal.component.html',
    styleUrl: './symptom-result-modal.component.css'
})
export class SymptomResultModalComponent {
    @Input() isOpen = false;
    @Input() result: SymptomsModelResult | null = null;
    @Output() close = new EventEmitter<void>();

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

    getBadgeClass(risk: string): string {
        switch (risk.toLowerCase()) {
            case 'low':
                return 'badge-success';
            case 'moderate':
                return 'badge-warning';
            case 'high':
                return 'badge-danger';
            default:
                return '';
        }
    }

    onClose() {
        this.close.emit();
    }
}
