# Game Design Document — Christmas Couple

## 1. Vision

**Christmas Couple** est une aventure mobile 3D coopérative dans laquelle deux joueurs protègent et reconstruisent un village de Noël enchanté. Le jeu associe action accessible, coopération complémentaire, personnalisation et petites attentions romantiques.

**Promesse joueur :** « Construisez votre petit monde de Noël, défendez-le ensemble et partagez des surprises. »

## 2. Public et plateforme

- Plateforme de lancement : Android.
- Mode : deux joueurs en ligne, chacun sur son téléphone.
- Session cible : 8 à 15 minutes.
- Commandes : joystick virtuel, caméra tactile, boutons contextuels.
- Public : joueurs occasionnels et couples; contenu familial, sans chat ouvert obligatoire.

## 3. Piliers de design

1. **Coopération réelle :** les défis sont plus simples lorsque les joueurs coordonnent leurs actions.
2. **Chaleur et émerveillement :** palette lumineuse, musique douce, village vivant.
3. **Progression visible :** chaque mission répare ou décore une partie du village.
4. **Personnalisation positive :** avatars, tenues, décorations et messages privés.
5. **Accessibilité :** commandes simples, tutoriel court, difficulté réglable.

## 4. Boucle principale

1. Les joueurs créent/rejoignent une session privée.
2. Ils choisissent leurs avatars et leurs équipements cosmétiques.
3. Ils sélectionnent une mission.
4. Ils explorent le niveau et collectent des ressources.
5. Ils défendent un objectif contre des vagues d'ennemis.
6. Ils accomplissent un objectif coopératif.
7. Ils gagnent des étoiles, pièces et décorations.
8. Ils retournent au village et voient leur progression.

## 5. Rôles et coopération

Les rôles sont des équipements interchangeables, pas des genres imposés.

- **Gardien / Gardienne du givre :** attaque à distance, ralentissement, protection.
- **Artisan / Artisane des lumières :** pose des pièges, soigne/répare, active les mécanismes.
- Chaque joueur peut choisir n'importe quel rôle.
- Certaines actions demandent une interaction simultanée ou séquencée : activer deux leviers, maintenir un bouclier pendant que l'autre répare, combiner deux pouvoirs.

## 6. Combat

### Actions de base
- Déplacement et esquive courte.
- Lancer de boule de neige.
- Attaque chargée.
- Interaction avec objets et mécanismes.
- Compétence spéciale avec recharge.

### Ennemis de départ
- **Flocon farceur :** faible, rapide, attaque en groupe.
- **Garde-glaçon :** lent, résistant, protège les autres.
- **Lutin givré :** lance des projectiles à distance.
- **Yéti de neige :** mini-boss, attaque de zone télégraphiée.

### Règles
- L'hôte/serveur valide les dégâts, les récompenses et les états des ennemis.
- Les attaques ont un délai, une portée et une zone d'impact lisibles.
- Les ennemis télégraphient les attaques importantes.
- Pas de dégâts entre joueurs.

## 7. Progression et récompenses

- Étoiles : performance de mission.
- Flocons : monnaie de progression.
- Décorations : éléments cosmétiques du village.
- Tenues : cosmétiques de personnages.
- Souvenirs : cartes illustrées ou captures décoratives débloquées.
- Cadeaux surprises : récompenses scénarisées, jamais conditionnées à une dépense réelle.

Aucune mécanique pay-to-win dans le mode coopératif.

## 8. Structure des mondes

### Monde 1 — Christmas Village
Tutoriel, place centrale, sapin magique, premières vagues.

### Monde 2 — Frozen Forest
Chemins gelés, visibilité réduite, ennemis rapides.

### Monde 3 — Candy Land
Énigmes, plateformes, mécanismes synchronisés.

### Monde 4 — Ice Kingdom
Arènes, gardes, boss intermédiaire.

### Monde 5 — Christmas Eve
Finale coopérative, restauration du sapin et célébration.

Pour le MVP, construire uniquement une mission complète du Monde 1.

## 9. Missions du MVP

**Mission 1 : Le sapin s'éteint**
- Objectif : récupérer trois cristaux lumineux.
- Coopération : un joueur attire les ennemis pendant que l'autre active les cristaux.
- Combat : trois petites vagues.
- Boss : Garde-givre.
- Récompense : première guirlande du village.

## 10. Interface

### Écrans
- Splash / chargement
- Menu principal
- Création ou rejoindre une session
- Salon privé avec code d'invitation
- Sélection des avatars et rôles
- Sélection de mission
- Gameplay HUD
- Pause / paramètres
- Résultats de mission
- Village / décoration
- Galerie des souvenirs

### HUD en jeu
- Barres de vie des deux joueurs
- Objectif actuel
- Compteur de ressources
- Joystick gauche
- Bouton attaque
- Bouton esquive
- Bouton compétence
- Bouton interaction contextuel
- Indicateur de connexion

## 11. Contrôles mobiles

- Joystick gauche : déplacement.
- Glisser à droite : caméra.
- Bouton principal : lancer une boule de neige.
- Bouton secondaire : esquive.
- Bouton compétence : pouvoir spécial.
- Bouton contextuel : interagir / réparer / activer.

Prévoir sensibilité caméra, taille de commandes et mode gaucher.

## 12. Fonctionnalités sociales et sécurité

- Sessions privées par code.
- Aucun chat texte libre dans le MVP.
- Messages rapides prédéfinis et positifs.
- Blocage/signalement si des fonctionnalités sociales sont ajoutées plus tard.
- Ne jamais exposer publiquement les prénoms, photos ou informations personnelles sans consentement.
- Les messages romantiques sont facultatifs et personnalisables localement.

## 13. Périmètre MVP

Inclus :
- Un village et une mission.
- Deux avatars jouables (modèles provisoires acceptés).
- Coop en ligne à deux.
- Mouvement, attaque, ennemis, vagues, un boss.
- Récompenses et décoration de base.
- Sauvegarde de progression.
- Menus et HUD.
- Android ARM64.

Exclus du MVP :
- Cinq mondes complets.
- AR.
- PvP.
- Chat vocal.
- Boutique complexe.
- Événements live.
- Éditeur de niveaux.
