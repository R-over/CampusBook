import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RessourceService } from '../../core/services/ressource.service';
import { Ressource, Categorie, Disponibilite } from '../../core/models/ressource.model';

@Component({
  selector: 'app-ressources',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './ressources.component.html',
  styleUrl: './ressources.component.css'
})
export class RessourcesComponent implements OnInit {

  private service = inject(RessourceService);

  ressources: Ressource[] = [];
  categories: Categorie[] = [];

  recherche = '';
  categorieId: number | null = null;
  capaciteMin: number | null = null;

  selected: Ressource | null = null;
  dateDebut = '';
  dateFin = '';

  loading = false;
  checking = false;
  error = '';
  availabilityError = '';
  resultat: Disponibilite | null = null;

  private requestId = 0;

  ngOnInit(): void {
    this.service.getCategories().subscribe({
      next: data => this.categories = data,
      error: () => this.error = 'Impossible de charger les categories.'
    });

    this.charger();
  }

  charger(): void {
    if (this.loading) return;

    this.loading = true;
    this.error = '';

    this.service.getRessources(
      this.recherche,
      this.categorieId,
      this.capaciteMin
    ).subscribe({
      next: data => {
        this.ressources = data;
        this.loading = false;
      },
      error: () => {
        this.error = 'Impossible de charger les ressources.';
        this.loading = false;
      }
    });
  }

  reset(): void {
    this.recherche = '';
    this.categorieId = null;
    this.capaciteMin = null;
    this.charger();
  }

  selectionner(r: Ressource): void {
    this.selected = r;
    this.dateDebut = '';
    this.dateFin = '';
    this.invalider();
  }

  invalider(): void {
    this.requestId++;
    this.resultat = null;
    this.availabilityError = '';
    this.checking = false;
  }

  fermer(): void {
    this.selected = null;
    this.invalider();
  }

  verifier(): void {
    if (!this.selected) return;

    this.invalider();

    const debut = new Date(this.dateDebut);
    const fin = new Date(this.dateFin);

    if (
      !Number.isFinite(debut.getTime()) ||
      !Number.isFinite(fin.getTime()) ||
      fin <= debut ||
      debut.getTime() < Date.now()
    ) {
      this.availabilityError = 'Veuillez choisir un creneau futur valide.';
      return;
    }

    const id = ++this.requestId;
    this.checking = true;

    this.service.verifierDisponibilite(
      this.selected.id,
      debut.toISOString(),
      fin.toISOString()
    ).subscribe({
      next: data => {
        if (id !== this.requestId) return;
        this.resultat = data;
        this.checking = false;
      },
      error: err => {
        if (id !== this.requestId) return;
        this.availabilityError =
          err.error?.message || 'Verification impossible.';
        this.checking = false;
      }
    });
  }
}
