import { Component, input, output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DurationEnum, ProgressionEnum, SeverityEnum, Symptom, SymptomAnswers } from '../../../../lib/types/ml.types';

@Component({
  selector: 'app-symptom-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './symptom-card.component.html',
  styleUrl: './symptom-card.component.css'
})
export class SymptomCardComponent  {
  symptom = input.required<Symptom>();
  previousAnswers = input.required<SymptomAnswers>();
  symptomAnswers = output<SymptomAnswers>();


  onSeverityChange(value: SeverityEnum) {
    // If severity is set to None (0), reset duration and progression
    if (value === SeverityEnum.None) {
      this.symptomAnswers.emit({
        severity: value,
        duration: DurationEnum.None,
        progression: ProgressionEnum.Stable
      });
    } else {
      // If changing from None to any severity, set duration to at least Weeks (1)
      const currentDuration = this.previousAnswers().duration;
      const newDuration = currentDuration === DurationEnum.None ? DurationEnum.Weeks : currentDuration;

      this.symptomAnswers.emit({
        ...this.previousAnswers(),
        severity: value,
        duration: newDuration
      });
    }
  }

  onDurationChange(value: DurationEnum) {
    // No need to handle None case, as None button is removed for duration
    this.symptomAnswers.emit({
      ...this.previousAnswers(),
      duration: value
    });
  }

  onProgressionChange(value: ProgressionEnum) {
    this.symptomAnswers.emit({
      ...this.previousAnswers(),
      progression: value
    });
  }
}