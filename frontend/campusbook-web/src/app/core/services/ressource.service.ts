import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Ressource, Categorie, Disponibilite } from '../models/ressource.model';

@Injectable({ providedIn: 'root' })
export class RessourceService {
  private http = inject(HttpClient);

  getRessources(
    recherche = '',
    categorieId: number | null = null,
    capaciteMin: number | null = null
  ) {
    let params = new HttpParams();

    if (recherche.trim())
      params = params.set('recherche', recherche.trim());

    if (categorieId !== null)
      params = params.set('categorieId', categorieId);

    if (capaciteMin !== null)
      params = params.set('capaciteMin', capaciteMin);

    return this.http.get<Ressource[]>('/api/ressources', { params });
  }

  getCategories() {
    return this.http.get<Categorie[]>('/api/categories');
  }

  verifierDisponibilite(id: number, debut: string, fin: string) {
    const params = new HttpParams()
      .set('dateDebut', debut)
      .set('dateFin', fin);

    return this.http.get<Disponibilite>(
      `/api/ressources/${id}/disponibilite`,
      { params }
    );
  }
}
