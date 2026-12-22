# Changelog

Toutes les modifications notables du dépôt `GSEVS-GalacticShrine-Identifiant` doivent être documentées dans ce fichier.

Format inspiré de [Keep a Changelog](https://keepachangelog.com/fr/1.1.0/).
Ce projet utilise une logique de versionnement alignée sur les versions d'assembly du projet `.csproj`.

---

## [1.0.0.5] - 2026-07-12

### Modifié

- Simplification et normalisation des clés de traduction selon une convention courte et explicite en `PascalCase`.
- Suppression des préfixes et formulations redondants tels que `MessageException`, les articles grammaticaux et le suffixe `AvecVars`.
- Mise à jour des ressources de toutes les cultures, des classes `Resources.Designer.cs` et de toutes les références C#.


## [1.0.0.4] - 2026-07-12

### Corrigé

- Révision des traductions de toutes les cultures prises en charge.
- Normalisation de la ponctuation et conservation des paramètres de format.
- Correction des contresens, artefacts de traduction et termes techniques protégés.
- Déclaration explicite du français comme langue neutre de l’assembly.

## [1.0.0.2] - 2026-07-04

### Résumé

Cette version extrait le système `GsId` dans une DLL dédiée. Elle contient la structure d’identifiant, les options, la génération, la validation, l’analyse et la sérialisation JSON.

### Dépôt

- Projet `GalacticShrine.Identifiant` : dépôt `GSEVS-GalacticShrine-Identifiant`.
- Modèle cible : une DLL = un dépôt GitHub dédié.

### Dépendances projet

- `GalacticShrine`

### Ajouté

- Ajout de la structure `GSID`.
- Ajout des constantes, options, générateur, parseur et validateur `GsId`.
- Ajout du convertisseur JSON pour `GsId`.
- Ajout des énumérations de casse et de format d’identifiant.
- Ajout des exceptions propres au format `GsId`.

### Notes

- Première entrée de changelog créée à partir de l’état réel de l’archive récente.
- Les changements antérieurs éventuels ne sont pas détaillés dans ce dépôt.
