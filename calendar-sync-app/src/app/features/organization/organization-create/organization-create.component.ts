import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { OrganizationService } from '../../../core/services/organization.service';

@Component({
  selector: 'app-organization-create',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  template: `
    <div class="org-create">
      <h2>Create organization</h2>
      <form [formGroup]="form" (ngSubmit)="onSubmit()">
        <div>
          <label>Name</label>
          <input formControlName="name" type="text" />
          @if (form.get('name')?.invalid && form.get('name')?.touched) {
            <span class="error">Name is required.</span>
          }
        </div>
        <div>
          <label>Subscription tier</label>
          <select formControlName="subscriptionTier">
            <option value="Free">Free</option>
            <option value="Standard">Standard</option>
            <option value="Enterprise">Enterprise</option>
          </select>
        </div>
        <button type="submit" [disabled]="form.invalid || submitting">Create</button>
        <a routerLink="/organization">Cancel</a>
      </form>
    </div>
  `,
  styles: [`.org-create { padding: 1.5rem; } .error { color: red; }`]
})
export class OrganizationCreateComponent {
  private readonly fb = inject(FormBuilder);
  private readonly orgService = inject(OrganizationService);
  private readonly router = inject(Router);

  form = this.fb.nonNullable.group({
    name: ['', Validators.required],
    subscriptionTier: ['Standard']
  });
  submitting = false;

  onSubmit(): void {
    if (this.form.invalid || this.submitting) return;
    this.submitting = true;
    this.orgService.create(this.form.getRawValue()).subscribe((org) => {
      this.submitting = false;
      if (org) this.router.navigate(['/organization', org.id]);
    });
  }
}
