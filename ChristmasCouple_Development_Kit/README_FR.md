# Christmas Couple — Kit de conception et de démarrage Unity

Ce kit rassemble la conception fonctionnelle, l'architecture technique, le plan de production, les conventions de projet et des scripts C# de démarrage pour **Christmas Couple**, un jeu mobile 3D coopératif à deux joueurs sur Android.

## Ce que contient le ZIP

- `Documentation/GDD.md` : Game Design Document (concept, boucle de jeu, niveaux, systèmes, UI, accessibilité).
- `Documentation/TDD.md` : architecture technique Unity 6, réseau, données, scènes et systèmes.
- `Documentation/ART_AUDIO_GUIDE.md` : direction artistique, personnages, environnements, VFX et audio.
- `Documentation/QA_RELEASE.md` : stratégie de tests, optimisation Android et checklist de publication.
- `Planning/ROADMAP.md` : étapes de production et jalons.
- `Planning/BACKLOG.csv` : backlog initial priorisé.
- `UnityStarter/` : structure de dossiers et scripts C# de base.

## Démarrage recommandé

1. Installer Unity 6 LTS via Unity Hub avec Android Build Support, Android SDK & NDK Tools et OpenJDK.
2. Créer un projet **Universal 3D (URP)** nommé `ChristmasCouple`.
3. Installer les packages via Package Manager :
   - Input System
   - Cinemachine
   - Netcode for GameObjects
   - Multiplayer Services (sessions/Lobby/Relay selon la version disponible)
   - TextMeshPro (généralement déjà disponible)
4. Copier le contenu de `UnityStarter/Assets/_ChristmasCouple/` dans le dossier correspondant de votre projet Unity.
5. Lire `Documentation/TDD.md` avant d'implémenter le multijoueur.
6. Pour le prototype actuel : créer une scène vide, ajouter un GameObject avec le composant `GameBootstrap`, appuyer sur Play. Détails dans `UnityStarter/Assets/_ChristmasCouple/PROJECT_SETUP.txt`.

## État du développement

Le starter inclut désormais le gameplay des jalons **M0/M1** : déplacement, caméra, combat (boules de neige + nova de givre), 4 types d'ennemis avec boss, mission 1 « Le sapin s'éteint », sauvegarde, HUD et contrôles tactiles. Voir **`Documentation/DEV_STATUS.md`** pour le détail, les limites et les prochaines étapes (M2 vertical slice, M3 multijoueur).

## Limites importantes

Ce ZIP est un **dossier de conception et un starter technique**, pas un projet Unity compilable prêt à publier. Il ne contient pas de modèles 3D, animations, musiques, textures commerciales, scènes Unity sérialisées, clés de services, ni APK. Les scripts sont des bases de travail à intégrer et tester dans votre version exacte de Unity et des packages. Le multijoueur doit être implémenté et validé séparément.

## Paramètres de départ

- Moteur : Unity 6 LTS
- Pipeline : URP
- Langage : C#
- Cible initiale : Android ARM64
- Orientation : paysage
- Joueurs : 2 en coopération en ligne
- Style : 3D stylisé premium, chaleureux et festif
- Première livraison : vertical slice d'un niveau jouable
