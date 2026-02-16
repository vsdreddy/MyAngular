import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="dashboard">
      <h1>Calendar Sync Dashboard</h1>
      <p>Welcome. Use the navigation to manage organizations, Exchange, Salesforce, and sync.</p>
      <nav>
        <a routerLink="/organization">Organizations</a> |
        <a routerLink="/exchange">Exchange Config</a> |
        <a routerLink="/salesforce">Salesforce</a> |
        <a routerLink="/sync">Sync Management</a>
      </nav>
    </div>
  `,
  styles: [`.dashboard { padding: 1.5rem; } nav { margin-top: 1rem; } a { margin-right: 0.5rem; }`]
})
export class DashboardComponent {}
