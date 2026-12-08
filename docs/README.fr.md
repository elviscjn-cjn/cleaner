<p align="center">
  <a href="../README.md">简体中文</a> ·
  <a href="README.en.md">English</a> ·
  <a href="README.zh-TW.md">繁體中文</a> ·
  <a href="README.ja.md">日本語</a> ·
  <a href="README.ko.md">한국어</a> ·
  <a href="README.es.md">Español</a> ·
  <strong>Français</strong> ·
  <a href="README.de.md">Deutsch</a> ·
  <a href="README.ru.md">Русский</a> ·
  <a href="README.pt.md">Português</a> ·
  <a href="README.it.md">Italiano</a> ·
  <a href="README.ar.md">العربية</a> ·
  <a href="README.hi.md">हिन्दी</a> ·
  <a href="README.id.md">Bahasa Indonesia</a> ·
  <a href="README.vi.md">Tiếng Việt</a> ·
  <a href="README.th.md">ไทย</a> ·
  <a href="README.tr.md">Türkçe</a> ·
  <a href="README.pl.md">Polski</a> ·
  <a href="README.nl.md">Nederlands</a> ·
  <a href="README.uk.md">Українська</a>
</p>

# cleaner

**Un gestionnaire des tâches Windows capable de tout nettoyer, puis de relancer vos logiciels résidents.**

cleaner est un gestionnaire des tâches Windows léger écrit en C# et WPF. En plus d'afficher et de terminer des processus, il permet de fermer en un clic les logiciels indésirables selon une liste blanche, de tout nettoyer avant l'arrêt du système et de relancer d'un seul clic vos outils résidents de la zone de notification (méthode de saisie, capture d'écran, traduction, contrôle du volume, etc.) après le nettoyage, vous évitant de les rouvrir manuellement un par un.

## Aperçu de l'interface

| Fenêtre principale (sombre) | Fenêtre principale (clair) |
| :---: | :---: |
| ![Fenêtre principale sombre](images/main-dark.png) | ![Fenêtre principale clair](images/main-light.png) |

| Interface en anglais | Boîte de dialogue Alimentation et nettoyage | Menu rapide de la zone de notification |
| :---: | :---: | :---: |
| ![Interface en anglais](images/main-en.png) | ![Boîte de dialogue Alimentation](images/power-dialog.png) | ![Menu de la zone de notification](images/tray-menu.png) |

## Fonctionnalités

