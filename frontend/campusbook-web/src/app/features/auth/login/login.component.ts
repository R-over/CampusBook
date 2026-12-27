import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {

  private auth = inject(AuthService);
  private router = inject(Router);

  email = '';
  motDePasse = '';
  loading = false;
  showPassword = false;
  error = '';

  login(): void {

    if (this.loading) return;

    if (!this.email.trim() || !this.motDePasse) {
      this.error = 'Veuillez remplir tous les champs.';
      return;
    }

    this.loading = true;
    this.error = '';

    this.auth.login({
      email: this.email.trim(),
      motDePasse: this.motDePasse
    }).subscribe({
      next: () => {
        this.loading = false;
        this.router.navigate(['/ressources']);
      },
      error: err => {
        this.loading = false;

        this.error = err.status === 401
          ? 'Email ou mot de passe incorrect.'
          : 'Connexion impossible. Veuillez reessayer.';
      }
    });
  }
}
