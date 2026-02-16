import { Routes } from '@angular/router';
import { DashboardComponent } from './features/dashboard/dashboard.component';
import { OrganizationListComponent } from './features/organization/organization-list/organization-list.component';
import { OrganizationCreateComponent } from './features/organization/organization-create/organization-create.component';
import { OrganizationSettingsComponent } from './features/organization/organization-settings/organization-settings.component';
import { ExchangeSetupComponent } from './features/exchange-config/exchange-setup/exchange-setup.component';
import { MailboxListComponent } from './features/exchange-config/mailbox-list/mailbox-list.component';
import { SalesforceConnectComponent } from './features/salesforce-config/salesforce-connect/salesforce-connect.component';
import { SyncDashboardComponent } from './features/sync-management/sync-dashboard/sync-dashboard.component';
import { SyncLogsComponent } from './features/sync-management/sync-logs/sync-logs.component';
import { FieldMappingComponent } from './features/sync-management/field-mapping/field-mapping.component';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
  { path: 'dashboard', component: DashboardComponent },
  {
    path: 'organization',
    children: [
      { path: '', component: OrganizationListComponent },
      { path: 'create', component: OrganizationCreateComponent },
      { path: ':id', component: OrganizationSettingsComponent }
    ]
  },
  {
    path: 'exchange',
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'setup' },
      { path: 'setup', component: ExchangeSetupComponent },
      { path: 'mailboxes', component: MailboxListComponent }
    ]
  },
  { path: 'salesforce', component: SalesforceConnectComponent },
  {
    path: 'sync',
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      { path: 'dashboard', component: SyncDashboardComponent },
      { path: 'logs', component: SyncLogsComponent },
      { path: 'field-mapping', component: FieldMappingComponent }
    ]
  },
  { path: '**', redirectTo: 'dashboard' }
];
