# 🏁 Mountain Racing

Jeu de course automobile 3D développé avec **Unity** et **C#** : circuit de montagne enneigé, mode deux joueurs en écran partagé, mode solo contre l'ordinateur, boîtes à effets (boost, ralentisseur, bombe) et tableau d'honneur persistant.

Projet de session du cours **INF1011 – Génie logiciel** (UQTR, automne 2026), réalisé en équipe de deux.

![Menu principal](docs/01-menu.png)

## Fonctionnalités

- **Deux modes de jeu** : 2 joueurs sur le même clavier (écran partagé) ou 1 joueur contre l'ordinateur.
- **Pilote automatique** : l'adversaire suit des repères placés sur le circuit, calcule l'angle vers le prochain repère puis décide d'avancer, tourner ou freiner.
- **Boîtes à effets** : une boîte donne un effet aléatoire, puis réapparaît après un délai.
  - **Boost** : augmente la vitesse maximale.
  - **Ralentisseur** : réduit la vitesse maximale.
  - **Bombe** : projectile qui suit l'adversaire et l'immobilise (saut, puis remise sur la route en clignotant).
  - **Pénalité** : immobilise temporairement la voiture concernée.
- **Course sur un tour** avec points de contrôle à franchir dans l'ordre, chronomètre et écran de fin (gagnant, temps, bouton Rejouer).
- **Remise sur la route** automatique quand une voiture quitte la piste.
- **Tableau d'honneur** : les 10 meilleurs temps, sauvegardés en JSON.
- **HUD** : vitesse, objet en réserve, effet actif et durée restante.

| Boîtes sur la route | Effet actif dans le HUD | Bombe en route vers l'adversaire |
|---|---|---|
| ![Boîtes](docs/04-boites.png) | ![HUD effet](docs/06-hud-effet.png) | ![Projectile](docs/07-projectile.png) |

