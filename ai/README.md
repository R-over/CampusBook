# CampusBook - Module IA

Assistant conversationnel basé sur Streamlit et LangChain. Le modèle Qwen3 est exécuté localement avec Ollama. Les données métier sont accessibles via les API ASP.NET Core de CampusBook, sans accès direct à la base MySQL.

## Prérequis

- Python 3.11 ou supérieur
- Ollama
- Backend CampusBook en cours d'exécution (profil HTTP)

## Installation (PowerShell)

Depuis la racine du dépôt :

```powershell
cd ai
python -m venv .venv
.venv\Scripts\Activate.ps1
python -m pip install -r requirements.txt
Copy-Item .env.example .env
ollama pull qwen3:8b
```

Adapter les variables dans `.env` si le backend ou Ollama utilise une autre adresse. Ne pas versionner le fichier `.env`.

## Tests

Depuis le dossier `ai` :

```powershell
python -m unittest discover -s tests -v
```

## Client API

Le module `src/api_client.py` gère la connexion à CampusBook, les appels au catalogue, la vérification des disponibilités et les erreurs HTTP. Le JWT est conservé uniquement dans l'instance du client, qui doit rester propre à chaque utilisateur.

Le client ne crée pas de réservations tant que cette API n'est pas disponible côté backend. Pour vérifier un créneau, transmettre des dates avec un fuseau horaire.

L'agent LangChain et l'interface Streamlit seront ajoutés ensuite.
