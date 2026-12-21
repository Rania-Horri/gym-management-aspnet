# Gestion de salle de sport – Abonnements et planification des cours

Application web client-serveur développée en **ASP.NET Web Forms (C#)** avec une base de données **MS Access** (accès via **OleDb**).
Les membres s'inscrivent, consultent les cours et réservent des séances ; les administrateurs gèrent le planning.

Projet réalisé dans le cadre du cours **Architecture Client-Serveur** – Université Libanaise, Faculté de Technologie (2026).

## Fonctionnalités

- **Authentification par rôles** (membre / admin) avec **sessions** et cookie « Se souvenir de moi »
- **Inscription** avec validation des formulaires (`RequiredFieldValidator`, `RegularExpressionValidator`, `CompareValidator`)
- **Consultation des cours** (GridView) et **réservation** avec :
  - vérification des doublons (un membre ne réserve pas deux fois le même cours)
  - **contrôle de la capacité** maximale de chaque cours
- **Mes réservations** : liste des réservations et annulation
- **Espace admin** : ajout, modification et suppression de cours
- Requêtes SQL **paramétrées** (`OleDbCommand`, `OleDbDataReader`, `OleDbDataAdapter`)

## Base de données

Base relationnelle MS Access avec les tables `Users`, `Trainers`, `Classes`, `Enrollments`…
(clés primaires/étrangères et intégrité référentielle).

Le fichier de base de données n'est pas inclus dans le dépôt : placer `GymDB.accdb` dans `gym/App_Data/`.

## Lancer le projet

1. Ouvrir `gym.sln` avec **Visual Studio**.
2. Restaurer les paquets NuGet (clic droit sur la solution → *Restaurer les packages NuGet*).
3. Installer le pilote **Microsoft Access Database Engine** (ACE OLEDB 12.0) si nécessaire.
4. Placer `GymDB.accdb` dans `gym/App_Data/`, puis lancer avec IIS Express (F5).

## Pistes d'amélioration

- Stocker les mots de passe sous forme hachée (ex. bcrypt / PBKDF2)
- Remplacer MS Access par SQL Server pour un usage multi-utilisateur

## Auteures

- Rania Horri
- Maryam Damaj
- Aya Fakhreddine
