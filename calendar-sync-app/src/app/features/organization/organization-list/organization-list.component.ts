import { Component, OnInit, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { OrganizationService } from '../../../core/services/organization.service';
import type { Organization } from '../../../shared/models/organization.model';

@Component({
  selector: 'app-organization-list',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="org-list">
      <h2>Organizations</h2>
      <a routerLink="create">Create organization</a>
      @if (loading) { <p>Loading...</p> }
      @if (organizations.length) {
        <ul>
          @for (org of organizations; track org.id) {
            <li>
              <a [routerLink]="['/organization', org.id]">{{ org.name }}</a>
              ({{ org.subscriptionTier }})
            </li>
          }
        </ul>
      } @else if (!loading) {
        <p>No organizations yet.</p>
      }
    </div>
  `,
  styles: [`.org-list { padding: 1.5rem; } ul { list-style: none; padding: 0; } li { margin: 0.5rem 0; }`]
})
export class OrganizationListComponent implements OnInit {
  private readonly orgService = inject(OrganizationService);
  organizations: Organization[] = [];
  loading = true;

  ngOnInit(): void {
    this.orgService.getAll().subscribe((list) => {
      this.organizations = list ?? [];
      this.loading = false;
    });
  }
}
