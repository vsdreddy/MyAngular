import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-sync-dashboard',
  standalone: true,
  imports: [CommonModule],
  template: `<div class="sync-dashboard"><h2>Sync dashboard</h2><p>Phase 4: Real-time sync status.</p></div>`,
  styles: [`.sync-dashboard { padding: 1.5rem; }`]
})
export class SyncDashboardComponent {}
