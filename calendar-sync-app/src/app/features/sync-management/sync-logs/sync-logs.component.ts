import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-sync-logs',
  standalone: true,
  imports: [CommonModule],
  template: `<div class="sync-logs"><h2>Sync logs</h2><p>Phase 4: View sync logs and errors.</p></div>`,
  styles: [`.sync-logs { padding: 1.5rem; }`]
})
export class SyncLogsComponent {}
