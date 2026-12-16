import { Component, OnDestroy, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { TeaterService } from '../teater.service';
import { Bestilling } from '../modeller';

@Component({
  imports: [DatePipe, FormsModule, RouterLink],
  selector: 'app-godkend',
  styleUrl: './godkend.css',
  templateUrl: './godkend.html',
})
export class Godkend implements OnInit, OnDestroy {
  private service = inject(TeaterService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  bestillingId = 0;
  bestilling = signal<Bestilling | null>(null);
  navn = '';
  telefon = '';
  boern: number[] = [];
  besked = signal('');
  godkendt = signal(false);
  sekunder = signal(0);
  private timer?: ReturnType<typeof setInterval>;

  ngOnInit() {
    this.bestillingId = Number(this.route.snapshot.paramMap.get('id'));
    this.service.hentBestilling(this.bestillingId).subscribe({
      next: b => {
        this.bestilling.set(b);
        this.opdaterNedtaelling();
      },
      error: () => this.besked.set('Vi kunne ikke finde din bestilling. Start forfra fra forsiden.')
    });
    this.timer = setInterval(() => this.opdaterNedtaelling(), 1000);
  }

  ngOnDestroy() {
    clearInterval(this.timer);
  }

  saetBarn(pladsId: number, erBarn: boolean) {
    if (erBarn) {
      this.boern.push(pladsId);
    } else {
      this.boern = this.boern.filter(id => id !== pladsId);
    }
  }

  opdaterNedtaelling() {
    const b = this.bestilling();
    if (b === null || this.godkendt()) {
      return;
    }
    const tilbage = Math.max(0, Math.floor((new Date(b.udloeberKl).getTime() - Date.now()) / 1000));
    this.sekunder.set(tilbage);
    if (tilbage === 0) {
      this.besked.set('Tiden er gået, og dine pladser er frigivet. Start forfra fra forsiden.');
    }
  }

  nedtaelling(): string {
    const minutter = Math.floor(this.sekunder() / 60);
    const sekunder = this.sekunder() % 60;
    return `${minutter}:${sekunder.toString().padStart(2, '0')}`;
  }

  godkend(formularGyldig: boolean) {
    this.besked.set('');
    if (!formularGyldig) {
      this.besked.set('Udfyld dit navn og et telefonnummer på 8 cifre.');
      return;
    }
    this.service.godkend(this.bestillingId, {
      navn: this.navn,
      telefon: this.telefon,
      boernePladsIder: this.boern
    }).subscribe({
      next: b => {
        this.bestilling.set(b);
        this.godkendt.set(true);
      },
      error: (fejl: HttpErrorResponse) => {
        if (fejl.status === 410) {
          this.besked.set('Tiden er gået, og dine pladser er frigivet. Start forfra fra forsiden.');
        } else if (fejl.status === 400) {
          this.besked.set('Tjek dit navn og telefonnummer (8 cifre).');
        } else {
          this.besked.set('Noget gik galt. Prøv igen.');
        }
      }
    });
  }

  annuller() {
    this.service.annuller(this.bestillingId).subscribe(() => this.router.navigate(['/']));
  }

  udskriv() {
    window.print();
  }
}
