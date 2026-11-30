import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

const passwordPattern = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!@#$%^&*()\-_=+[\]{};:,.<>?/]).{8,}$/;

export const usernameValidators = [
  (control: AbstractControl): ValidationErrors | null => {
    const value = String(control.value ?? '');
    if (value.length === 0) {
      return { required: true };
    }

    return /^[A-Za-z0-9]{3,20}$/.test(value) ? null : { username: true };
  },
];

export function passwordStrength(control: AbstractControl): ValidationErrors | null {
  const value = String(control.value ?? '');
  if (value.length === 0) {
    return { required: true };
  }

  return passwordPattern.test(value) ? null : { password: true };
}

export function optionalPassword(control: AbstractControl): ValidationErrors | null {
  const value = String(control.value ?? '');
  if (value.length === 0) {
    return null;
  }

  return passwordPattern.test(value) ? null : { password: true };
}

export function matchesField(otherName: string): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const other = control.parent?.get(otherName);
    if (other === null || other === undefined) {
      return null;
    }

    return control.value === other.value ? null : { mismatch: true };
  };
}
