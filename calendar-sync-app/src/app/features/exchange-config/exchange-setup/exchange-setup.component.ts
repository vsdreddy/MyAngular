import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-exchange-setup',
  standalone: true,
  imports: [CommonModule],
  template: `<div class="exchange-setup"><h2>Exchange setup</h2><p>Phase 2: Configure Exchange Server connection.</p></div>`,
  styles: [`.exchange-setup { padding: 1.5rem; }`]
})
export class ExchangeSetupComponent {}
