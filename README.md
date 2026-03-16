# NurseQ - Gestion de File d'Attente pour Service d'Infirmerie

Application web de gestion de file d'attente pour le service d'infirmerie.

## Stack technique

- **Backend** : C# ASP.NET 8 Web API
- **Frontend** : Blazor Server (Interactive SSR)
- **Base de donnees** : PostgreSQL
- **Temps reel** : SignalR

## Architecture

```
NurseQ.sln
├── src/NurseQ.Domain/          # Entites, Enums, Interfaces
├── src/NurseQ.Infrastructure/  # DbContext, Repositories, SignalR Hub
├── src/NurseQ.API/             # Web API Controllers
└── src/NurseQ.Web/             # Blazor Web Frontend
```

## Demarrage rapide

### 1. Base de donnees PostgreSQL

```bash
docker-compose up -d
```

### 2. Lancer l'API

```bash
cd src/NurseQ.API
dotnet run
```

L'API demarre sur `http://localhost:5001` (Swagger : `http://localhost:5001/swagger`)

### 3. Lancer le frontend Blazor

```bash
cd src/NurseQ.Web
dotnet run
```

L'application web demarre sur `http://localhost:5002`

## Compte par defaut

- **Utilisateur** : `admin`
- **Mot de passe** : `admin123`

## Pages

| Page | URL | Description |
|------|-----|-------------|
| Accueil | `/` | Dashboard avec statistiques |
| Prendre un ticket | `/prendre-ticket` | Formulaire de prise de ticket |
| Salle d'attente | `/salle-attente` | Ecran d'affichage temps reel |
| Connexion | `/login` | Connexion personnel infirmier |
| Espace prive | `/espace-prive` | Tableau de bord infirmier |

## API Endpoints

- `POST /api/tickets` - Creer un ticket
- `GET /api/tickets/waiting` - Tickets en attente
- `GET /api/tickets/today` - Tickets du jour
- `GET /api/tickets/stats` - Statistiques
- `POST /api/tickets/{id}/call` - Appeler un patient
- `POST /api/tickets/{id}/complete` - Terminer une consultation
- `POST /api/tickets/{id}/cancel` - Annuler un ticket
- `POST /api/tickets/{id}/noshow` - Marquer absent
- `POST /api/auth/login` - Connexion
