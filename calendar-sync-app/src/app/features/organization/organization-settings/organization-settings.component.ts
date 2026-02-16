import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { OrganizationService } from '../../../core/services/organization.service';
import type { Organization } from '../../../shared/models/organization.model';

@Component({
  selector: 'app-organization-settings',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  template: `
    <div class="org-settings">
      <h2>Organization settings</h2>
      @if (loading) { <p>Loading...</p> }
      @if (organization && form) {
        <form [formGroup]="form" (ngSubmit)="onSubmit()">
          <div>
            <label>Name</label>
            <input formControlName="name" type="text" />
          </div>
          <div>
            <label>Subscription tier</label>
            <select formControlName="subscriptionTier">
              <option value="Free">Free</option>
              <option value="Standard">Standard</option>
              <option value="Enterprise">Enterprise</option>
            </select>
          </div>
          <div>
            <label><input formControlName="isActive" type="checkbox" /> Active</label>
          </div>
          <button type="submit" [disabled]="form.invalid || submitting">Save</button>
          <a routerLink="/organization">Back to list</a>
        </form>
      } @else if (!loading && !organization) {
        <p>Organization not found.</p>
        <a routerLink="/organization">Back to list</a>
      }
    </div>
  `,
  styles: [`.org-settings { padding: 1.5rem; }`]
})
export class OrganizationSettingsComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly fb = inject(FormBuilder);
  private readonly orgService = inject(OrganizationService);

  organization: Organization | null = null;
  form = this.fb.nonNullable.group({
    name: ['', Validators.required],
    subscriptionTier: ['Standard'],
    isActive: [true]
  });
  loading = true;
  submitting = false;

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      this.loading = false;
      return;
    }
    this.orgService.getById(id).subscribe((org) => {
      this.organization = org ?? null;
      this.loading = false;
      if (org) {
        this.form.patchValue({
          name: org.name,
          subscriptionTier: org.subscriptionTier,
          isActive: org.isActive
        });
      }
    });
  }

  onSubmit(): void {
    if (!this.organization || this.form.invalid || this.submitting) return;
    this.submitting = true;
    this.orgService.update(this.organization.id, this.form.getRawValue()).subscribe(() => {
      this.submitting = false;
    });
  }
}
