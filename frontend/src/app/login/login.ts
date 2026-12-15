import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthService } from '../auth.service';

@Component({
  imports: [FormsModule],
  selector: 'app-login',
  styleUrl: './login.css',
  templateUrl: './login.html',
})
export class Login {
  private auth = inject(AuthService);
  private router = inject(Router);

  brugernavn = '';
  password = '';
  besked = signal('');

  login(formularGyldig: boolean) {
    this.besked.set('');
    if (!formularGyldig) {
      this.besked.set('Skriv brugernavn og adgangskode.');
      return;
    }
    this.auth.login(this.brugernavn, this.password).subscribe({
      next: () => this.router.navigate(['/admin']),
      error: (fejl: HttpErrorResponse) => this.besked.set(
        fejl.status === 401 ? 'Forkert brugernavn eller adgangskode.' : 'Noget gik galt. Prøv igen.'
      )
    });
  }
}
