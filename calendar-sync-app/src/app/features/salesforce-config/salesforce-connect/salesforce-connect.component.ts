import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-salesforce-connect',
  standalone: true,
  imports: [CommonModule],
  template: `<div class="salesforce-connect"><h2>Salesforce connect</h2><p>Phase 3: OAuth and Salesforce connection.</p></div>`,
  styles: [`.salesforce-connect { padding: 1.5rem; }`]
})
export class SalesforceConnectComponent {}
