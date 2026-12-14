export interface Forestilling {
  id: number;
  titel: string;
  beskrivelse: string;
  salNavn: string;
  datoer: string[];
  harLedigeBilletter: boolean;
}

export interface Opforelse {
  id: number;
  tidspunkt: string;
}

export interface Plads {
  id: number;
  omraade: string;
  raekke: number;
  nummer: number;
  kategori: string;
  pris: number;
  optaget: boolean;
}

export interface ReservationSvar {
  status: string;
  bestillingId: number;
  udloeberKl: string;
}

export interface Bestilling {
  bestillingId: number;
  bestillingsnummer: string;
  status: string;
  forestillingTitel: string;
  tidspunkt: string;
  udloeberKl: string;
  pladser: Plads[];
  totalPris: number;
}

export interface GodkendData {
  navn: string;
  telefon: string;
  boernePladsIder: number[];
}
