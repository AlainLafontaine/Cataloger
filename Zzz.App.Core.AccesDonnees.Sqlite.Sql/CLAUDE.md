# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Rôle du projet

`Zzz.App.Core.AccesDonnees.Sqlite.Sql` est la couche d'infrastructure SQLite générique du framework maison. Il fournit les classes de base pour la connexion, les transactions, la construction de requêtes SQL, et les repositories SQLite. Il est indépendant du domaine IMA.

Cible : `net8.0`, x64.

## Classes principales

| Classe | Rôle |
|---|---|
| `ConnexionSqlite` | Connexion `Microsoft.Data.Sqlite`, gère ouverture, transactions, rôles |
| `SqliteSqlTransaction` | Wrapper `ITransaction` autour de `SqliteTransaction` |
| `RepositorySqLiteBase` | Base abstraite de tout Repository SQLite |
| `RepositorySqLiteCRUDBase` | Ajoute les opérations Créer/Modifier/Supprimer |
| `RepositorySqLiteLectureSeuleBase` | Repository sans écriture |
| `SqliteSqlBuilder` | Construction dynamique des requêtes SQL pour SQLite |
| `SqliteSqlProvider` | Fournit les requêtes SQL (lecture depuis ressources ou génération) |
| `SqliteDbObjectProvider` | Fournit les métadonnées sur les objets BD |
| `ConfigurationServicesProvider` | Enregistre les services de ce module dans le DI |

## Connexion et transaction

`ConnexionSqlite` hérite de `ConnexionBase` du package `Zzz.App.Core.AccesDonnees.Sql`. La méthode `BeginTransaction()` retourne un `SqliteSqlTransaction`. La méthode `OnOpen()` est le point d'extension pour activer les rôles après l'ouverture.

**Important** : `AppConnexion` dans `Ima.AccesDonnees.Sqlite` hérite de `ConnexionSqlite` et est l'instance concrète utilisée dans l'application IMA.

## Enregistrement DI

`ConfigurationServicesProvider` est invoqué dans `Startup.cs` :
```csharp
services.AddWithConfigurationServicesProvider(
    new Zzz.App.Core.AccesDonnees.Sqlite.Sql.ConfigurationServicesProvider()
);
```

## Dépendances

- `Microsoft.Data.Sqlite` v9.0.9 — driver SQLite pour .NET
- `Zzz.App.Core.AccesDonnees.Sql` v8.0.1.8 — contrats abstraits AccèsDonnées SQL du framework maison