- **Surveillance des processus** : regroupe les processus actifs de la session en cours par nom de logiciel (avec possibilité de déplier) et affiche le titre de fenêtre, le PID, le pourcentage CPU, l'utilisation de la mémoire physique et l'état de protection ; cliquez sur l'en-tête d'une colonne pour trier par mémoire, CPU, PID ou état. Prend en charge la recherche en temps réel (`Ctrl+F`), le filtrage par état, la sélection multiple par glisser-déposer au bouton gauche, le double-clic pour ajouter ou retirer rapidement de la liste blanche, le menu contextuel (terminer, ajouter/retirer de la liste blanche, de la liste de conservation en profondeur ou de la protection système, copier les informations du processus, ouvrir l'emplacement du fichier), la touche `Delete` pour terminer la sélection (avec possibilité d'annuler en relançant rapidement via la barre de notification après l'opération) et `F5` pour actualiser.
- **Nettoyage en un clic** : ferme en un clic tous les logiciels qui ne figurent ni dans la liste blanche ni dans la liste de protection système. Permet de basculer entre « fermeture douce prioritaire → arrêt forcé après délai » (délai configurable de 500–4000 ms) et « arrêt forcé immédiat », avec en option la fermeture de toutes les fenêtres de dossiers de l'Explorateur de fichiers (sans redémarrer la barre des tâches) ainsi qu'une fenêtre d'aperçu et de confirmation avant nettoyage, et affiche le total de mémoire libérée une fois le nettoyage terminé.
- **Nettoyage en profondeur** : ne conserve que les processus de la liste de conservation en profondeur et la protection système centrale (avec option pour réutiliser la liste blanche standard), idéal pour libérer de la mémoire ou faire place nette avant d'éteindre l'ordinateur.
- **Restauration des applications résidentes** : lance silencieusement et dans l'ordre, selon la liste de restauration des résidents, les logiciels activés qui ne sont pas en cours d'exécution ; permet de déplacer les éléments vers le haut ou le bas pour ajuster l'ordre de restauration, de configurer un délai de lancement échelonné (0 / 300 / 800 / 1500 ms) et signale clairement le logiciel concerné ainsi que la cause en cas d'échec du lancement. Prend en charge aussi bien les fichiers `.exe` classiques (avec paramètres de lancement) que les applications UWP (`shell:AppsFolder\...`).
- **Boîte de dialogue Nettoyage et alimentation** : permet d'éteindre ou de redémarrer après un nettoyage selon la stratégie choisie, tout en offrant un accès direct à l'arrêt ou au redémarrage sans nettoyage. Vous pouvez personnaliser la méthode de nettoyage avant arrêt (nettoyage en profondeur / nettoyage en un clic / fermer uniquement les dossiers / aucun nettoyage), le compte à rebours tampon (0 / 3 / 5 / 10 secondes, annulable ou exécutable immédiatement à tout moment), le temps d'attente d'écriture sur disque après nettoyage (0 / 450 / 1000 / 2000 ms) et l'ajout éventuel du paramètre forcé `/f`.
- **Listes blanches et protection contre les arrêts accidentels** :
  - La liste blanche, la liste de conservation en profondeur et la protection système centrale prennent toutes en charge les caractères génériques `*` et `?`, l'activation/désactivation individuelle, l'importation en parcourant les fichiers `.exe`, l'édition par double-clic, la suppression par lot et la restauration des valeurs par défaut, avec synchronisation en temps réel vers les fichiers `.txt` du même dossier.
  - 11 processus système critiques anti-écran bleu (`system`, `idle`, `registry`, `smss`, `csrss`, `wininit`, `winlogon`, `services`, `lsass`, `dwm` et `cleaner` lui-même) sont verrouillés de façon permanente par une protection noyau et ne sont jamais terminés, quel que soit le mode.
- **Zone de notification, raccourcis globaux et menu du bureau** : prend en charge la réduction dans la zone de notification à la fermeture, le démarrage silencieux dans la zone de notification à l'ouverture de session Windows, 5 raccourcis clavier globaux au choix pour le nettoyage en un clic, ainsi que l'ajout d'un raccourci « Nettoyage en profondeur » dans le menu contextuel d'un espace vide du bureau Windows.
- **Légèreté et animations** : lorsque la fenêtre est réduite ou masquée dans la zone de notification, l'actualisation et les animations se mettent automatiquement en pause et la mémoire inactive est récupérée ; inclut des thèmes sombre et clair intégrés (`Ctrl+T` pour une transition fluide, suit le système par défaut) ainsi qu'une interface bilingue en chinois simplifié et en anglais (suit la langue du système par défaut, modifiable dans les paramètres et enregistrée dans `cleaner.ini`).

### Paramètres de ligne de commande

| Paramètre | Action |
| --- | --- |
| `--clean` / `-s` | Exécute un nettoyage en un clic sans interface et affiche une notification dans la zone de notification une fois terminé |
| `--deepclean` / `--deep` | Exécute un nettoyage en profondeur sans interface |
| `--autostart` / `--tray` | Démarre silencieusement directement dans la zone de notification |
| `--theme Light\|Dark` | Force temporairement le thème clair ou sombre |
| `--lang zh\|en` | Force temporairement l'interface en chinois ou en anglais |

## Compilation

Environnement d'exécution et de compilation : Windows 10 / 11 avec le .NET Framework 4.x intégré au système ; Visual Studio n'est pas nécessaire.

```powershell
powershell -ExecutionPolicy Bypass -File src\build.ps1
```

Le script appelle `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe` et génère `cleaner.exe` à la racine du dépôt. Si le fichier d'icône `src\app.ico` est absent, il exécute d'abord automatiquement `src\generate_logo.ps1` pour le créer.

## Fichiers de données

cleaner lit et écrit les fichiers de configuration personnels suivants dans le même répertoire que l'exécutable (ils sont déjà inclus dans `.gitignore` et ne sont pas envoyés dans le dépôt) :

| Fichier | Rôle |
| --- | --- |
| `cleaner.ini` | Paramètres de l'application (thème, langue, raccourci, stratégies de nettoyage et d'arrêt, etc.) |
| `白名单.txt` | Règles des logiciels à conserver lors du nettoyage en un clic |
| `深度保留名单.txt` | Règles des logiciels à conserver lors du nettoyage en profondeur |
| `系统保护名单.txt` | Règles personnalisables de protection système |
| `常驻恢复清单.txt` | Liste des logiciels résidents à restaurer ; voir l'exemple de format dans [examples/常驻恢复清单.example.txt](../examples/常驻恢复清单.example.txt) |
| `cleaner-error.log` | Journal d'erreurs enregistré en cas d'échec au démarrage |

Lors de la première exécution, les fichiers de listes sont générés automatiquement à partir des modèles par défaut intégrés.

> Mise à niveau depuis l'ancienne version « 进程与软件清理管家 » : lors de la première exécution, l'ancien fichier `清理管家配置.ini` est automatiquement copié vers `cleaner.ini` (tout en conservant l'ancien fichier), et les fichiers de listes gardent leurs noms d'origine sans migration nécessaire ; l'activation ou la désactivation du démarrage automatique ou du menu contextuel du bureau dans la nouvelle version nettoie également les anciennes entrées du registre.

## Licence

Copyright (C) 2026 Elvis

Ce projet est publié sous licence open source [GNU General Public License v3.0 (GPL-3.0)](../LICENSE) : vous pouvez l'utiliser, le modifier et le redistribuer librement, à condition que toute version modifiée distribuée publie également l'intégralité de son code source sous licence GPL-3.0.
