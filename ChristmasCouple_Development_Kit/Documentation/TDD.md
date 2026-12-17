# Technical Design Document — Unity 6

## 1. Principes

- Unity 6 LTS + URP.
- C# avec séparation des responsabilités.
- Données de contenu en ScriptableObjects.
- Input System pour clavier, manette et tactile.
- Le gameplay doit être testable en solo local avant le réseau.
- Le réseau ne doit pas être ajouté à chaque script : isoler les interfaces réseau.

## 2. Packages

Installer via Package Manager et vérifier les versions compatibles avec l'éditeur choisi :

- Input System (`com.unity.inputsystem`)
- Cinemachine (`com.unity.cinemachine`)
- Netcode for GameObjects (`com.unity.netcode.gameobjects`)
- Multiplayer Services (`com.unity.services.multiplayer`) ou les packages Unity Gaming Services correspondants à la version utilisée
- Authentication / Core selon le flux UGS retenu
- TextMeshPro
- AI Navigation si le déplacement des ennemis utilise NavMesh

Ne pas mélanger des tutoriels de versions différentes. Vérifier les notes de version et les exemples officiels correspondant aux packages installés.

## 3. Structure Unity

```text
Assets/_ChristmasCouple/
  Art/
    Characters/
    Environments/
    Materials/
    VFX/
  Audio/
    Music/
    SFX/
  Animations/
  Prefabs/
    Players/
    Enemies/
    Projectiles/
    Interactables/
    UI/
  Scenes/
    Boot.unity
    MainMenu.unity
    Lobby.unity
    ChristmasVillage.unity
  Scripts/
    Core/
    Player/
    Camera/
    Combat/
    Enemies/
    Missions/
    Multiplayer/
    Progression/
    UI/
    Audio/
    Save/
  ScriptableObjects/
    Characters/
    Enemies/
    Missions/
    Abilities/
  UI/
  Settings/
```

## 4. Scènes et flux

1. `Boot` : initialisation des services, paramètres, chargement.
2. `MainMenu` : menu, profil local, paramètres.
3. `Lobby` : créer/rejoindre session, code, état prêt.
4. `ChristmasVillage` : niveau coopératif.
5. `Results` peut être une scène ou un écran UI superposé.

Flux : Boot → MainMenu → Lobby → ChristmasVillage → Results → Village/HUB.

## 5. Modules et responsabilités

### Core
- `GameBootstrap` : paramètres globaux.
- `SceneLoader` : chargement asynchrone et transition.
- `GameStateMachine` : états Menu, Lobby, Playing, Paused, Results.

### Player
- `PlayerMotor` : mouvement.
- `PlayerCombat` : attaque.
- `PlayerHealth` : santé.
- `PlayerAbilityController` : compétence.
- `PlayerAnimationController` : paramètres Animator.
- `PlayerInputRouter` : abstraction entre Input System et gameplay.

### Combat
- `Projectile` : trajectoire/collision.
- `Damageable` : contrat de dégâts.
- `CombatResolver` : validation des impacts.
- `CooldownController` : recharge des capacités.

### Enemies
- `EnemyBrain` : états AI.
- `EnemyHealth` : santé.
- `WaveDirector` : vagues.
- `BossController` : phases de boss.

### Missions / Progression
- `MissionDefinition` ScriptableObject.
- `MissionDirector` : objectifs.
- `RewardService` : calcul des récompenses.
- `VillageDecorationService` : déblocage des éléments.

### Multiplayer
- `SessionService` : créer/rejoindre/quitter session.
- `NetworkPlayer` : identité et état réseau.
- `NetworkCombatAuthority` : validation serveur/hôte.
- `ConnectionRecovery` : reconnexion et retour au lobby.

### Save
- `PlayerProfile` : profil et préférences.
- `ProgressionData` : progression.
- `SaveRepository` : stockage local puis cloud.

## 6. Multijoueur recommandé

Pour un jeu à deux :
- Unity Authentication pour identifier les joueurs si nécessaire.
- Multiplayer Services Sessions pour la création/recherche de sessions.
- Relay pour connecter les joueurs sans exposer l'adresse IP de l'hôte.
- Netcode for GameObjects pour synchroniser les objets réseau.

Démarrer avec un hôte joueur pour le prototype. L'hôte est autoritaire sur les ennemis, les dégâts, les objectifs et les récompenses. Les clients envoient des intentions de commande, pas des résultats de dégâts arbitraires.

Pour une version commerciale plus robuste, évaluer un serveur dédié ou une autorité backend pour les données sensibles, selon le budget et le niveau de protection anti-triche requis.

### Objets réseau
- PlayerNetworkObject
- EnemyNetworkObject
- ProjectileNetworkObject (ou événements d'impact si le projectile est purement visuel)
- MissionStateNetworkObject
- InteractableNetworkObject

### Données à synchroniser
- Position/rotation des joueurs (avec interpolation).
- Santé et états de combat.
- État des ennemis.
- Objectifs et vagues.
- Récompenses validées par l'hôte.
- Événements de mission.

Éviter de synchroniser chaque particule, son ou élément cosmétique.

## 7. Données ScriptableObjects

Créer des définitions pour :
- CharacterDefinition : identifiant, prefab, vitesse, santé, icône.
- EnemyDefinition : prefab, santé, vitesse, dégâts, récompense.
- AbilityDefinition : cooldown, coût, portée, effet.
- MissionDefinition : scène, objectifs, vagues, récompenses.

Les ScriptableObjects décrivent le contenu; l'état runtime (santé courante, cooldown restant, progression) reste dans des composants ou objets de session.

## 8. Performance mobile

- Cible initiale : 60 FPS sur appareils milieu/haut de gamme; proposer un mode 30 FPS.
- URP : désactiver les effets coûteux non nécessaires.
- Limiter les lumières temps réel et ombres dynamiques.
- Utiliser LOD, occlusion culling et GPU instancing lorsque pertinent.
- Pooling pour projectiles, ennemis et effets.
- Textures compressées selon les appareils.
- Limiter transparences et overdraw des particules.
- Mesurer sur appareils physiques avec Unity Profiler et Android Profiler.
- Prévoir qualité Low/Medium/High.

## 9. Paramètres Android

- Build Profiles → Android.
- Architecture : ARM64.
- Scripting Backend : IL2CPP pour release.
- Orientation : Landscape.
- Définir un package ID permanent, ex. `com.studio.christmascouple`.
- Utiliser les versions SDK/NDK/OpenJDK recommandées par Unity installé.
- Vérifier le Target API requis par Google Play au moment de la publication.
- Générer APK pour tests internes et AAB pour Google Play.

## 10. Tests d'intégration réseau

- Deux téléphones sur réseaux différents.
- Latence simulée et perte de paquets.
- Hôte qui quitte.
- Client qui quitte/revient.
- Invitation expirée.
- Deux joueurs qui activent le même objet.
- Validation des dégâts et récompenses côté autorité.
- Reprise de session et cohérence de progression.

## 11. Risques techniques

| Risque | Réduction |
|---|---|
| Versions UGS incompatibles | Verrouiller les versions de packages |
| Déconnexion mobile | Timeout, reprise, état de session |
| Hôte quitte | Fin contrôlée ou migration non promise au MVP |
| Triche client | Autorité hôte/backend sur résultats |
| Baisse FPS | Profilage sur appareils réels |
| Mauvaise ergonomie | Tests tactiles précoces |
| Sauvegarde corrompue | Versionner les données et valider les sauvegardes |
