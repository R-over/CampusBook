export interface Ressource {
  id: number;
  codeUnique: string;
  nom: string;
  description: string;
  categorieId: number;
  categorie: string;
  capacite: number | null;
  localisation: string;
  estActive: boolean;
}

export interface Categorie {
  id: number;
  nom: string;
  description: string;
}

export interface Disponibilite {
  ressourceId: number;
  nomRessource: string;
  dateDebut: string;
  dateFin: string;
  disponible: boolean;
  message: string;
}