| Fin de course (écran partagé) | Tableau d'honneur |
|---|---|
| ![Fin de course](docs/08-fin-course.png) | ![Tableau d'honneur](docs/09-tableau-honneur.png) |

Circuit et repères suivis par l'ordinateur :

![Circuit](docs/03-circuit.png)

## Commandes

| Action | Joueur 1 | Joueur 2 |
|---|---|---|
| Avancer / Reculer | `W` / `S` | `↑` / `↓` |
| Gauche / Droite | `A` / `D` | `←` / `→` |
| Freiner | `C` | `N` |
| Utiliser l'objet en réserve | `Espace` | `T` |

Les touches sont configurables dans l'Inspector (composant `EntreeClavier`).

## Architecture

La logique métier (C# pur, indépendante de `MonoBehaviour`) est séparée des composants Unity :

- `Voiture` : modèle métier (vitesse, accélération, effets), testable sans scène.
- `ControleVoiture` : fait le lien entre `Voiture` et `Transform`, `Rigidbody` et `AudioSource`.

```text
Assets/Scripts/
├── Boite/        boîtes de récupération
├── Core/         GestionnaireJeu, ModeJeu, EtatJeu
├── course/       GestionnaireCourse, PointDeControle, ProgressionCourse, Chronometre
├── Effets/       IEffet, EffetBoost, EffetRalentisseur, EffetBombe, EffetPenalite, FabriqueEffets
├── Interface/    EcranDebut, EcranFinCourse, EcranHonneur, AffichageVitesse, AffichageEffets
├── Projectile/   projectile de bombe
├── Sauvegarde/   GestionnaireSauvegarde, HistoriqueParties, EnregistreurParties
├── Voiture/      Voiture, ControleVoiture, entrées clavier / ordinateur
└── Tests/        tests unitaires NUnit (Edit Mode)
```

### Patrons de conception (GoF)

| Patron | Où | Rôle |
|---|---|---|
| **Singleton** | `GestionnaireJeu` | Point d'accès unique à l'état du jeu et au mode choisi (`DontDestroyOnLoad`) |
| **Observer** | événements C# `PointDeControle.Franchi`, `GestionnaireCourse.CourseTerminee` | `EcranFinCourse` et `EnregistreurParties` réagissent à la fin de course sans que `GestionnaireCourse` les connaisse |
| **Strategy** | `IEntreeVoiture` (`EntreeClavier`, `EntreeOrdinateur`) | La source de commandes d'une voiture est interchangeable |

| Singleton | Observer | Strategy |
|---|---|---|
| ![Singleton](docs/10-singleton.png) | ![Observer](docs/11-observer.png) | ![Strategy](docs/13-strategy.png) |

Diagramme de séquence de l'Observer (du point de contrôle à la fin de course) :

![Séquence Observer](docs/12-sequence-observer.png)

Modèle de la voiture, sources de commandes et système d'effets :

![UML voiture](docs/14-uml-voiture.png)

### Principes SOLID

- **S** : une responsabilité par classe (`Chronometre`, `ProgressionCourse`, `GestionnaireSauvegarde`, `HistoriqueParties`, `AffichageEffets`).
- **O** : de nouveaux effets s'ajoutent via `IEffet` sans modifier `Voiture`. *Limite connue : `FabriqueEffets` utilise encore un `switch`.*
- **L** : toutes les implémentations de `IEffet` sont substituables dans `Voiture.RecevoirEffet`.
- **I** : interfaces ciblées (`IDeplacable`, `IEntreeVoiture`, `IEffet`).
- **D** : `ControleVoiture` dépend de `IEntreeVoiture`, et `Voiture` de `IEffet`, jamais des classes concrètes.

## Tests unitaires

**40 tests NUnit** (Unity Test Runner, Edit Mode), tous réussis :

| Classe de test | Tests | Couvre |
|---|---|---|
| `VoitureTests` | 11 | vitesse, accélération, freinage, rotation, déplacement |
| `EffetsTests` | 9 | boost, ralentisseur, bombe, durée, réserve, fabrique |
| `CourseTests` | 8 | chronomètre, ordre des points de contrôle |
| `PiloteOrdinateurTests` | 6 | décisions de conduite selon l'angle et la vitesse |
| `TableauHonneurTests` | 6 | historique, tri, limite, sauvegarde JSON |

![Test Runner](docs/21-tests.png)

Pour les lancer : **Window → General → Test Runner → EditMode → Run All**.

## Installation

1. Cloner le dépôt et l'ouvrir avec **Unity 6** (Unity Hub → *Add project from disk*).
2. Importer les assets externes listés dans la section Crédits (non inclus dans le dépôt).
3. Ouvrir la scène `SampleScene` et appuyer sur **Play**.

Les résultats des courses sont écrits dans `historique.json`, dans `Application.persistentDataPath`.

## Technologies

Unity 6 · C# · Unity Input System · TextMeshPro · NUnit · JsonUtility · Visual Studio 2022 · Git/GitHub

## Ce que j'ai appris

- Séparer la logique métier de Unity pour la rendre testable.
- Appliquer SOLID et trois patrons GoF dans un vrai projet, et reconnaître leurs limites.
- Écrire des tests unitaires sur du code de jeu.
- Concevoir une IA simple de conduite et un système de persistance JSON.
- Travailler en équipe avec Git.

## Crédits

Les assets suivants appartiennent à leurs auteurs et ne sont pas redistribués dans ce dépôt. Ils sont soumis à leurs licences respectives :

- Voiture : [Simple Retro Car](https://assetstore.unity.com/) – Unity Asset Store
- Circuit : [Mountain race tracks](https://assetstore.unity.com/) – Unity Asset Store
- Son du moteur : effet sonore gratuit – [Pixabay](https://pixabay.com/)

## Équipe

- **Ayanleh Osman Houssein** : scripts C#, conduite, course, effets, intégration Unity.
- **Saré Soumaila** : recherche, tests, relecture et vérification du code.
- Travail commun : conception, essais du jeu, interface et validation.


## Contexte académique

Cours INF 1011 – Genie logiciel, Département de mathématiques et d'informatique, UQTR. Professeur : William Flageol.
