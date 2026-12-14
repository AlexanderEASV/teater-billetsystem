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
