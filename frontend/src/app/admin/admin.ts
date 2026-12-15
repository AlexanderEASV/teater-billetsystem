import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { TeaterService } from '../teater.service';
import { AuthService } from '../auth.service';
import { AdminForestilling } from '../modeller';

@Component({
  imports: [DatePipe, FormsModule],
  selector: 'app-admin',
  styleUrl: './admin.css',
  templateUrl: './admin.html',
})
export class Admin implements OnInit {
  private service = inject(TeaterService);
  private auth = inject(AuthService);
  private router = inject(Router);

  forestillinger = signal<AdminForestilling[]>([]);
  besked = signal('');

  titel = '';
  beskrivelse = '';
  salId = 1;
  prisA = 320;
  prisB = 240;
  prisC = 150;
  nyDato = '';
  datoer: string[] = [];

  ngOnInit() {
    this.hent();
  }

  hent() {
    this.service.hentAlleTilAdmin().subscribe({
      next: data => this.forestillinger.set(data),
      error: (fejl: HttpErrorResponse) => this.haandterFejl(fejl)
    });
  }

  skiftSalg(forestilling: AdminForestilling) {
    this.service.saetSalg(forestilling.id, !forestilling.salgAabent).subscribe({
      next: () => this.hent(),
      error: (fejl: HttpErrorResponse) => this.haandterFejl(fejl)
    });
  }

  tilfoejDato() {
    if (this.nyDato !== '' && !this.datoer.includes(this.nyDato)) {
      this.datoer.push(this.nyDato);
      this.nyDato = '';
    }
  }

  fjernDato(dato: string) {
    this.datoer = this.datoer.filter(d => d !== dato);
  }

  opret(formularGyldig: boolean) {
    this.besked.set('');
    if (!formularGyldig || this.datoer.length === 0) {
      this.besked.set('Udfyld titel, priser mellem 1 og 10.000 kr. og tilføj mindst én dato.');
      return;
    }
    this.service.opretForestilling({
      titel: this.titel,
      beskrivelse: this.beskrivelse,
      salId: Number(this.salId),
      prisA: this.prisA,
      prisB: this.prisB,
      prisC: this.prisC,
      tidspunkter: this.datoer
    }).subscribe({
      next: () => {
        this.besked.set('Forestillingen er oprettet med lukket salg. Klik "Åbn salg", når den er klar.');
        this.titel = '';
        this.beskrivelse = '';
        this.datoer = [];
        this.hent();
      },
      error: (fejl: HttpErrorResponse) => this.haandterFejl(fejl)
    });
  }

  haandterFejl(fejl: HttpErrorResponse) {
    if (fejl.status === 401 || fejl.status === 403) {
      this.auth.logUd();
      this.router.navigate(['/login']);
    } else if (fejl.status === 400) {
      this.besked.set('Tjek felterne: titel skal udfyldes, priser skal være mellem 1 og 10.000 kr., og der skal være mindst én dato.');
    } else {
      this.besked.set('Noget gik galt. Prøv igen.');
    }
  }

  logUd() {
    this.auth.logUd();
    this.router.navigate(['/']);
  }
}
