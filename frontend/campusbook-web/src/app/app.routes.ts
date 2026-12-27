import { Routes } from '@angular/router';
import { LoginComponent } from './features/auth/login/login.component';
import { RessourcesComponent } from './features/ressources/ressources.component';
import { LayoutComponent } from './layout/layout.component';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  {
    path: 'login',
    component: LoginComponent
  },
  {
    path: '',
    component: LayoutComponent,
    canActivate: [authGuard],
    canActivateChild: [authGuard],
    children: [
      {
        path: '',
        redirectTo: 'ressources',
        pathMatch: 'full'
      },
      {
        path: 'ressources',
        component: RessourcesComponent
      }
    ]
  },
  {
    path: '**',
    redirectTo: ''
  }
];
