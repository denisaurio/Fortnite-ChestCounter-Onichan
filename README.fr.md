> 🌸 **OpenChestForToken — Édition Onichan v1.7.0** — vraie carte Battle Royale avec épingles modifiables, six compagnes kawaii, récompenses illustrées, tutoriel complet et overlay thématisé.
> [**Télécharger le .exe**](https://github.com/denisaurio/Fortnite-ChestCounter-Onichan/releases/latest) · [Nouveautés](README.onichan.md) · [Notes de version](RELEASE_NOTES.md)
> Basé sur [LED-N/Fortnite-ChestCounter](https://github.com/LED-N/Fortnite-ChestCounter) v1.5.1 (MIT), adapté par le fork [denisaurio/Fortnite-ChestCounter-Onichan](https://github.com/denisaurio/Fortnite-ChestCounter-Onichan). [Español (guide détaillé)](README.es.md) · [English](README.md)

<div align="center">

[English](README.md) · **Français** · [Español](README.es.md)

<img src="docs/icon.png" alt="" width="88">

# OpenChestForToken

[![version](https://img.shields.io/github/v/release/denisaurio/Fortnite-ChestCounter-Onichan?style=flat-square&label=version&color=e8b04b)](../../releases/latest) [![téléchargements](https://img.shields.io/github/downloads/denisaurio/Fortnite-ChestCounter-Onichan/total?style=flat-square&label=t%C3%A9l%C3%A9chargements&color=e8b04b)](../../releases) ![Windows 10 | 11](https://img.shields.io/badge/Windows-10%20%7C%2011-3a7bd5?style=flat-square) [![licence](https://img.shields.io/github/license/denisaurio/Fortnite-ChestCounter-Onichan?style=flat-square&label=licence&color=555)](LICENSE)

**Compte chaque coffre que tu ouvres dans Fortnite, partie après partie, avec une interface kawaii et un overlay qui se fond dans le jeu.**

<img src="docs/overlay-fr.png" alt="Overlay entre deux parties" height="150">&nbsp;&nbsp;&nbsp;&nbsp;<img src="docs/overlay-match-fr.png" alt="Overlay pendant une partie" height="150">

[**⬇ Télécharger `OpenChestForToken By denisaurio.exe`**](../../releases/latest) · Windows 10 / 11 · gratuit · un seul fichier, sans installation

</div>

---

OpenChestForToken lit les replays enregistrés par Fortnite après chaque partie et tient le compte de tes coffres ouverts et des trésors de la chasse. Un overlay transparent affiche les chiffres par-dessus le jeu ; la fenêtre garde ton historique, tes chances et ta collection. L'onglet **Mapa** affiche la vraie carte Battle Royale pour préparer tes chutes et tes routes.

> Il compte les coffres **que tu as ouverts**. La carte et ses épingles sont une aide visuelle, pas un détecteur de coffres.

Le [README espagnol](README.es.md) contient le guide complet et détaillé.

## Démarrer

1. Télécharge **`OpenChestForToken By denisaurio.exe`** depuis la [dernière release](../../releases/latest). Ce seul fichier suffit : tous les visuels sont intégrés.
2. Active les rediffusions dans Fortnite : *Paramètres → Jeu → Rediffusions → Enregistrer les rediffusions : **Activé***.
3. Lance l'exe. Windows peut afficher « Windows a protégé votre ordinateur » (exe non signé) : *Informations complémentaires → Exécuter quand même*.
4. La carte de bienvenue règle l'essentiel ; les replays déjà présents sont comptés tout de suite. Les coffres sont ajoutés **quelques secondes après chaque partie**, Fortnite n'écrivant la clé qu'à la fin.
5. Laisse l'app ouverte pendant que tu joues ; tu peux la réduire. Passe Fortnite en **Plein écran fenêtré** pour voir l'overlay.

> **Sécurité :** les replays sont lus en lecture seule dans `%LOCALAPPDATA%\FortniteGame\Saved\Demos` ; aucune modification du jeu, aucun accès à sa mémoire, aucun login ni télémétrie. La fenêtre n'est servie qu'à `127.0.0.1`. Les mises à jour sont désactivées dans cette édition : l'exe n'est jamais remplacé automatiquement.

## Les huit onglets

| Onglet | Contenu |
|---|---|
| **Inicio** (Accueil) | Total, session, dernière partie, trésors, boutons de l'overlay, activité et avatar découpé (sans fond carré coloré). |
| **Informe** (Rapport) | Statistiques complètes au style kawaii, chances, collection et équipe. |
| **Mapa** (Carte) | Vraie carte Fortnite Battle Royale, épingles POI, assistant de chute, route, calcul rapide et récompenses. |
| **Compañeras** (Compagnes) | Six compagnes, visuels carrés découpés, paramètres de voix et aperçu de l'overlay. |
| **Tutorial** | Guide pas à pas : suivant/précédent, points, lecture auto, pause, arrêt et état terminé. |
| **Overlay** | Overlay en jeu et page transparente pour OBS. |
| **Ajustes** (Réglages) | Langue, heures, zone de notification, démarrage, dossier des replays, profil. |
| **Ayuda** (Aide) | Fonctionnement, dossier de données, journal d'erreurs, lien GitHub et bouton **Désinstaller**. |

## Carte, compagnes, récompenses et tutoriel

- **Mapa :** une vraie image de la carte Battle Royale. Les épingles sont basées sur les données de points d'intérêt (POI) de **Fortnite.GG** ; tu peux les **déplacer en les glissant**, les **renommer**, en **ajouter**, en **supprimer** et **enregistrer** le tout dans ton profil. L'assistant de chute et la route suggérée restent disponibles. Les épingles servent à planifier ; le comptage vient toujours des replays.
- **Compañeras :** **Bocchi, Ryo, Nijika, Kasane Teto, Kita Ikuyo et Kanon Shibuya**, avec de nouveaux portraits carrés découpés, des paramètres de voix distincts (hauteur, vitesse, volume) et **un clip MP3 fish.audio intégré chacune** (clones synthétiques et voix publiques de la bibliothèque). Aucun enregistrement original, aucune clé d'API requise ; la synthèse Windows sert de repli.
- **Récompenses :** images locales associées par titre/identifiant, pour les **semaines 1 à 4**, avec des **marqueurs provisoires pour la semaine 5**. Les cases *J'ai / Je veux* sont enregistrées dans le profil.
- **Tutorial :** diapositives avec **Suivant/Précédent**, des **points** pour sauter d'une étape à l'autre, **lecture automatique**, **pause**, **arrêt** et un **état « terminé »**. Aucun fichier vidéo nécessaire.

## Chiffres, équipe et rapport

- Le crayon de *Coffres au total* permet d'ajouter les coffres ouverts avant l'app ; chaque nombre s'ajoute aux précédents et une **×** annule un ajout. Le bouton **Calcular** du calcul rapide fonctionne à nouveau et affiche des **entiers** (400, pas 400.00).
- Les totaux d'équipe utilisent les **vraies données par joueur** des replays (*Cofres reales por jugador*). Attention : un replay n'enregistre que ce qui se passe à environ **150 m** de ton joueur ; les coffres des coéquipiers éloignés manquent et le total réel peut être plus élevé.
- **Informe** se met à jour après chaque partie : total, parties, moyenne, record, trésors, coffres par jour, types de coffres, chances (hebdo et saison, heures du trésor) et collection. Son style kawaii est désormais aligné sur le reste de l'interface.

## Overlay et réglages

L'overlay affiche le total (avec un point rouge pendant la partie), la dernière partie, la session et les trésors ; la compagne peut apparaître à côté. **Ctrl+Maj+O** affiche/masque, **Ctrl+Maj+L** verrouille/déverrouille (plein écran fenêtré requis). L'onglet **Overlay** règle style, taille et opacité et écrit la page OBS transparente `overlay.html` toutes les 5 secondes ; *Copier le chemin* copie son emplacement.

**Ajustes :** langue, heures locales/UTC, horloge 12/24 h, zone de notification, dossier des replays et profil. **Ouvrir avec Fortnite reste désactivé jusqu'à confirmation explicite.** **Les mises à jour sont désactivées** dans cette édition personnalisée.

**Ayuda :** dossier de données, journal d'erreurs, lien de signalement et bouton **Désinstaller** clair : l'app se ferme, `OpenChestForToken By denisaurio.exe` est supprimé, et tu choisis de garder historique et réglages ou de tout effacer.

Les données restent dans le dossier hérité `%APPDATA%\ChestCounter` (conservé pour compatibilité ; **Ayuda → Ouvrir le dossier des données**) : `data.json`, `config.json`, `report.html`, `overlay.html`, `matches.csv`, `content.json`, `images\`, `webview\` et `errors.log`.

## FAQ

- **Rien n'est compté ?** Active les rediffusions et laisse l'app ouverte à la fin de la partie ; l'activité explique les parties ignorées (seul le Battle Royale de la saison compte).
- **Caisses de munitions ?** Non comptées. Les coffres détruits le sont ; un coffre rechargé et rouvert compte à nouveau.
- **⚠ sur une partie ?** Fortnite n'a pas enregistré les destructions par véhicule : désactive les replays haute qualité et redémarre le jeu. Un replay incomplet ne peut pas être compté.
- **Fish Audio ?** Six clips MP3 sont intégrés à l'exécutable ; aucune clé ni connexion n'est nécessaire. En secours, la synthèse vocale Windows est utilisée.
- **Impossible de supprimer l'exe ?** Si tu as confirmé *Ouvrir avec Fortnite*, désactive l'option dans **Ajustes** ou utilise **Ayuda → Désinstaller**.
- **Fenêtre blanche ?** Installe [WebView2](https://developer.microsoft.com/microsoft-edge/webview2/) si nécessaire. Une seule instance peut tourner à la fois.

## Ligne de commande et compilation

```
OpenChestForToken By denisaurio.exe --lang <fr|en|es>   changer la langue
OpenChestForToken By denisaurio.exe --demos <dossier>   autre dossier de replays
OpenChestForToken By denisaurio.exe --data <dossier>    autre dossier de données
OpenChestForToken By denisaurio.exe --once              analyser les replays terminés puis quitter
OpenChestForToken By denisaurio.exe --reset-config      oublier les réglages (historique conservé)
OpenChestForToken By denisaurio.exe --overlay-preview <fichier.png>   enregistrer des aperçus puis quitter
```

Installe le [SDK .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) (Windows x64) et double-clique sur **`build.bat`** : l'exe monofichier `OpenChestForToken By denisaurio.exe` est créé dans `dist\`. GitHub Actions compile à chaque push et joint l'exe aux releases `v*` avec le texte de [`RELEASE_NOTES.md`](RELEASE_NOTES.md).

## Licence et crédits

[MIT](LICENSE). La lecture des replays s'appuie sur [FortniteReplayDecompressor](https://github.com/Shiqan/FortniteReplayDecompressor) de Shiqan (MIT), légèrement modifié : voir [`lib/PATCHES.md`](lib/PATCHES.md). La fenêtre utilise [Microsoft Edge WebView2](https://developer.microsoft.com/microsoft-edge/webview2/). Les titres utilisent la police [Pirata One](https://fonts.google.com/specimen/Pirata+One) (SIL Open Font License, incluse parmi les ressources). Images et horaires des trésors : [fortnite.bot](https://fortnite.bot). Données POI de la carte : [Fortnite.GG](https://fortnite.gg). Merci à [koiseka](https://github.com/koiseka) pour ses corrections du comptage ([#6](../../pull/6)).

Ce projet n'est ni affilié, ni approuvé, ni sponsorisé par Epic Games. Fortnite est une marque déposée d'Epic Games, Inc.
