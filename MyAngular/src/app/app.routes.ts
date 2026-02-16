import { Routes } from '@angular/router';
import { PageContentComponent } from './page-content/page-content.component';

export const routes: Routes = [
  {
    path: '',
    component: PageContentComponent,
    data: {
      title: 'Home',
      content: 'Welcome to MyAngular. This is the Home page. Use the left navigation to explore the application.'
    }
  },
  {
    path: 'dashboard',
    component: PageContentComponent,
    data: {
      title: 'Dashboard',
      content: 'This is the Dashboard. Here you can view an overview of your key metrics and activities.'
    }
  },
  {
    path: 'book-of-work',
    component: PageContentComponent,
    data: {
      title: 'Book of Work',
      content: 'This is the Book of Work. Manage and track your work items and backlog here.'
    }
  },
  {
    path: 'clients',
    component: PageContentComponent,
    data: {
      title: 'Clients',
      content: 'This is the Clients section. View and manage your client information and relationships.'
    }
  },
  {
    path: 'households',
    component: PageContentComponent,
    data: {
      title: 'Households',
      content: 'This is the Households section. Organize and manage household data and members.'
    }
  },
  {
    path: 'tasks',
    component: PageContentComponent,
    data: {
      title: 'Tasks',
      content: 'This is the Tasks section. Create, assign, and track tasks across the application.'
    }
  },
  {
    path: 'calendar',
    component: PageContentComponent,
    data: {
      title: 'Calendar',
      content: 'This is the Calendar. View and manage your schedule, events, and appointments.'
    }
  },
  {
    path: 'reports',
    component: PageContentComponent,
    data: {
      title: 'Reports',
      content: 'This is the Reports section. Generate and view reports and analytics.'
    }
  },
  { path: '**', redirectTo: '' }
];
