import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { BikeService } from '../../bike.service';

@Component({
  selector: 'app-create',
  templateUrl: './create.component.html',
  styleUrls: ['./create.component.scss']
})
export class CreateComponent {
  form: FormGroup;
  submitting = false;
  errorMessage: string | null = null;

  constructor(
    private fb: FormBuilder,
    private bikeService: BikeService,
    private router: Router
  ) {
    this.form = this.fb.group({
      manufacturer: ['', [Validators.required, Validators.maxLength(100)]],
      model: ['', [Validators.required, Validators.maxLength(100)]],
      category: ['', [Validators.required, Validators.maxLength(100)]],
      price: [null, [Validators.required, Validators.min(0.01), Validators.max(100000)]],
      colour: ['', [Validators.required, Validators.maxLength(50)]],
      weightKg: [null, [Validators.required, Validators.min(0.1), Validators.max(1000)]],
      imgUrl: ['', [Validators.maxLength(500)]]
    });
  }

  get f() { return this.form.controls; }

  submit() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting = true;
    this.errorMessage = null;

    this.bikeService.create(this.form.value).subscribe({
      next: (bike) => {
        this.router.navigate(['/details', bike.ref]);
      },
      error: (err) => {
        this.submitting = false;
        this.errorMessage = err.error?.message ?? 'An error occurred. Please try again.';
      }
    });
  }
}
