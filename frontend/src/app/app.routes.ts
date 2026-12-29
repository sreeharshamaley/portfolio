import { Routes } from '@angular/router';
import { HomeComponent } from './home/home.component';
import { InboxComponent } from './inbox/inbox.component';

export const routes: Routes = [
  { path: '', component: HomeComponent },
  { path: 'inbox', component: InboxComponent },
  { path: '**', redirectTo: '' }
];
