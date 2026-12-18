# État du développement — Christmas Couple

Mis à jour après la session de développement « lancement » (jalon **M0 + M1** de la ROADMAP).

## ✅ Ce qui est implémenté (code prêt à copier dans Unity)

### Core
- `GameBootstrap` : point d'entrée — **construit tout le niveau prototype au runtime** (aucune scène sérialisée nécessaire).
- `GameManager` : machine à états Menu / Playing / Paused / Results, vies, étoiles, pause (timeScale).
- `PrototypeSceneBuilder` : village placeholder procédural (sol neigeux, sapin magique éclairé, 3 maisons aux fenêtres chaudes, lampadaires, bornes de niveau).
- `MaterialFactory` / `MeshFactory` : matériaux URP (palette du ART_AUDIO_GUIDE) et maillages procéduraux (cônes, pyramides).
- `ObjectPool` : pooling générique (préchauffé pour les projectiles).

### Joueur
- `PlayerInputRouter` : clavier **WASD/ZQSD**, souris (clic = attaque, clic droit = caméra), **tactile** (joystick virtuel + 4 boutons).
- `PlayerMotor` : déplacement relatif caméra + gravité + téléportation contrôlée.
- `PlayerCombat` : lancer de boules de neige, **tir chargé** (maintien), visée douce vers l'ennemi le plus proche.
- `PlayerHealth` : barre de vie, dégâts uniquement ennemis (pas de friendly fire), réapparition avec vies limitées.
- `PlayerAbilityController` : compétence « **Nova de givre** » (dégâts de zone + ralentissement).

### Combat
- `IDamageable` / `DamageInfo` / `Faction` : contrat de dégâts du TDD.
- `Projectile` : boule de neige poolée, détection d'impact, validation de faction.
- `CooldownController` : recharges.

### Ennemis
- `EnemyBrain` + `EnemyFactory` : IA (poursuite / attaque / mort) et 4 types :
  - **Flocon farceur** (rapide, fragile) — GDD §6
  - **Garde-glaçon** (lent, tank)
  - **Lutin givré** (attaques à distance, maintient ses distances)
  - **Garde-givre** (boss : attaque de zone **télégraphiée** par un anneau rouge + couronne dorée)
- `EnemyHealth` : registre statique, chute d'échelle à la mort.
- `WaveDirector` : vagues avec groupes d'ennemis, points d'apparition.

### Mission & progression
- `MissionDirector` : mission 1 « **Le sapin s'éteint** » (GDD §9) — 3 phases :
  1. Ramasser 3 cristaux lumineux autour du sapin.
  2. Défendre le sapin : 3 vagues.
  3. Vainquez le Garde-givre.
- `CrystalPickup` : cristaux rotatifs/fluottants, collecte par contact.
- `RewardService` : étoiles (selon les morts) + flocons + déblocage « guirlande_1 ».
- `SaveRepository` : sauvegarde JSON locale (profil + progression).
- `Definitions` : classes ScriptableObject (Character / Enemy / Ability / Mission + WaveSpec).

### UI
- `TouchControls` + `TouchLayout` : joystick virtuel et boutons (Attaque / Esquive / Nova / Action).
- `HUDController` : vie, vies restantes, objectif, cristaux, vague, ennemis, barres de recharge.
- `GameUIFlow` : menu principal, pause (Échap), résultats (étoiles + flocons).

## 🎮 Comment lancer (2 minutes)

1. Créer un projet **Unity 6 LTS — Universal 3D (URP)** nommé `ChristmasCouple`.
2. Installer les packages : **Input System** (et activer *Input System Package (New)* ou *Both* dans *Project Settings → Player*), Cinemachine, Netcode for GameObjects, Multiplayer Services, TextMeshPro, AI Navigation.
3. Copier `UnityStarter/Assets/_ChristmasCouple/` dans les `Assets/` du projet.
4. Créer une **scène vide**, ajouter un GameObject vide avec le composant **`GameBootstrap`**.
5. **Play** → menu principal → « Jouer la mission 1 ».

