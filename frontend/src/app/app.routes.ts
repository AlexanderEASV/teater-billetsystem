import { inject } from '@angular/core';
import { Router, Routes } from '@angular/router';
import { Forestillinger } from './forestillinger/forestillinger';
import { Pladskort } from './pladskort/pladskort';
import { Godkend } from './godkend/godkend';
import { Login } from './login/login';
import { Admin } from './admin/admin';
import { AuthService } from './auth.service';

const kunForMedarbejdere = () => inject(AuthService).erLoggetInd() || inject(Router).parseUrl('/login');

export const routes: Routes = [
  { path: '', component: Forestillinger },
  { path: 'pladskort/:id', component: Pladskort },
  { path: 'godkend/:id', component: Godkend },
  { path: 'login', component: Login },
  { path: 'admin', component: Admin, canActivate: [kunForMedarbejdere] }
];
