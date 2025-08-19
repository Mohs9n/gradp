import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function passwordStrengthValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    if (!control.value) {
      return null;
    }

    const hasMinLength = control.value.length >= 8;
    const hasLowercase = /[a-z]/.test(control.value);
    const hasUppercase = /[A-Z]/.test(control.value);
    const hasNumber = /[0-9]/.test(control.value);
    const hasSpecialChar = /[^\w\s]/.test(control.value);

    const isValid = hasMinLength && hasLowercase && hasUppercase && hasNumber && hasSpecialChar;

    if (!isValid) {
      return {
        passwordStrength: {
          hasMinLength,
          hasLowercase,
          hasUppercase,
          hasNumber,
          hasSpecialChar,
        },
      };
    }

    return null;
  };
}
