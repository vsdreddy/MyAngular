import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-field-mapping',
  standalone: true,
  imports: [CommonModule],
  template: `<div class="field-mapping"><h2>Field mapping</h2><p>Phase 4: Configure Exchange ↔ Salesforce field mapping.</p></div>`,
  styles: [`.field-mapping { padding: 1.5rem; }`]
})
export class FieldMappingComponent {}