## 🕹️ Contrôles

| Action | Bureau | Mobile |
|---|---|---|
| Déplacement | WASD / ZQSD | Joystick gauche |
| Caméra | Clic droit + souris | Glisser à droite |
| Attaque / tir chargé | Clic gauche ou K (maintenir = chargé) | Bouton Attaque (maintenir) |
| Esquive* | Espace | Bouton Esquive |
| Nova de givre | L | Bouton Nova |
| Interagir* | E | Bouton Action |
| Pause | Échap | Échap (clavier) / bouton à venir |

\* L'esquive et l'interaction sont réservées aux prochains jalons (le bouton est déjà là).

## 📋 Correspondance backlog (BACKLOG.csv)

| ID | Statut |
|---|---|
| CC-003 Boot / chargement | ✅ (flux Boot → Menu géré par GameBootstrap + GameUIFlow) |
| CC-004 Déplacement | ✅ (clavier + tactile) |
| CC-005 Caméra 3e personne | ✅ (orbite + lissage, sans collision — à tester) |
| CC-006 Projectile | ✅ (impact, cooldown, tir chargé) |
| CC-007 Premier ennemi | ✅ (4 types + IA) |
| CC-008 Objectif et vague | ✅ (mission 1 complète, boss inclus) |
| CC-012 Sauvegarde | 🟡 locale JSON (cloud = plus tard) |
| CC-013 Lobby et HUD | 🟡 HUD fait ; lobby réseau = M3 |

## ⏭️ Prochaines étapes (dans l'ordre de la ROADMAP)

1. **M2 — Vertical slice** : esquive, interaction, animations des personnages, VFX neige, audio (musique + SFX), polish visuel.
2. **M3 — Coop en ligne 2 joueurs** : Unity Authentication, Multiplayer Services (sessions privées par code), Relay, Netcode for GameObjects, autorité hôte (commencer par isoler les interfaces réseau — TDD §6).
3. **M4** : village personnalisable (décorations), souvenirs, messages rapides prédéfinis.
4. **Art final** : modèles riggés + animations (Blender + Mixamo recommandés), LOD, puis remplacement des placeholders.
5. **M5** : QA Android sur appareils réels, profiling FPS, bêta.

## ⚠️ Limites connues de cette version

- Le niveau et les personnages sont des **placeholders procéduraux** (capsules, cônes) — le GDD les accepte pour le MVP.
- L'UI est en `OnGUI` (rapide à itérer) : à migrer vers **uGUI/TextMeshPro** pour la qualité finale (CC-013).
- Les ennemis ne sont pas encore poolés (seuls les projectiles le sont).
- Pas de réseau, pas d'animations, pas d'audio encore.
- L'esquive et le mode gaucher ne sont pas encore câblés.


## 🎮 M2 (session 2) — implémenté

- **Esquive** (`PlayerDodge`) : dash avec invulnérabilité brève (Espace / bouton Esquive).
- **Animations procédurales** (`PlayerAnimator`) : bob de marche, inclinaison, coup d'attaque, respiration, punch d'impact.
- **Neige qui tombe** (`SnowSystem`) : particules procédurales.
- **Sons procéduraux** (`AudioService`) : tir, impact, dégâts, cristaux, nova, morts, vagues, UI + vent d'hiver en boucle.
- **Feedbacks** : trail sur les boules de neige, secousse caméra (tir chargé, nova), sons d'impact.
- **Progression visible** : guirlande lumineuse sur le sapin après le déblocage « guirlande_1 ».
- **Bannières de vague** dans le HUD (« VAGUE 2 »).

Reste au programme M2 : animations squelettiques finales, VFX supplémentaires, esquive animée, audio/musique finaux, migration HUD vers TextMeshPro.
