import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-mailbox-list',
  standalone: true,
  imports: [CommonModule],
  template: `<div class="mailbox-list"><h2>Mailbox list</h2><p>Phase 2: Manage mailboxes per organization.</p></div>`,
  styles: [`.mailbox-list { padding: 1.5rem; }`]
})
export class MailboxListComponent {}
