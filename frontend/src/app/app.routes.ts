import { Routes } from '@angular/router';
import { Forestillinger } from './forestillinger/forestillinger';
import { Pladskort } from './pladskort/pladskort';
import { Godkend } from './godkend/godkend';

export const routes: Routes = [
  { path: '', component: Forestillinger },
  { path: 'pladskort/:id', component: Pladskort },
  { path: 'godkend/:id', component: Godkend }
];
