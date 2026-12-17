# QA, optimisation et publication Android

## 1. Tests fonctionnels

- Le jeu démarre sans erreur.
- Les scènes se chargent dans le bon ordre.
- Le personnage ne traverse pas le sol.
- Les commandes tactiles restent utilisables sur différents formats d'écran.
- Les deux joueurs peuvent rejoindre la même session.
- Les attaques et dégâts sont cohérents chez les deux joueurs.
- Une mission ne se termine qu'une seule fois.
- Les récompenses ne sont attribuées qu'une seule fois.
- Une déconnexion affiche un état clair.

## 2. Tests appareils

Tester au minimum :
- un appareil Android milieu de gamme;
- un appareil Android récent;
- un écran 16:9;
- un écran 20:9 ou similaire;
- connexion Wi-Fi;
- réseau mobile.

Mesurer FPS, mémoire, chauffe, batterie, temps de chargement et stabilité réseau.

## 3. Optimisation

- Profiling sur appareil réel, pas seulement dans l'éditeur.
- Pooling des ennemis/projectiles/VFX.
- LOD pour les modèles.
- Compression des textures.
- Limiter les ombres temps réel.
- Limiter les particules et transparences.
- Réduire les allocations GC dans Update.
- Tester 30 FPS sur appareils faibles.
- Ajouter des réglages graphiques.

## 4. Sécurité et confidentialité

- Utiliser des sessions privées.
- Ne pas mettre de clés secrètes dans le client.
- Ne pas considérer le client comme autorité sur les récompenses.
- Collecter le minimum de données personnelles.
- Préparer une politique de confidentialité exacte.
- Ajouter les mécanismes de suppression de compte/données si les services choisis l'exigent.
- Vérifier les règles Google Play et les règles relatives aux données des enfants si le jeu peut être utilisé par des mineurs.

## 5. Publication

- Package ID permanent.
- Icône haute résolution.
- Captures d'écran réelles du jeu.
- Description et classification de contenu.
- Politique de confidentialité et formulaire Data Safety.
- Signature release protégée.
- AAB de production.
- Tests internes puis fermés avant production.
- Vérifier les exigences Android/Google Play à la date de publication.

## 6. Critères d'acceptation MVP

Le MVP est prêt pour bêta lorsque :
- deux appareils peuvent terminer ensemble une mission;
- les états essentiels restent synchronisés;
- une déconnexion est gérée sans crash;
- les récompenses sont cohérentes;
- le jeu fonctionne sur les appareils de référence;
- aucun bug bloquant n'est ouvert.
