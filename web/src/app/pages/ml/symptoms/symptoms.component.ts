import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SymptomCardComponent } from "./symptom-card/symptom-card.component";
import { DurationEnum, ProgressionEnum, SeverityEnum, Symptom, SymptomAnswers, SymptomsModelResult, symptoms } from '../../../lib/types/ml.types';
import { ToastrService } from 'ngx-toastr';
import { MLApiService } from '../../../lib/api/ml.api.service';
import { finalize } from 'rxjs';
import { SymptomsModelRequest } from '../../../lib/types/ml.types';
import { SymptomResultModalComponent } from './symptom-result-modal/symptom-result-modal.component';

@Component({
  selector: 'app-symptoms',
  standalone: true,
  imports: [CommonModule, SymptomCardComponent, SymptomResultModalComponent],
  templateUrl: './symptoms.component.html',
  styleUrl: './symptoms.component.css'
})
export class SymptomsComponent {
  private readonly ml = inject(MLApiService);
  private readonly toastr = inject(ToastrService);

  index = signal(0);
  isLoading = signal(false);
  isModalOpen = signal(false);
  assessmentResult = signal<SymptomsModelResult | null>(null);
  Math = Math;


  constructor() {
    this.answers = this.symptoms.map(() => ({
      severity: SeverityEnum.None,
      duration: DurationEnum.None,
      progression: ProgressionEnum.Stable
    }));
  }

  onSymptomAnsers(symptomAnswers: SymptomAnswers) {
    if (symptomAnswers.severity === SeverityEnum.None) {
      symptomAnswers.duration = DurationEnum.None;
      symptomAnswers.progression = ProgressionEnum.Stable;
    } else if (symptomAnswers.duration === DurationEnum.None) {
      symptomAnswers.duration = DurationEnum.Weeks;
    }

    this.answers[this.index()] = symptomAnswers;
    console.log(this.answers);
  }

  previous() {
    console.log(this.answers);
    if (this.index() > 0) {
      this.index.update(i => i - 1);
    }
  }
  next() {
    console.log(this.answers);
    if (this.index() < this.symptoms.length - 1) {
      this.index.update(i => i + 1);
    }
  }
  answers: SymptomAnswers[] = [];
  symptoms = symptoms;

  submit() {
    const hasIncompleteAnswers = this.answers.some(answer =>
      (answer.severity > SeverityEnum.None && answer.progression === undefined)
    );

    if (hasIncompleteAnswers) {
      this.toastr.warning('Please complete all required fields for symptoms with severity.');
      return;
    }

    let dto: SymptomsModelRequest = {
      symptoms: this.symptoms.map((symptom, index) => {
        const currentAnswer = this.answers[index];
        if (!currentAnswer) {
          throw new Error(`Missing answer for symptom: ${symptom.name}`);
        }
        return {
          name: symptom.name,
          answers: currentAnswer
        };
      })
    }

    this.isLoading.set(true);
    this.ml.symptoms(dto)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (res) => {
          // Store result and show modal
          this.assessmentResult.set(res);
          this.isModalOpen.set(true);

          // Show notification based on risk level
          const riskLevel = res.risk.toLowerCase();
          if (riskLevel === 'high') {
            this.toastr.error(`High risk detected (${Math.round(res.probability * 100)}%). Please consult a doctor.`);
          } else if (riskLevel === 'moderate') {
            this.toastr.warning(`Moderate risk detected (${Math.round(res.probability * 100)}%).`);
          } else {
            this.toastr.success(`Low risk detected (${Math.round(res.probability * 100)}%).`);
          }
        },
        error: (err) => {
          this.toastr.error('Error processing your symptoms.');
          console.error(err);
        },
      });
  }

  closeModal() {
    this.isModalOpen.set(false);
  }
}