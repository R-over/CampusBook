export type Role =
  | 'ETUDIANT'
  | 'ENSEIGNANT'
  | 'ADMINISTRATEUR';

export interface LoginRequest {
  email: string;
  motDePasse: string;
}

export interface Utilisateur {
  id: number;
  nom: string;
  prenom: string;
  email: string;
  role: Role;
}

export interface LoginResponse extends Utilisateur {
  token: string;
  expiration: string;
}
