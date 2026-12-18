# Mountain Racing

Jeu de course automobile 3D développé avec **Unity** et **C#**. Deux voitures s'affrontent sur un circuit de montagne enneigé, soit à deux joueurs sur le même ordinateur, soit un joueur contre une voiture pilotée par l'ordinateur. Des boîtes placées sur la route donnent des effets qui bousculent la course, et les meilleurs temps sont conservés dans un tableau d'honneur.

Projet de session du cours **INF 1011 – Génie logiciel** (Université du Québec à Trois-Rivières, session Automne 2026), réalisé en équipe de deux.

## Fonctionnalités

- **Deux modes de jeu** : deux joueurs au clavier, ou un joueur contre l'ordinateur.
- **Conduite automatique** : l'adversaire suit une série de repères placés sur le circuit et décide d'avancer, de tourner ou de freiner selon l'angle avec le prochain repère.
- **Boîtes et effets** : en entrant dans une boîte, la voiture obtient un effet aléatoire, appliqué tout de suite ou gardé en réserve. La boîte réapparaît après un délai.
- **Points de contrôle** : ils doivent être franchis dans l'ordre avant que l'arrivée soit acceptée (course d'un seul tour).
- **Chronomètre et écran de fin** : affichage du gagnant et de son temps, avec un bouton pour rejouer.
- **Tableau d'honneur** : les dix meilleurs temps, sauvegardés entre les parties.
- **Remise sur la route** : une voiture qui sort de la piste est replacée sur la route (les bordures ont été retirées volontairement).

### Les effets

| Effet | Description |
|---|---|
| Boost | Augmente la vitesse maximale. |
| Ralentisseur | Réduit la vitesse maximale. |
| Bombe | Projectile qui suit l'adversaire et l'immobilise temporairement. |
| Pénalité | Immobilise temporairement la voiture concernée. |

## Captures d'écran

| Menu principal | Course à deux joueurs |
|---|---|
| ![Menu principal](docs/menu.png) | ![Deux joueurs](docs/deux-joueurs.png) |

| Boîtes sur la route | Projectile de bombe |
|---|---|
| ![Boîtes](docs/boites.png) | ![Projectile](docs/projectile.png) |

| Fin de course | Tableau d'honneur |
|---|---|
| ![Fin de course](docs/fin-course.png) | ![Tableau d'honneur](docs/tableau-honneur.png) |

## Commandes

Touches par défaut (modifiables dans l'Inspector d'Unity, dans `EntreeClavier`) :

| Action | Touche |
|---|---|
| Avancer / reculer / tourner | `W` `A` `S` `D` |
| Freiner | `C` |
| Utiliser l'objet en réserve | `Espace` |

## Installation et lancement

1. Installer **Unity Hub** et la version d'Unity indiquée dans `ProjectSettings/ProjectVersion.txt`.
2. Cloner le dépôt, puis l'ajouter dans Unity Hub (**Add project from disk**).
3. Ouvrir la scène principale et appuyer sur **Play**.

Le tableau d'honneur est enregistré dans `historique.json`, dans le dossier `Application.persistentDataPath` de Unity.

## Technologies

- Unity (MonoBehaviour, Collider, Rigidbody, coroutines, Input System, TextMeshPro)
- C# (événements, interfaces)
- Sérialisation JSON avec `JsonUtility`
- NUnit (Unity Test Framework) pour les tests unitaires

## Architecture

Les scripts sont regroupés par domaine : `Boite`, `Core`, `Course`, `Effets`, `Interface`, `Projectile`, `Sauvegarde`, `Tests` et `Voiture`. Le code sépare la **logique métier** (classes C# pures, faciles à tester) des **composants Unity** (scène, physique, affichage).

![Modèle de la voiture, des commandes et des effets](docs/diagramme-voiture.png)

| Partie | Classes principales |
|---|---|
| Voiture | `Voiture` (modèle métier, indépendant de Unity), `ControleVoiture` (lien avec Transform, Rigidbody et audio) |
| Commandes | `IEntreeVoiture`, `EntreeClavier`, `EntreeOrdinateur`, `PiloteOrdinateur`, `ModeAdversaire` |
| Effets | `IEffet`, `EffetBoost`, `EffetRalentisseur`, `EffetBombe`, `EffetPenalite`, `FabriqueEffets`, `Boite`, `Projectile` |
| Course | `GestionnaireCourse`, `ProgressionCourse`, `PointDeControle`, `Chronometre` |
| Sauvegarde | `EnregistreurParties`, `HistoriqueParties`, `GestionnaireSauvegarde`, `EcranHonneur` |
| Interface | `EcranDebut`, `EcranFinCourse`, `AffichageVitesse`, `AffichageEffets` |

## Principes SOLID

Ces principes sont appliqués à des degrés différents selon les classes.

| Principe | Exemple dans le projet |
|---|---|
| **S** – Responsabilité unique | `Chronometre` gère le temps, `ProgressionCourse` valide l'ordre des points de contrôle, `GestionnaireSauvegarde` lit et écrit le JSON, `HistoriqueParties` classe les résultats. |
| **O** – Ouvert / fermé | `Voiture` manipule les effets via `IEffet` : on peut ajouter un effet sans modifier `Voiture`. *Limite : `FabriqueEffets` utilise un `switch`, donc un nouvel effet demande aussi de la modifier.* |
| **L** – Substitution de Liskov | Tous les effets sont interchangeables partout où un `IEffet` est attendu, ce que vérifient les tests. |
| **I** – Ségrégation des interfaces | Des interfaces ciblées : `IDeplacable`, `IEntreeVoiture` (une seule méthode `Lire`) et `IEffet`. |
| **D** – Inversion des dépendances | `ControleVoiture` dépend de `IEntreeVoiture` (clavier ou ordinateur) et `Voiture` dépend de `IEffet`, pas des classes concrètes. |

## Patrons de conception (GoF)

| Patron | Où | Rôle |
|---|---|---|
| **Singleton** | `GestionnaireJeu` | Point d'accès unique à l'état du jeu et au mode choisi (`GestionnaireJeu.Instance`), conservé entre les scènes. |
| **Observer** | Événements C# : `PointDeControle.Franchi`, `GestionnaireCourse.CourseTerminee` | `GestionnaireCourse` ne connaît ni `EcranFinCourse` ni `EnregistreurParties` : on peut ajouter un abonné sans le modifier. |
| **Strategy** | `IEntreeVoiture` avec `EntreeClavier` et `EntreeOrdinateur` | La source de commandes d'une voiture se change sans toucher à sa logique de déplacement. |

| Singleton | Observer (classes) |
|---|---|
| ![Singleton](docs/diagramme-singleton.png) | ![Observer](docs/diagramme-observer.png) |

| Observer (séquence) | Strategy |
|---|---|
| ![Observer séquence](docs/sequence-observer.png) | ![Strategy](docs/diagramme-strategy.png) |

## Tests unitaires

40 tests NUnit en mode EditMode, sur les classes métier qui se vérifient sans lancer la scène Unity.

| Classe de test | Tests | Éléments vérifiés |
|---|---|---|
| `CourseTests` | 8 | Chronomètre et progression aux points de contrôle |
| `EffetsTests` | 9 | Boost, ralentisseur, bombe, durée, réserve et fabrique |
| `PiloteOrdinateurTests` | 6 | Décisions de conduite selon l'angle et la vitesse |
| `TableauHonneurTests` | 6 | Historique, tri, limite et sauvegarde JSON |
| `VoitureTests` | 11 | Vitesse, accélération, freinage, rotation et déplacement |

Pour les lancer : **Window → General → Test Runner → EditMode → Run All**.

## Ce que j'ai appris

- **Séparer la logique métier du moteur de jeu** : avec `Voiture` écrite en C# pur, hors de Unity, les règles de déplacement et d'effets se testent facilement en EditMode.
- **Programmer avec des interfaces** : `IEntreeVoiture` et `IEffet` rendent clavier et ordinateur, ou boost et bombe, interchangeables sans toucher au reste du code.
- **Les événements découplent les classes** : l'Observer m'a permis d'ajouter l'écran de fin et la sauvegarde sans modifier `GestionnaireCourse`.
- **Appliquer les principes avec nuance** : SOLID est un repère, pas une règle absolue. Le `switch` de `FabriqueEffets` en est un exemple, et le Singleton demande de bien contrôler son cycle de vie.
- **Tester pour avancer en confiance** : 40 tests unitaires m'ont servi de filet de sécurité à chaque refactorisation.
- **Travailler en équipe sur un projet Unity** : se répartir le développement, les tests et la relecture, et versionner avec Git.

## Pistes d'amélioration

- Ajouter de nouveaux circuits et de nouveaux effets.
- Rendre la création des effets plus extensible (remplacer le `switch` de `FabriqueEffets`).
- Ajouter des tests sur les interactions entre composants Unity.

## Équipe

- **Ayanleh** : développement et intégration des scripts C# (conduite, course, effets, interactions Unity).
- **Saré** : recherche, préparation et vérification des tests, relecture du code.
- Travail commun : conception, essais du jeu, interface et validation générale.

## Crédits

- Voiture : [Simple Retro Car](https://assetstore.unity.com/packages/3d/vehicles/simple-retro-car-291522) (Unity Asset Store)
- Circuit : [Mountain race tracks](https://assetstore.unity.com/packages/3d/environments/landscapes/mountain-race-tracks-110408) (Unity Asset Store)
- Sons de moteur : [Pixabay](https://pixabay.com/sound-effects/search/car%20engine/)
