namespace ChestCounter;

/// <summary>
/// The page of the graphical interface: one HTML file (styles and script inside), drawn by the script from the state
/// the counter sends (<see cref="GuiServer"/>). Texts come with the state, in the chosen language.
/// </summary>
public static class GuiPage
{
    /// <summary>Every text of the page, in the chosen language.</summary>
    public static Dictionary<string, string> Texts() => new()
    {
        ["home"] = L.T("Accueil", "Home", "Inicio"),
        ["report"] = L.T("Rapport", "Report", "Informe"),
        ["overlay"] = L.T("Overlay", "Overlay", "Overlay"),
        ["settings"] = L.T("Réglages", "Settings", "Ajustes"),
        ["help"] = L.T("Aide", "Help", "Ayuda"),
        ["total"] = L.T("Coffres au total", "Chests in total", "Cofres en total"),
        ["totalSub"] = L.T("ouverts ou détruits par toi", "opened or destroyed by you", "abiertos o destruidos por ti"),
        ["byHand"] = L.T("dont {0} ajoutés à la main", "{0} of them added by hand", "de ellos, {0} añadidos a mano"),
        ["session"] = L.T("Session", "Session", "Sesión"),
        ["last"] = L.T("Dernière partie", "Last match", "Última partida"),
        ["squad"] = L.T("Cofres reales por jugador", "Real chests per player", "Cofres reales por jugador"),
        ["squadSub"] = L.T("tú + {0} de tus compañeros (reales)", "you + {0} from your teammates (real)", "tú + {0} de tus compañeros (reales)"),
        ["squadPlayers"] = L.T("Compañeros: {0}", "Teammates: {0}", "Compañeros: {0}"),
        ["inaccurate"] = L.T("imprécis", "inaccurate", "impreciso"),
        ["inaccurateWhy"] = L.T("Compté dans TES replays : un coffre ouvert par un coéquipier à plus de 150 m de toi n'y est pas, et rien n'est enregistré après ton départ de la partie. Le vrai total de l'équipe est plus haut.",
            "Counted in YOUR replays: a chest a teammate opens more than 150 m away from you is not in them, and nothing is recorded once you leave the match. The real squad total is higher.",
            "Contado en TUS repeticiones: un cofre que un compañero abre a más de 150 m de ti no está en ellas, y no se graba nada después de que salgas de la partida. El total real del equipo es mayor."),
        ["treasures"] = L.T("Trésors", "Treasures", "Tesoros"),
        ["matches"] = L.T("parties", "matches", "partidas"),
        ["perMatch"] = L.T("{0} par partie", "{0} per match", "{0} por partida"),
        ["openReport"] = L.T("Ouvrir le rapport", "Open the report", "Abrir el informe"),
        ["showOverlay"] = L.T("Afficher l'overlay", "Show the overlay", "Mostrar el overlay"),
        ["hideOverlay"] = L.T("Masquer l'overlay", "Hide the overlay", "Ocultar el overlay"),
        ["lock"] = L.T("Verrouiller l'overlay", "Lock the overlay", "Bloquear el overlay"),
        ["unlock"] = L.T("Déverrouiller pour le déplacer", "Unlock to move it", "Desbloquear para moverlo"),
        ["activity"] = L.T("Activité", "Activity", "Actividad"),
        ["noActivity"] = L.T("Rien pour l'instant.", "Nothing yet.", "Nada por ahora."),
        ["analyzing"] = L.T("Analyse de tes replays…", "Analyzing your replays…", "Analizando tus repeticiones…"),
        ["whatsNew"] = L.T("Nouveautés de la {0}", "What's new in {0}", "Novedades de la {0}"),
        ["newVersion"] = L.T("Nouvelle version {0} disponible", "New version {0} available", "Nueva versión {0} disponible"),
        ["install"] = L.T("Installer", "Install", "Instalar"),
        ["checkUpdate"] = L.T("Rechercher une mise à jour", "Check for updates", "Buscar actualizaciones"),
        ["welcome"] = L.T("Bienvenue !", "Welcome!", "¡Bienvenido!"),
        ["welcomeText"] = L.T("Active d'abord les rediffusions dans Fortnite : Paramètres → Jeu → Rediffusions → Enregistrer les rediffusions. Ensuite, laisse le compteur ouvert : chaque partie est comptée quelques secondes après sa fin. Des coffres ouverts avant ? Le crayon de « Coffres au total » permet de les ajouter.",
            "First turn on replays in Fortnite: Settings → Game → Replays → Record Replays. Then keep the counter open: each match is counted a few seconds after it ends. Chests opened before? The pencil of \"Chests in total\" adds them.",
            "Primero activa las repeticiones en Fortnite: Ajustes → Juego → Repeticiones → Grabar repeticiones. Luego deja el contador abierto: cada partida se cuenta unos segundos después de terminar. ¿Cofres abiertos antes? El lápiz de «Cofres en total» permite añadirlos."),
        ["ok"] = L.T("OK", "OK", "OK"),
        ["moreInfo"] = L.T("En savoir plus", "More info", "Más información"),
        ["wMin"] = L.T("Réduire", "Minimize", "Minimizar"),
        ["wMax"] = L.T("Agrandir", "Maximize", "Maximizar"),
        ["wRestore"] = L.T("Niveau inférieur", "Restore down", "Restaurar"),
        ["wClose"] = L.T("Fermer", "Close", "Cerrar"),
        ["keepOpen"] = L.T("Garder le compteur ouvert", "Keep the counter open", "Mantener el contador abierto"),
        ["autoCloseText"] = L.T("Fortnite est fermé : le compteur, ouvert avec Fortnite, va se fermer tout seul.", "Fortnite is closed: the counter, opened with Fortnite, is about to close by itself.", "Fortnite está cerrado: el contador, abierto con Fortnite, se va a cerrar solo."),
        ["welcomeQuick"] = L.T("Tes premiers réglages (tu les retrouves à tout moment dans Réglages) :", "Your first settings (you find them at any time in Settings):", "Tus primeros ajustes (los encuentras en cualquier momento en Ajustes):"),
        ["welcomeDone"] = L.T("C'est parti !", "Let's go!", "¡Vamos!"),
        ["inGame"] = L.T("Overlay en jeu", "In-game overlay", "Overlay en el juego"),
        ["inGameHelp"] = L.T("Petite fenêtre toujours au premier plan qui affiche tes coffres en jeu (Fortnite en « Plein écran fenêtré »). Ctrl+Maj+O : afficher / masquer, Ctrl+Maj+L : verrouiller.",
            "Small always-on-top window that shows your chests in game (Fortnite in \"Windowed Fullscreen\"). Ctrl+Shift+O: show / hide, Ctrl+Shift+L: lock.",
            "Pequeña ventana siempre visible que muestra tus cofres en el juego (Fortnite en «Pantalla completa en ventana»). Ctrl+Mayús+O: mostrar / ocultar, Ctrl+Mayús+L: bloquear."),
        ["style"] = L.T("Style", "Style", "Estilo"),
        ["hud"] = L.T("HUD (intégré au jeu)", "HUD (blends into the game)", "HUD (integrado en el juego)"),
        ["classic"] = L.T("Classique (carte sombre)", "Classic (dark card)", "Clásico (tarjeta oscura)"),
        ["size"] = L.T("Taille", "Size", "Tamaño"),
        ["opacity"] = L.T("Opacité", "Opacity", "Opacidad"),
        ["squadToggle"] = L.T("Afficher le total d'équipe", "Show the squad total", "Mostrar el total del equipo"),
        ["squadHelp"] = L.T("Tes coffres + ceux de tous tes coéquipiers (même aléatoires), sur l'overlay et l'accueil.",
            "Your chests + those of all your teammates (random ones too), on the overlay and the home tab.",
            "Tus cofres + los de todos tus compañeros (también los aleatorios), en el overlay y el inicio."),
        ["obs"] = L.T("Overlay pour OBS (stream)", "Overlay for OBS (stream)", "Overlay para OBS (directo)"),
        ["obsSteps"] = L.T("Dans OBS : Sources → + → Navigateur, coche « Fichier local », choisis ce fichier. Largeur 360, hauteur 220 (450 × 300 en classique). Pour ne l'avoir que sur le stream, désactive l'overlay en jeu : la page continue d'être mise à jour.",
            "In OBS: Sources → + → Browser, tick \"Local file\", pick this file. Width 360, height 220 (450 × 300 for classic). To have it on the stream only, turn the in-game overlay off: the page keeps being updated.",
            "En OBS: Fuentes → + → Navegador, marca «Archivo local», elige este archivo. Ancho 360, alto 220 (450 × 300 en clásico). Para tenerlo solo en el directo, desactiva el overlay en el juego: la página se sigue actualizando."),
        ["copy"] = L.T("Copier le chemin", "Copy the path", "Copiar la ruta"),
        ["copied"] = L.T("Copié !", "Copied!", "¡Copiado!"),
        ["preview"] = L.T("Aperçu", "Preview", "Vista previa"),
        ["language"] = L.T("Langue", "Language", "Idioma"),
        ["times"] = L.T("Heures affichées", "Times shown in", "Horas mostradas en"),
        ["timesHelp"] = L.T("Dans le rapport et ici : semaines, heures du trésor, parties.", "In the report and here: weeks, Treasure Hours, matches.", "En el informe y aquí: semanas, horas del tesoro, partidas."),
        ["timesLocal"] = L.T("Heure locale ({0})", "Local time ({0})", "Hora local ({0})"),
        ["timesUtc"] = L.T("UTC (heure du jeu)", "UTC (game time)", "UTC (hora del juego)"),
        ["clock"] = L.T("Horloge", "Clock", "Reloj"),
        ["clockAuto"] = L.T("Comme Windows ({0})", "Same as Windows ({0})", "Como Windows ({0})"),
        ["clock12"] = L.T("12 heures (10:54 PM)", "12-hour (10:54 PM)", "12 horas (10:54 PM)"),
        ["clock24"] = L.T("24 heures (22:54)", "24-hour (22:54)", "24 horas (22:54)"),
        ["h12"] = L.T("12 h", "12-hour", "12 h"),
        ["h24"] = L.T("24 h", "24-hour", "24 h"),
        ["tray"] = L.T("Réduire dans la zone de notification", "Minimize to the notification area", "Minimizar al área de notificación"),
        ["trayHelp"] = L.T("Oui : réduire la fenêtre la range à côté de l'horloge, en bas à droite de la barre des tâches (icône du coffre, parfois derrière la petite flèche ^). Non : elle reste dans la barre des tâches comme une fenêtre normale. Dans les deux cas, le compteur continue de compter.",
            "Yes: minimizing the window puts it next to the clock, at the bottom right of the taskbar (chest icon, sometimes behind the small ^ arrow). No: it stays in the taskbar like a normal window. Either way, the counter keeps counting.",
            "Sí: minimizar la ventana la coloca junto al reloj, abajo a la derecha de la barra de tareas (icono del cofre, a veces detrás de la pequeña flecha ^). No: se queda en la barra de tareas como una ventana normal. En ambos casos, el contador sigue contando."),
        ["footerWindow"] = L.T("La croix de la fenêtre ferme le compteur (après confirmation).", "The close button of the window stops the counter (after asking).", "La cruz de la ventana cierra el contador (tras confirmarlo)."),
        ["withFortnite"] = L.T("Ouvrir avec Fortnite", "Open with Fortnite", "Abrir con Fortnite"),
        ["withFortniteHelp"] = L.T("Un petit processus invisible attend Fortnite et ouvre le compteur, qui se ferme après.", "A tiny invisible process waits for Fortnite and opens the counter, which closes afterwards.", "Un pequeño proceso invisible espera a Fortnite y abre el contador, que se cierra después."),
        ["updates"] = L.T("Mises à jour", "Updates", "Actualizaciones"),
        ["upPrompt"] = L.T("Proposées", "Offered", "Propuestas"),
        ["upAuto"] = L.T("Installées automatiquement", "Installed automatically", "Instaladas automáticamente"),
        ["upOff"] = L.T("Désactivées", "Off", "Desactivadas"),
        ["upDisabled"] = L.T("Actualizaciones desactivadas en esta edición personalizada. Descarga la nueva versión desde la página del proyecto si quieres actualizar.",
            "Updates are disabled in this custom edition. Download the new version from the project page if you want to update.",
            "Actualizaciones desactivadas en esta edición personalizada. Descarga la nueva versión desde la página del proyecto si quieres actualizar."),
        ["profile"] = L.T("Compte (profil)", "Account (profile)", "Cuenta (perfil)"),
        ["demos"] = L.T("Dossier des replays", "Replays folder", "Carpeta de repeticiones"),
        ["demosMissing"] = L.T("Introuvable : Fortnite le crée à la première partie enregistrée.", "Not found: Fortnite creates it with the first recorded match.", "No encontrada: Fortnite la crea con la primera partida grabada."),
        ["save"] = L.T("Enregistrer", "Save", "Guardar"),
        ["editChests"] = L.T("Modifier mon nombre de coffres", "Edit my number of chests", "Modificar mi número de cofres"),
        ["close"] = L.T("Fermer", "Close", "Cerrar"),
        ["manual"] = L.T("Coffres ajoutés à la main", "Chests added by hand", "Cofres añadidos a mano"),
        ["manualHelp"] = L.T("Les coffres ouverts avant d'utiliser le compteur. Chaque nombre s'ajoute à ce que tu as déjà ajouté (un nombre négatif en retire) ; la croix annule un ajout.", "The chests opened before using the counter. Each number is added to what you already added (a negative number removes some); the cross undoes an addition.", "Los cofres abiertos antes de usar el contador. Cada número se suma a lo que ya añadiste (un número negativo quita cofres); la cruz anula un añadido."),
        ["manualTotal"] = L.T("Ajoutés à la main : {0}", "Added by hand: {0}", "Añadidos a mano: {0}"),
        ["addBtn"] = L.T("Ajouter", "Add", "Añadir"),
        ["removeEntry"] = L.T("Annuler cet ajout", "Undo this addition", "Anular este añadido"),
        ["thisWeek"] = L.T("Ouverts cette semaine", "Opened this week", "Abiertos esta semana"),
        ["thisWeekHelp"] = L.T("comptent aussi pour les trésors hebdo de la semaine {0}", "also count for the weekly treasures of week {0}", "cuentan también para los tesoros semanales de la semana {0}"),
        ["estimate"] = L.T("Ou estimer à partir de tes parties", "Or estimate from your matches", "O estimar a partir de tus partidas"),
        ["estimateHelp"] = L.T("Nombre de parties Battle Royale de la saison, dans Fortnite : Carrière → Statistiques.", "Number of Battle Royale matches this season, in Fortnite: Career → Stats.", "Número de partidas de Battle Royale de la temporada, en Fortnite: Carrera → Estadísticas."),
        ["career"] = L.T("Parties jouées", "Matches played", "Partidas jugadas"),
        ["compute"] = L.T("Calculer", "Compute", "Calcular"),
        ["add"] = L.T("Ajouter {0} coffres", "Add {0} chests", "Añadir {0} cofres"),
        ["estimateTooFew"] = L.T("Il faut au moins {0} parties comptées pour une moyenne fiable.", "At least {0} counted matches are needed for a reliable average.", "Hacen falta al menos {0} partidas contadas para una media fiable."),
        ["estimateNothing"] = L.T("Rien à ajouter : tes parties comptées couvrent déjà ce nombre.", "Nothing to add: your counted matches already cover that number.", "Nada que añadir: tus partidas contadas ya cubren ese número."),
        ["estimateText"] = L.T("({0} − {1} ya contadas) × {2} cofres de media = {3} cofres (sustituye la estimación anterior)",
            "({0} − {1} already counted) × {2} chests on average = {3} chests (replaces the previous estimate)",
            "({0} − {1} ya contadas) × {2} cofres de media = {3} cofres (sustituye la estimación anterior)"),
        ["dataFolder"] = L.T("Ouvrir le dossier des données", "Open the data folder", "Abrir la carpeta de datos"),
        ["errorLog"] = L.T("Ouvrir le journal d'erreurs", "Open the error log", "Abrir el registro de errores"),
        ["issue"] = L.T("Signaler un problème (GitHub)", "Report a problem (GitHub)", "Informar de un problema (GitHub)"),
        ["project"] = L.T("Page du projet (GitHub)", "Project page (GitHub)", "Página del proyecto (GitHub)"),
        ["helpText"] = L.T("Le compteur lit les replays que Fortnite enregistre et compte tes coffres quelques secondes après chaque partie (Battle Royale de la saison seulement). Laisse-le ouvert pendant que tu joues : tu peux réduire la fenêtre, il continue de compter.",
            "The counter reads the replays Fortnite saves and counts your chests a few seconds after each match (the season's Battle Royale only). Keep it open while you play: you can minimize the window, it keeps counting.",
            "El contador lee las repeticiones que guarda Fortnite y cuenta tus cofres unos segundos después de cada partida (solo el Battle Royale de la temporada). Déjalo abierto mientras juegas: puedes minimizar la ventana, sigue contando."),
        ["uninstall"] = L.T("Desinstalar OpenChestForToken By denisaurio", "Uninstall OpenChestForToken By denisaurio", "Desinstalar OpenChestForToken By denisaurio"),
        ["keepData"] = L.T("Garder mon historique et mes réglages", "Keep my history and settings", "Conservar mi historial y mis ajustes"),
        ["deleteData"] = L.T("Tout supprimer", "Delete everything", "Borrarlo todo"),
        ["uninstallConfirm"] = L.T("¿Desinstalar ahora? La aplicación se cierra y se borra OpenChestForToken By denisaurio.exe.",
            "Uninstall now? The app closes and OpenChestForToken By denisaurio.exe is deleted.",
            "¿Desinstalar ahora? La aplicación se cierra y se borra OpenChestForToken By denisaurio.exe."),
        ["quit"] = L.T("Quitter le compteur", "Quit the counter", "Salir del contador"),
        ["quitConfirm"] = L.T("Arrêter le compteur ? Les parties jouées ensuite ne seront comptées qu'à sa prochaine ouverture.", "Stop the counter? Matches played afterwards are only counted when it is opened again.", "¿Detener el contador? Las partidas jugadas después solo se cuentan cuando se vuelva a abrir."),
        ["closed"] = L.T("Le compteur est arrêté. Tu peux fermer cette fenêtre.", "The counter is stopped. You can close this window.", "El contador está detenido. Puedes cerrar esta ventana."),
        ["offline"] = L.T("La aplicación no responde (¿cerrada?). Vuelve a abrir OpenChestForToken By denisaurio.exe.",
            "The app does not answer (closed?). Start OpenChestForToken By denisaurio.exe again.",
            "La aplicación no responde (¿cerrada?). Vuelve a abrir OpenChestForToken By denisaurio.exe."),
        ["footer"] = L.T("Fermer cette fenêtre ne coupe pas le compteur.", "Closing this window does not stop the counter.", "Cerrar esta ventana no detiene el contador."),

        // ---- Custom edition ------------------------------------------------------------------------------
        ["map"] = L.T("Mapa", "Map", "Mapa"),
        ["waifu"] = L.T("Compañeras", "Companions", "Compañeras"),
        ["tutorial"] = L.T("Tutorial", "Tutorial", "Tutorial"),
        ["quickTitle"] = L.T("Cálculo aproximado", "Quick estimate", "Cálculo aproximado"),
        ["quickHelp"] = L.T("Supón que solo abres cofres durante el tiempo indicado. Es una estimación, no un dato del juego.",
            "Assume you only open chests for the time given. An estimate, not game data.",
            "Supón que solo abres cofres durante el tiempo indicado. Es una estimación, no un dato del juego."),
        ["qMatches"] = L.T("Partidas", "Matches", "Partidas"),
        ["qSquad"] = L.T("Jugadores", "Players", "Jugadores"),
        ["qMinutes"] = L.T("Minutos abriendo cofres", "Minutes looting", "Minutos abriendo cofres"),
        ["qSeconds"] = L.T("Segundos por cofre", "Seconds per chest", "Segundos por cofre"),
        ["qCompute"] = L.T("Calcular", "Calculate", "Calcular"),
        ["qAdd"] = L.T("Añadir al total", "Add to total", "Añadir al total"),
        ["qAdded"] = L.T("Añadido. Puedes quitarlo con el lápiz del total.", "Added. You can remove it with the pencil of the total.", "Añadido. Puedes quitarlo con el lápiz del total."),

        ["mapTitle"] = L.T("Mapa real de Fortnite", "Real Fortnite map", "Mapa real de Fortnite"),
        ["mapHelp"] = L.T("Mapa real de Battle Royale con pines basados en Fortnite.GG. Arrastra un pin para moverlo, cambia su nombre o sus números, añade o borra pines y guarda. Fortnite.GG no es afiliado a esta aplicación.",
            "Real Battle Royale map with pins based on Fortnite.GG. Drag a pin to move it, rename it or change its numbers, add or delete pins, and save. Fortnite.GG is not affiliated with this app.",
            "Mapa real de Battle Royale con pines basados en Fortnite.GG. Arrastra un pin para moverlo, cambia su nombre o sus números, añade o borra pines y guarda. Fortnite.GG no es afiliado a esta aplicación."),
        ["mapTotals"] = L.T("Pines: {0} cofres · {1} bóvedas", "Pins: {0} chests · {1} vaults", "Pines: {0} cofres · {1} bóvedas"),
        ["mapDrag"] = L.T("Arrastra los pines sobre el mapa", "Drag the pins on the map", "Arrastra los pines sobre el mapa"),
        ["poiName"] = L.T("Nombre", "Name", "Nombre"),
        ["mapChests"] = L.T("cofres", "chests", "cofres"),
        ["mapVaults"] = L.T("bóvedas", "vaults", "bóvedas"),
        ["mapRisk"] = L.T("Riesgo (1-5)", "Risk (1-5)", "Riesgo (1-5)"),
        ["mapAdd"] = L.T("Añadir pin", "Add pin", "Añadir pin"),
        ["mapDelete"] = L.T("Borrar", "Delete", "Borrar"),
        ["mapSave"] = L.T("Guardar mapa", "Save map", "Guardar mapa"),
        ["mapSaved"] = L.T("Mapa guardado", "Map saved", "Mapa guardado"),
        ["mapOpen"] = L.T("Ver mapa completo", "Ver mapa completo", "Ver mapa completo"),
        ["mapDownload"] = L.T("Descargar mapa con mis pines", "Descargar mapa con mis pines", "Descargar mapa con mis pines"),
        ["mapZoomIn"] = L.T("Acercar", "Acercar", "Acercar"),
        ["mapZoomOut"] = L.T("Alejar", "Alejar", "Alejar"),
        ["mapReset"] = L.T("Ver mapa completo", "Ver mapa completo", "Ver mapa completo"),
        ["mood"] = L.T("¿Con qué espíritu caes?", "What mood are you dropping with?", "¿Con qué espíritu caes?"),
        ["moodHelp"] = L.T("El asistente elige la zona según tu ánimo y dibuja una ruta corta.",
            "The assistant picks an area for your mood and draws a short route.",
            "El asistente elige la zona según tu ánimo y dibuja una ruta corta."),
        ["recommend"] = L.T("Cae aquí", "Drop here", "Cae aquí"),
        ["route"] = L.T("Ruta sugerida", "Suggested route", "Ruta sugerida"),
        ["have"] = L.T("Tengo", "Have", "Tengo"),
        ["want"] = L.T("Quiero", "Want", "Quiero"),
        ["rewardsTitle"] = L.T("Recompensas", "Rewards", "Recompensas"),
        ["rewardHelp"] = L.T("Marca lo que ya tienes y lo que quieres conseguir. Se guarda en tu perfil.",
            "Tick what you already have and what you want. Saved in your profile.",
            "Marca lo que ya tienes y lo que quieres conseguir. Se guarda en tu perfil."),
        ["rewardNone"] = L.T("Aún no hay recompensas publicadas.", "No rewards published yet.", "Aún no hay recompensas publicadas."),

        ["charTitle"] = L.T("Elige tu compañera", "Choose your companion", "Elige tu compañera"),
        ["charHelp"] = L.T("Seis compañeras onichan: Bocchi, Ryo, Nijika, Kasane Teto, Kita Ikuyo y Kanon Shibuya, con arte cuadrado recortado y una voz distinta cada una.",
            "Six kawaii companions: Bocchi, Ryo, Nijika, Kasane Teto, Kita Ikuyo and Kanon Shibuya, with square cut-out art and a different voice each.",
            "Seis compañeras onichan: Bocchi, Ryo, Nijika, Kasane Teto, Kita Ikuyo y Kanon Shibuya, con arte cuadrado recortado y una voz distinta cada una."),
        ["voice"] = L.T("Voz al abrir cofres", "Voice on chest opening", "Voz al abrir cofres"),
        ["voiceHelp"] = L.T("Cada compañera tiene su propio clip MP3 generado con fish.audio e incluido en el ejecutable: Bocchi, Ryo y Nijika usan clones propios; Kasane Teto, Kita y Kanon, voces públicas de la biblioteca. No hace falta clave de API ni conexión. Si el navegador no puede reproducirlo, se usa la síntesis de voz de Windows con el tono, ritmo y volumen del personaje.",
            "Cada compañera tiene su propio clip MP3 generado con fish.audio e incluido en el ejecutable: Bocchi, Ryo y Nijika usan clones propios; Kasane Teto, Kita y Kanon, voces públicas de la biblioteca. No hace falta clave de API ni conexión. Si el navegador no puede reproducirlo, se usa la síntesis de voz de Windows con el tono, ritmo y volumen del personaje.",
            "Cada compañera tiene su propio clip MP3 generado con fish.audio e incluido en el ejecutable: Bocchi, Ryo y Nijika usan clones propios; Kasane Teto, Kita y Kanon, voces públicas de la biblioteca. No hace falta clave de API ni conexión. Si el navegador no puede reproducirlo, se usa la síntesis de voz de Windows con el tono, ritmo y volumen del personaje."),
        ["voiceReady"] = L.T("Voz incluida ♪", "Voz incluida ♪", "Voz incluida ♪"),
        ["overlayChar"] = L.T("Compañera en el overlay", "Companion on the overlay", "Compañera en el overlay"),
        ["overlayCharHelp"] = L.T("Muestra la imagen recortada de la compañera junto a los contadores, en pantalla y en OBS.",
            "Muestra la imagen recortada de la compañera junto a los contadores, en pantalla y en OBS.",
            "Muestra la imagen recortada de la compañera junto a los contadores, en pantalla y en OBS."),
        ["cheerTest"] = L.T("Probar animación y voz", "Test animation and voice", "Probar animación y voz"),

        ["tutTitle"] = L.T("Tutorial animado", "Animated tutorial", "Tutorial animado"),
        ["tutHelp"] = L.T("Seis pasos para usar el contador. Puedes escucharlos con la voz de tu compañera.",
            "Six steps to use the counter. You can listen with your companion's voice.",
            "Seis pasos para usar el contador. Puedes escucharlos con la voz de tu compañera."),
        ["tutNext"] = L.T("Siguiente", "Next", "Siguiente"),
        ["tutPrev"] = L.T("Anterior", "Previous", "Anterior"),
        ["tutAuto"] = L.T("Reproducir solo", "Auto play", "Reproducir solo"),
        ["tutPause"] = L.T("Pausar", "Pause", "Pausar"),
        ["tutResume"] = L.T("Continuar", "Resume", "Continuar"),
        ["tutStop"] = L.T("Parar", "Stop", "Parar"),
        ["tutDone"] = L.T("¡Tutorial completado! Ya sabes usar OpenChestForToken By denisaurio. Puedes volver a verlo cuando quieras.",
            "Tutorial complete! You now know how to use OpenChestForToken By denisaurio. You can watch it again any time.",
            "¡Tutorial completado! Ya sabes usar OpenChestForToken By denisaurio. Puedes volver a verlo cuando quieras."),
        ["tutRestart"] = L.T("Ver de nuevo", "Watch again", "Ver de nuevo"),
        ["t1h"] = L.T("1. Activa las repeticiones", "1. Turn on replays", "1. Activa las repeticiones"),
        ["t1b"] = L.T("En Fortnite: Ajustes → Juego → Repeticiones → Grabar repeticiones. Sin esto no hay cofres que contar.",
            "In Fortnite: Settings → Game → Replays → Record Replays. Without this there is nothing to count.",
            "En Fortnite: Ajustes → Juego → Repeticiones → Grabar repeticiones. Sin esto no hay cofres que contar."),
        ["t2h"] = L.T("2. Deja el contador abierto", "2. Keep the counter open", "2. Deja el contador abierto"),
        ["t2b"] = L.T("Abre OpenChestForToken By denisaurio.exe antes de jugar. Puedes minimizarlo: sigue contando cada partida al terminar. Nada se abre solo sin tu confirmación.",
            "Open OpenChestForToken By denisaurio.exe before playing. You can minimize it: it still counts every match after it ends. Nothing starts by itself without your confirmation.",
            "Abre OpenChestForToken By denisaurio.exe antes de jugar. Puedes minimizarlo: sigue contando cada partida al terminar. Nada se abre solo sin tu confirmación."),
        ["t3h"] = L.T("3. Mira tus números", "3. Read your numbers", "3. Mira tus números"),
        ["t3b"] = L.T("En Inicio ves el total, la sesión, la última partida y la media. El lápiz añade cofres antiguos o una estimación.",
            "Home shows the total, session, last match and average. The pencil adds older chests or an estimate.",
            "En Inicio ves el total, la sesión, la última partida y la media. El lápiz añade cofres antiguos o una estimación."),
        ["t4h"] = L.T("4. Elige compañera", "4. Pick a companion", "4. Elige compañera"),
        ["t4b"] = L.T("En Compañeras eliges entre Bocchi, Ryo, Nijika, Kasane Teto, Kita Ikuyo y Kanon Shibuya. Cada cofre abre una reacción con su voz.",
            "In Companions pick Bocchi, Ryo, Nijika, Kasane Teto, Kita Ikuyo or Kanon Shibuya. Every chest triggers a reaction with its voice.",
            "En Compañeras eliges entre Bocchi, Ryo, Nijika, Kasane Teto, Kita Ikuyo y Kanon Shibuya. Cada cofre abre una reacción con su voz."),
        ["t5h"] = L.T("5. Mapa y recompensas", "5. Map and rewards", "5. Mapa y recompensas"),
        ["t5b"] = L.T("En Mapa arrastra los pines del mapa real, añade los tuyos y guarda. Marca «tengo» y «quiero» en las recompensas, elige tu espíritu y el asistente te propone dónde caer y una ruta.",
            "On the real Map tab, drag pins, add your own and save. Tick 'have' and 'want' on rewards, choose your mood and the assistant suggests where to drop and a route.",
            "En Mapa arrastra los pines del mapa real, añade los tuyos y guarda. Marca «tengo» y «quiero» en las recompensas, elige tu espíritu y el asistente te propone dónde caer y una ruta."),
        ["t6h"] = L.T("6. Overlay y seguridad", "6. Overlay and safety", "6. Overlay y seguridad"),
        ["t6b"] = L.T("El overlay se ve sobre Fortnite en pantalla completa en ventana. Nada se abre solo: la opción «abrir con Fortnite» pide confirmación.",
            "The overlay shows over Fortnite in windowed fullscreen. Nothing starts by itself: 'open with Fortnite' asks for confirmation.",
            "El overlay se ve sobre Fortnite en pantalla completa en ventana. Nada se abre solo: la opción «abrir con Fortnite» pide confirmación."),

        ["safeLaunch"] = L.T("Abrir con Fortnite (confirmado)", "Open with Fortnite (confirmed)", "Abrir con Fortnite (confirmado)"),
        ["safeLaunchHelp"] = L.T("Desactivado por seguridad. Solo se activa si lo confirmas aquí. Así nada se abre «de la nada» al escribir.",
            "Off for safety. It only turns on if you confirm here, so nothing opens 'out of nowhere' while typing.",
            "Desactivado por seguridad. Solo se activa si lo confirmas aquí. Así nada se abre «de la nada» al escribir."),
        ["safeConfirm"] = L.T("¿Permitir que el contador se abra automáticamente con Fortnite? Podrás desactivarlo aquí mismo.",
            "Allow the counter to open automatically with Fortnite? You can turn it off here again.",
            "¿Permitir que el contador se abra automáticamente con Fortnite? Podrás desactivarlo aquí mismo."),
    };

    public static string Html(string token) => Template
        .Replace("__TOKEN__", token)
        .Replace("__APPNAME__", AppInfo.AppName)
        .Replace("__FONT__", ReportWriter.FontFaceCss)
        .Replace("__PENCIL__", ReportWriter.PencilIcon);

    private const string Template = """
        <!doctype html><html><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
        <title>__APPNAME__</title>
        <style>__FONT__
        :root{--bg:#0f1b24;--ink:#efe2c4;--muted:#b8b0a0;--title:#f0c057;--card:#f2e6c9;--cink:#2a1c0f;--cmuted:#6b5a44;--line:#d8c59c;--track:#e4d3ad;--gold:#c9a24f;--team:#1f7f7a;--warn:#a3361f}
        @media (prefers-color-scheme:light){:root{--bg:#efe4c9;--ink:#2a1c0f;--muted:#6b5a44;--title:#7a4a1e;--card:#fffaf0;--line:#e2d2ae;--track:#efe2c4}}
        *{box-sizing:border-box}
        body{margin:0;background:var(--bg);color:var(--ink);font:15px/1.5 "Segoe UI",system-ui,sans-serif}
        main{max-width:1080px;margin:0 auto;padding:24px 16px 40px;display:flex;flex-direction:column;gap:20px}
        .pirate{font-family:"Pirata One","Segoe UI",serif;font-weight:400}
        .num{font-family:Bahnschrift,"Segoe UI",sans-serif;font-stretch:75%;font-variant-numeric:tabular-nums}
        #app{display:flex;flex-direction:column;gap:20px}
        #hdr{display:flex;flex-direction:column;gap:16px}
        #view{display:flex;flex-direction:column;gap:20px}
        #view:empty{display:none}
        #rep{width:100%;min-height:400px;border:0;display:block;background:transparent;overflow:hidden}
        .who{display:flex;align-items:center;gap:10px;flex-wrap:wrap}
        .who select{min-height:32px;padding:2px 8px;font-size:14px;border-color:var(--gold);background:transparent;color:var(--ink)}
        .who select option{color:#2a1c0f;background:#fffaf0}
        header{display:flex;flex-wrap:wrap;align-items:center;justify-content:space-between;gap:12px;border-bottom:2px solid var(--gold);padding-bottom:14px}
        .brand{display:flex;align-items:center;gap:12px}
        h1{margin:0;font-size:38px;line-height:1;color:var(--title)}
        .who{color:var(--muted);font-size:14px}
        .pill{display:inline-flex;align-items:center;gap:8px;padding:6px 12px;border-radius:999px;background:var(--card);color:var(--cink);font-weight:600;font-size:14px}
        .pill i{width:10px;height:10px;border-radius:50%;background:#3a9a5b}
        .pill.live i{background:#ff3b30}.pill.busy i{background:#e0a526}.pill.warn i{background:#c8412f}
        nav{display:flex;gap:6px;flex-wrap:wrap}
        nav button{min-height:44px;padding:8px 18px;border-radius:8px;border:1px solid var(--gold);background:transparent;color:var(--ink);font:600 15px "Segoe UI",system-ui,sans-serif;cursor:pointer}
        nav button.on{background:var(--gold);color:var(--cink)}
        h2{margin:0 0 10px;font-size:24px;color:var(--title)}
        .tiles{display:grid;grid-template-columns:repeat(auto-fit,minmax(170px,1fr));gap:12px}
        .tile{background:var(--card);color:var(--cink);border:1px solid var(--line);border-radius:8px;padding:14px 16px}
        .tile .v{font-size:36px;font-weight:700;line-height:1.1}
        .tile .l{font-size:13px;color:var(--cmuted)}
        .tile.hero{position:relative;background:#7a4a1e;color:#fbecc4;border:2px solid #e7b440}
        .editbtn{position:absolute;top:10px;right:10px;width:36px;height:36px;padding:0;border-radius:8px;border:1px solid #e7b440;background:transparent;color:#ffd36a;cursor:pointer;display:grid;place-items:center}
        .editbtn:hover{background:rgba(231,180,64,.18)}.editbtn:focus-visible{outline:3px solid #ffd36a;outline-offset:2px}
        dialog{width:min(560px,calc(100% - 32px));padding:20px 22px;border:2px solid var(--gold);border-radius:10px;background:var(--card);color:var(--cink)}
        dialog::backdrop{background:rgba(5,10,14,.6)}
        .dhead{display:flex;align-items:center;justify-content:space-between;gap:12px;margin-bottom:6px}
        .dhead h2{margin:0;color:#7a4a1e}
        .dclose{width:40px;height:40px;border-radius:8px;border:1px solid var(--line);background:transparent;color:var(--cink);font-size:22px;line-height:1;cursor:pointer}
        dialog#mapLightbox{width:100vw;max-width:100vw;height:100vh;max-height:100vh;margin:0;padding:0;border:0;border-radius:0;background:#0f1b24;color:#efe2c4;overflow:hidden}
        dialog#mapLightbox::backdrop{background:rgba(5,10,14,.92)}
        #mapLightbox .lbbar{position:absolute;top:0;left:0;right:0;z-index:3;display:flex;gap:8px;align-items:center;flex-wrap:wrap;padding:10px 14px;background:rgba(5,10,14,.85);color:#efe2c4}
        #mapLightbox .lbbar b{font-size:18px;color:#f0c057;margin-right:auto}
        #mapLightbox .lbbar .b{background:#f2e6c9;color:#2a1c0f;border-color:#c9a24f}
        #mapLightbox .lbbar .b.main{background:#c9a24f;color:#2a1c0f}
        #mapLightbox .lbhint{position:absolute;left:14px;bottom:12px;z-index:3;padding:4px 10px;border-radius:8px;background:rgba(5,10,14,.78);font-size:12px;color:#efe2c4}
        #mapLightbox .lbstage{position:absolute;inset:56px 0 0;display:grid;place-items:center;overflow:hidden;touch-action:none;cursor:grab}
        #mapLightbox .lbstage.drag{cursor:grabbing}
        #mapLightbox canvas{max-width:none;max-height:none;transform-origin:center center;user-select:none;box-shadow:0 10px 40px rgba(0,0,0,.6)}
        .tile.hero .v{font-size:54px;color:#ffd36a}.tile.hero .l{color:#fbecc4}
        .card{background:var(--card);color:var(--cink);border:1px solid var(--line);border-radius:8px;padding:16px}
        .row{display:flex;align-items:center;justify-content:space-between;gap:16px;padding:12px 0;border-bottom:1px solid var(--line)}
        .row:last-child{border-bottom:none}
        .row .t{font-weight:600}.row .h{font-size:13px;color:var(--cmuted);margin-top:2px}
        .actions{display:flex;flex-wrap:wrap;gap:8px}
        button.b{min-height:40px;padding:8px 16px;border-radius:8px;border:1px solid var(--gold);background:var(--card);color:var(--cink);font:600 14px "Segoe UI",system-ui,sans-serif;cursor:pointer}
        button.b:hover{background:var(--track)}
        button.b.main{background:#7a4a1e;color:#fbecc4;border-color:#e7b440}
        button.b.danger{border-color:var(--warn);color:var(--warn)}
        select,input[type=text],input[type=number]{min-height:40px;padding:6px 10px;border-radius:6px;border:1px solid var(--line);background:#fffaf0;color:var(--cink);font:15px "Segoe UI",system-ui,sans-serif}
        input[type=text]{width:min(520px,100%)}
        .switch{position:relative;display:inline-block;width:52px;height:30px;flex:none;vertical-align:middle}
        .switch input{opacity:0;width:100%;height:100%;margin:0;cursor:pointer;position:absolute;z-index:1}
        .switch span{position:absolute;inset:0;border-radius:15px;background:#c9bc9c;transition:background .15s}
        .switch span:after{content:"";position:absolute;top:3px;left:3px;width:24px;height:24px;border-radius:50%;background:#fff;transition:transform .15s}
        .switch input:checked+span{background:var(--team)}.switch input:checked+span:after{transform:translateX(22px)}
        .switch input:focus-visible+span{outline:3px solid var(--gold)}
        .badge{display:inline-block;margin-left:6px;padding:1px 8px;border-radius:999px;background:#f6d8c9;color:var(--warn);font-size:12px;font-weight:700;vertical-align:1px;cursor:help}
        .log{font:13px/1.55 Consolas,"Cascadia Mono",monospace;max-height:260px;overflow:auto;white-space:pre-wrap}
        .log .err{color:#b3261e}.log .warn{color:#9a5b00}.log .ok{color:#1d7a3c}.log .info{color:#1f6f8b}.log .tre{color:#6c3fb5}.log .mut{color:var(--cmuted)}
        .bar{height:8px;background:var(--line);border-radius:4px;overflow:hidden;margin-top:8px}.bar i{display:block;height:100%;background:#b9821c}
        .path{font:13px Consolas,monospace;word-break:break-all;background:var(--track);padding:6px 8px;border-radius:6px;display:block;margin:6px 0}
        .note{font-size:13px;color:var(--muted)}
        .hidden{display:none!important}
        footer{display:flex;justify-content:space-between;align-items:center;gap:12px;flex-wrap:wrap;border-top:1px dashed var(--gold);padding-top:12px;color:var(--muted);font-size:13px}
        .estimate{margin-top:8px;font-weight:600}
        .mtotal{font-weight:600;margin-bottom:6px}
        .mweek{display:flex;align-items:center;gap:8px;margin-top:8px;cursor:pointer}
        .mweek b{white-space:nowrap}
        .mweek span{color:var(--cmuted);font-size:13px}
        .mhist{list-style:none;margin:10px 0 0;padding:0;max-height:190px;overflow:auto}
        .mhist li{display:flex;align-items:center;gap:12px;padding:5px 2px;border-top:1px solid var(--line)}
        .mhist b{min-width:70px;text-align:right}
        .mhist span{flex:1;color:var(--cmuted);font-size:13px}
        .mhist .mx{border:0;background:none;color:var(--cmuted);font-size:18px;line-height:1;cursor:pointer;padding:2px 7px;border-radius:4px}
        .mhist .mx:hover{color:var(--warn);background:rgba(163,54,31,.1)}
        .notice{position:relative;display:flex;gap:12px;align-items:flex-start;border-left:6px solid var(--gold)}
        .notice.warning{border-left-color:#c8412f;background:#fbe9d0}
        .notice .ni{flex:none;width:24px;height:24px;border-radius:50%;display:grid;place-items:center;font:700 14px "Segoe UI",system-ui,sans-serif;background:var(--gold);color:#fff;margin-top:1px}
        .notice.warning .ni{background:#c8412f}
        .notice .nb{flex:1;min-width:0}.notice .nt{font-weight:700;margin-bottom:2px}.notice .nx{white-space:pre-line}
        .notice .actions{margin-top:10px}
        .notice .nclose{flex:none;width:32px;height:32px;margin:-6px -8px 0 0;border:0;border-radius:6px;background:transparent;color:var(--cmuted);font-size:20px;line-height:1;cursor:pointer}
        .notice .nclose:hover{background:rgba(0,0,0,.06);color:var(--cink)}
        /* Custom edition: companions, schematic map, tutorial and quick estimate. */
        .wavatar{position:relative;width:76px;height:86px;flex:none;display:inline-block;animation:wb 2.6s ease-in-out infinite;filter:drop-shadow(0 3px 5px rgba(0,0,0,.35))}
        .wavatar svg{width:100%;height:100%;overflow:visible}
        .wavatar.mini{width:58px;height:66px}
        .wavatar .spark{opacity:0}
        .wavatar.cheer{animation:wc .35s ease-in-out 5}
        .wavatar.cheer .spark{opacity:1;animation:ws .45s linear infinite}
        @keyframes wb{0%,100%{transform:translateY(0) rotate(-2deg)}50%{transform:translateY(-4px) rotate(2deg)} }
        @keyframes wc{0%,100%{transform:translateY(0) scale(1)}50%{transform:translateY(-12px) scale(1.1)} }
        @keyframes ws{0%{transform:scale(.6);opacity:1}100%{transform:scale(1.5);opacity:0} }
        .quickgrid{display:grid;grid-template-columns:repeat(auto-fit,minmax(130px,1fr));gap:10px;align-items:end}
        .quickgrid label{display:flex;flex-direction:column;gap:4px;font-size:13px;color:var(--cmuted);font-weight:600}
        .quickgrid input{min-width:0}
        .quickline{margin-top:10px;font-weight:700;color:var(--cink)}
        .maparea{position:relative;width:100%;aspect-ratio:1550/909;border:1px solid var(--line);border-radius:12px;overflow:hidden;background-color:#1b2b38;background-image:url('/asset/fortnite-map.png?t=__TOKEN__');background-size:contain;background-position:center;background-repeat:no-repeat;touch-action:none;cursor:zoom-in}
        .maparea .route{position:absolute;inset:0;width:100%;height:100%;pointer-events:none;z-index:1}
        .poi{position:absolute;transform:translate(-50%,-100%);z-index:2;display:flex;flex-direction:column;align-items:center;gap:0;padding:0;border:0;background:none;color:#3a2430;font:700 11px "Segoe UI",system-ui,sans-serif;cursor:grab;white-space:nowrap;touch-action:none}
        .poi img{width:30px;height:30px;object-fit:contain;filter:drop-shadow(0 2px 3px rgba(0,0,0,.45));pointer-events:none}
        .poi span{padding:1px 6px;border-radius:999px;border:1px solid var(--poi,#c9a24f);background:#fffaf0;color:#2a1c0f;font-size:11px;line-height:1.3;pointer-events:none}
        .poi.best span{border-color:#ffd36a;background:#7a4a1e;color:#ffd36a;box-shadow:0 0 0 3px rgba(255,211,106,.25)}
        .poi.sel span{outline:3px solid #1f7f7a;outline-offset:2px}
        .poi:active{cursor:grabbing}
        .mapgrid{display:grid;grid-template-columns:minmax(0,1.15fr) minmax(280px,.85fr);gap:16px}
        @media (max-width:820px){.mapgrid{grid-template-columns:1fr}}
        .poilist{max-height:360px;overflow:auto}
        .poirow{border-top:1px solid var(--line);padding:8px 0}
        .poirow:first-child{border-top:0}
        .poirow .fields{display:grid;grid-template-columns:1.6fr repeat(5,.7fr) auto;gap:6px;align-items:end}
        @media (max-width:640px){.poirow .fields{grid-template-columns:1fr 1fr}}
        .poirow input[type=number]{min-width:0;width:100%;padding:6px}
        .poirow input.pn{width:100%}
        .poirow label{display:flex;flex-direction:column;gap:2px;font-size:11px;color:var(--cmuted);font-weight:700}
        .droptip{display:flex;gap:10px;align-items:center;flex-wrap:wrap}
        .routechip{display:inline-block;margin:4px 4px 0 0;padding:4px 10px;border-radius:999px;background:var(--track);color:var(--cink);font-weight:600;font-size:13px}
        .chargrid{display:grid;grid-template-columns:repeat(auto-fit,minmax(150px,1fr));gap:12px}
        .charcard{text-align:center;border:2px solid var(--line);border-radius:10px;padding:12px;cursor:pointer;background:#fffaf0;color:var(--cink)}
        .charcard.on{border-color:var(--gold);box-shadow:0 0 0 3px rgba(201,162,79,.25)}
        .charcard .wavatar{margin:0 auto 8px}
        .charcard .vtag{display:block;margin-top:4px;font-size:11px;font-weight:700;color:#a5365f}
        .rewardlist{display:grid;grid-template-columns:repeat(auto-fill,minmax(220px,1fr));gap:8px}
        .reward{display:flex;align-items:center;gap:8px;padding:8px 10px;border:1px solid var(--line);border-radius:12px;background:#fffaf0;color:var(--cink)}
        .reward img.rimg{width:48px;height:48px;flex:none;object-fit:contain;border-radius:10px;background:#fff0f6;border:1px solid #f8d2e4}
        .reward.want{border-color:#e2702f;box-shadow:inset 4px 0 0 #e2702f}
        .reward .rn{flex:1;min-width:0;font-size:13px;font-weight:600}
        .reward label{display:flex;align-items:center;gap:3px;font-size:11px;font-weight:700;color:var(--cmuted)}
        .reward input{width:18px;height:18px;accent-color:var(--team)}
        .tutwrap{display:grid;grid-template-columns:minmax(0,.9fr) minmax(0,1.1fr);gap:16px}
        @media (max-width:820px){.tutwrap{grid-template-columns:1fr}}
        .tutstage{position:relative;min-height:250px;border:2px solid var(--gold);border-radius:12px;overflow:hidden;background:radial-gradient(circle at 55% 30%,#2b4350,#0f1b24 70%);display:grid;place-items:center}
        .tutstage .floor{position:absolute;bottom:0;left:0;right:0;height:56px;background:linear-gradient(#7a4a1e,#3a2412);border-top:3px solid #e7b440}
        .tutstage .chest{position:absolute;bottom:46px;left:50%;width:90px;height:62px;transform:translateX(-50%);animation:tb 1.8s ease-in-out infinite}
        .tutstage .chest:before{content:"";position:absolute;inset:18px 0 0;border-radius:5px;background:#7a4a1e;border:3px solid #e7b440}
        .tutstage .chest:after{content:"";position:absolute;left:0;right:0;top:6px;height:20px;border-radius:14px 14px 0 0;background:#965d27;border:3px solid #e7b440}
        .tutstage .wavatar{position:absolute;bottom:48px;left:calc(50% + 62px);z-index:2}
        .tutstage.s2 .chest,.tutstage.s3 .chest{animation:to 1.4s ease-in-out infinite}
        .tutstage.s5 .wavatar{left:calc(50% - 120px)}
        .tutstage .hint{position:absolute;top:14px;left:14px;right:14px;text-align:center;color:#ffd36a;font-weight:700;font-size:13px;letter-spacing:.05em}
        @keyframes tb{0%,100%{transform:translateX(-50%) translateY(0)}50%{transform:translateX(-50%) translateY(-5px)} }
        @keyframes to{0%,100%{transform:translateX(-50%) rotate(-2deg)}50%{transform:translateX(-50%) rotate(2deg) translateY(-4px)} }
        .tutdots{display:flex;gap:6px;margin:12px 0}
        .tutdots button{width:12px;height:12px;padding:0;border:1px solid var(--gold);border-radius:50%;background:transparent;cursor:pointer}
        .tutdots button.on{background:var(--gold)}
        .tutdone{margin-top:10px;padding:10px 12px;border-radius:12px;background:#ffe4ef;color:#a5365f;font-weight:700}
        .tutbody h3{color:#7a4a1e;margin:0 0 8px}
        @media (max-width:640px){.row{flex-direction:column;align-items:flex-start}}
        /* The counter's own window: its title bar is drawn here (drag to move, double click to maximize). */
        .tbar{display:none}
        body.windowed{height:100vh;overflow:hidden}
        body.windowed .tbar{display:flex;justify-content:flex-end;position:fixed;top:0;left:0;right:0;height:34px;background:var(--bg);z-index:20;app-region:drag;user-select:none}
        body.windowed #scroll{position:absolute;top:34px;left:0;right:0;bottom:0;overflow:auto}
        body.windowed header{app-region:drag}
        body.windowed header select,body.windowed header button{app-region:no-drag}
        .wctl{display:flex;app-region:no-drag}
        .wctl button{width:46px;height:34px;padding:0;border:0;border-radius:0;background:transparent;color:var(--muted);display:grid;place-items:center;cursor:pointer;transition:background .12s,color .12s}
        .wctl button:hover{background:rgba(201,162,79,.18);color:var(--title)}
        .wctl button.x:hover{background:#b3261e;color:#fff}
        .wctl button:focus-visible{outline:2px solid var(--gold);outline-offset:-2px}
        .wctl svg{display:block}
        /* Scrollbars in the colors of the tool (no white bar on the side). */
        #scroll::-webkit-scrollbar,html::-webkit-scrollbar{width:12px}
        #scroll::-webkit-scrollbar-track,html::-webkit-scrollbar-track{background:var(--bg)}
        #scroll::-webkit-scrollbar-thumb,html::-webkit-scrollbar-thumb{background:rgba(201,162,79,.32);border-radius:6px;border:3px solid var(--bg)}
        #scroll::-webkit-scrollbar-thumb:hover,html::-webkit-scrollbar-thumb:hover{background:rgba(201,162,79,.6)}
        .log::-webkit-scrollbar{width:10px}
        .log::-webkit-scrollbar-track{background:transparent}
        .log::-webkit-scrollbar-thumb{background:var(--line);border-radius:5px;border:2px solid var(--card)}
        /* Kawaii / onichan edition: pastel palette, rounded cards and sparkles. */
        :root{--bg:#fff0f6;--ink:#5a3b52;--muted:#9a718c;--title:#e75480;--card:#fffafd;--cink:#5a3b52;--cmuted:#a07792;--line:#f6c9dd;--track:#ffe4ef;--gold:#ff85b3;--team:#7f6bd6;--warn:#e75480}
        @media (prefers-color-scheme:light){:root{--bg:#fff0f6;--ink:#5a3b52;--muted:#9a718c;--title:#e75480;--card:#fffafd;--line:#f6c9dd;--track:#ffe4ef}}
        body{background:radial-gradient(circle at 12% 8%,#ffe3f1 0,transparent 28%),radial-gradient(circle at 88% 12%,#e6e0ff 0,transparent 26%),var(--bg)}
        body:before{content:"✦　♡　✦　·　✦　♡　✦";position:fixed;left:0;right:0;top:0;z-index:0;pointer-events:none;text-align:center;color:rgba(231,84,128,.16);font-size:22px;letter-spacing:18px}
        header,.card,.tile,.notice,.charcard,.reward,.tutstage,#app{position:relative;z-index:1}
        header,.card,.tile,.notice,.charcard,.reward{border-radius:18px!important;box-shadow:0 8px 24px rgba(231,84,128,.13)}
        header{border:2px solid #ffd0e3}
        .card,.tile,.charcard,.reward{border-color:#f8d2e4}
        h1,h2,h3,.pirate{color:var(--title)!important}
        .b,.button,button.b{border-radius:999px!important;box-shadow:0 3px 0 rgba(231,84,128,.28)}
        .b.main{background:linear-gradient(180deg,#ff9ec4,#e75480)!important;color:#fff!important;border-color:#e75480!important}
        .brand img.logo{width:48px;height:48px;object-fit:contain;border-radius:14px;box-shadow:0 3px 10px rgba(231,84,128,.3);margin-right:10px}
        .pill{border-radius:999px;border:1px solid #ffd0e3}
        .wavatar{position:relative;width:92px;height:104px;flex:none;display:grid;place-items:center;animation:wb 2.6s ease-in-out infinite;filter:drop-shadow(0 4px 8px rgba(231,84,128,.35))}
        .wavatar img{width:100%;height:100%;object-fit:contain;object-position:center bottom;background:none;border-radius:0;box-shadow:none;filter:drop-shadow(0 4px 8px var(--glow))}
        .wavatar.mini{width:66px;height:74px}
        .wfallback{font-size:42px;color:var(--accent)}
        .wspark{position:absolute;top:-2px;right:-2px;color:var(--accent);opacity:0;font-size:18px}
        .wavatar.cheer{animation:wc .35s ease-in-out 5}
        .wavatar.cheer .wspark{opacity:1;animation:ws .45s linear infinite}
        .charcard.on{border-color:var(--title)!important;box-shadow:0 0 0 4px rgba(231,84,128,.2),0 8px 24px rgba(231,84,128,.16)!important}
        .reward.want{border-color:var(--title)!important;box-shadow:inset 4px 0 0 var(--title)}
        .maparea{border-color:#f6c9dd;border-radius:18px;box-shadow:0 8px 24px rgba(231,84,128,.16)}
        .poi span{background:#fff;border-color:var(--title);color:#a5365f}
        .poi.best span{background:var(--title);color:#fff}
        .sqplayers{display:flex;flex-wrap:wrap;gap:4px;margin-top:4px}
        .sqplayers span{padding:2px 7px;border-radius:999px;background:#ffe4ef;color:#a5365f;font-size:11px;font-weight:700}
        .tutstage{background:radial-gradient(circle at 55% 30%,#ffe3f1,#f3e6ff 70%);border-color:var(--title)}
        .tutstage .hint,.tutbody h3{color:#a5365f!important}
        </style></head><body><div class="tbar"><div class="wctl">
          <button type="button" id="wmin"><svg width="10" height="10" viewBox="0 0 10 10" aria-hidden="true"><path d="M0 5.5h10" stroke="currentColor" stroke-width="1.1"/></svg></button>
          <button type="button" id="wmax"><svg width="10" height="10" viewBox="0 0 10 10" aria-hidden="true"><rect id="wmaxicon" x=".55" y=".55" width="8.9" height="8.9" fill="none" stroke="currentColor" stroke-width="1.1"/><path id="wresicon" d="M2.5 2.5V.55h6.95v6.95H7.5M.55 2.5h6.95v6.95H.55z" fill="none" stroke="currentColor" stroke-width="1.1" style="display:none"/></svg></button>
          <button type="button" id="wclose" class="x"><svg width="10" height="10" viewBox="0 0 10 10" aria-hidden="true"><path d="M.5.5l9 9M9.5.5l-9 9" stroke="currentColor" stroke-width="1.2"/></svg></button>
        </div></div><div id="scroll"><main><div id="app"><p class="note">…</p></div><section id="activityPane" class="hidden"><h2 class="pirate"></h2><div class="card log"></div></section><section id="reportPane" class="hidden"><iframe id="rep" title="Report" scrolling="no"></iframe></section><div id="foot"></div></main></div>
        <dialog id="dlg" aria-labelledby="dlgT"><div class="dhead"><h2 class="pirate" id="dlgT"></h2><button type="button" class="dclose" id="dlgX">×</button></div><div id="dlgB"></div></dialog>
        <dialog id="mapLightbox" aria-labelledby="lbT"><div class="lbbar"><b class="pirate" id="lbT"></b><button type="button" class="b" id="lbIn" title="+">+</button><button type="button" class="b" id="lbOut" title="−">−</button><button type="button" class="b" id="lbReset"></button><button type="button" class="b main" id="lbDl"></button><button type="button" class="b" id="lbX" title="×">×</button></div><div class="lbstage" id="lbStage"><canvas id="lbCanvas" width="1550" height="909"></canvas></div><div class="lbhint" id="lbHint"></div></dialog>
        <script>
        const TOKEN='__TOKEN__';const TABS=['home','report','map','waifu','tutorial','overlay','settings','help'];
        let S=null,tab=(()=>{const h=location.hash.slice(1);if(TABS.includes(h))return h;try{return localStorage.getItem('cc-gui-tab')||'home'}catch(e){return 'home'}})(),estimate=null,stopped=false,copied=false,mapDraft=null,mapSavedAt=0,selectedPoi=-1,quick=null,quickDoneAt=0,tutStep=0,tutTimer=null,tutPlaying=false,tutPaused=false,tutDone=false,dragPoi=null,mapDragEndAt=0,mapZoomLevel=1,mapPanX=0,mapPanY=0,mapViewDrag=null,lastPulse=null;
        const $=s=>document.querySelector(s);
        // In the counter's own window (?w=1): the title bar of the page, its buttons sent to the window.
        const host=window.chrome&&window.chrome.webview;let maximized=false;
        if(host&&new URLSearchParams(location.search).get('w')==='1')document.body.classList.add('windowed');
        const scroller=()=>document.body.classList.contains('windowed')?document.getElementById('scroll'):document.scrollingElement;
        function winBtn(a){if(host)host.postMessage({win:a})}
        function winTitles(){if(!S)return;const T=S.txt;$('#wmin').title=T.wMin;$('#wmin').setAttribute('aria-label',T.wMin);const m=maximized?T.wRestore:T.wMax;$('#wmax').title=m;$('#wmax').setAttribute('aria-label',m);$('#wclose').title=T.wClose;$('#wclose').setAttribute('aria-label',T.wClose)}
        if(host)host.addEventListener('message',e=>{const d=e.data;if(d&&typeof d.maximized==='boolean'){maximized=d.maximized;$('#wmaxicon').style.display=maximized?'none':'';$('#wresicon').style.display=maximized?'':'none';winTitles()}});
        const esc=s=>String(s??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
        const fmt=(s,...a)=>a.reduce((r,v,i)=>r.replace('{'+i+'}',v),s);
        async function api(action,value){const r=await fetch('/api/action',{method:'POST',headers:{'X-Token':TOKEN,'Content-Type':'application/json'},body:JSON.stringify({action,value})});const j=await r.json();await refresh(true);return j.result}
        async function refresh(force){if(stopped)return;try{const r=await fetch('/api/state',{headers:{'X-Token':TOKEN}});S=await r.json();render(force)}catch(e){if(S){$('#app').innerHTML='<div class="card">'+esc(S.txt.offline)+'</div>';appHtml=null;$('#activityPane').classList.add('hidden')}}}
        function busy(){if(dragPoi)return true;const a=document.activeElement;return a&&a.closest&&a.closest('#view')&&/INPUT|SELECT|TEXTAREA/.test(a.tagName)}
        function busyHeader(){const a=document.activeElement;return a&&a.closest&&a.closest('#hdr')&&a.tagName==='SELECT'}
        function sw(id,on,act){return `<label class="switch"><input type="checkbox" id="${id}" ${on?'checked':''} onchange="api('${act}',this.checked)"><span></span></label>`}
        function row(title,help,control){return `<div class="row"><div><div class="t">${title}</div>${help?`<div class="h">${help}</div>`:''}</div><div>${control}</div></div>`}
        function sel(act,value,opts){return `<select onchange="api('${act}',this.value)">${opts.map(o=>`<option value="${esc(o[0])}" ${String(o[0])===String(value)?'selected':''}>${esc(o[1])}</option>`).join('')}</select>`}
        function stopVoice(){if(voiceAudio){try{voiceAudio.pause();voiceAudio.currentTime=0}catch(e){}voiceAudio=null}if('speechSynthesis' in window)speechSynthesis.cancel()}
        function setTab(t){if(t!=='tutorial')tutStop();stopVoice();tab=t;try{localStorage.setItem('cc-gui-tab',t)}catch(e){}render(true)}
        function tutStop(){if(tutTimer){clearInterval(tutTimer);tutTimer=null}tutPlaying=false;tutPaused=false;stopVoice()}
        function render(force){
          const T=S.txt;document.documentElement.lang=S.lang;
          // A chest was counted: the companion reacts in the interface and, if asked, speaks its own line.
          if(lastPulse!==null&&S.waifu&&S.waifu.pulse!==lastPulse){cheer();if(S.settings.waifuVoice)speak(S.waifu.line)}
          if(S.waifu)lastPulse=S.waifu.pulse;
          const head=`<header><div class="brand"><img class="logo" src="/asset/logo.png?t=${TOKEN}" alt="${esc(S.appName)}"><div><h1 class="pirate">${esc(S.appName)}</h1><div class="who">${S.profiles.length>1?`<select aria-label="${esc(T.profile)}" title="${esc(T.profile)}" onchange="api('profile',this.value)">${S.profiles.map(p=>`<option value="${esc(p.key)}" ${p.key===S.profileKey?'selected':''}>${esc(p.name)} (${esc(p.matches)})</option>`).join('')}</select>`:`<span>${esc(S.player||'')}</span>`}<span>v${esc(S.version)}</span></div></div></div><span class="pill ${S.status.kind}"><i></i>${esc(S.status.text)}</span></header>
          <nav>${TABS.map(t=>`<button class="${t===tab?'on':''}" onclick="setTab('${t}')">${esc(T[t])}</button>`).join('')}</nav>`;
          if(!force&&busyHeader())return;
          if(!force&&busy()){$('#hdr').innerHTML=head;appHtml=null;return}
          // A click in progress (button pressed, not released yet): rebuilding now would replace its button and the click
          // would be lost. The next refresh, 2 s later, catches up.
          if(!force&&pressedAt&&Date.now()-pressedAt<3000)return;
          let v='';
          if(tab==='home')v=home(T);else if(tab==='map')v=mapView(T);else if(tab==='waifu')v=waifuView(T);else if(tab==='tutorial')v=tutorial(T);else if(tab==='overlay')v=overlay(T);else if(tab==='settings')v=settings(T);else if(tab==='help')v=help(T);
          // Rebuilt only when something changed: the buttons stay the same elements between two refreshes.
          const app=`<div id="hdr">${head}</div>${notices(T)}<div id="view">${v}</div>`;
          if(force||app!==appHtml){$('#app').innerHTML=app;appHtml=app}
          // In the counter's own window the close button asks and stops it: no "quit" button needed.
          const foot=S.settings.windowed?`<footer><span>${esc(T.footerWindow)}</span></footer>`:`<footer><span>${esc(T.footer)}</span><button class="b danger" onclick="quit()">${esc(T.quit)}</button></footer>`;
          if(force||foot!==footHtml){$('#foot').innerHTML=foot;footHtml=foot}
          showActivity(T);showReport();winTitles();
        }
        // pressedAt: when the mouse button went down (0 once released). Forgotten after 3 s in case the release was
        // missed (outside the window), so the page never stops refreshing.
        let appHtml=null,footHtml=null,pressedAt=0;
        document.addEventListener('pointerdown',()=>{pressedAt=Date.now()},true);
        ['pointerup','pointercancel'].forEach(t=>document.addEventListener(t,()=>{pressedAt=0},true));
        let activityHtml=null;
        function showActivity(T){
          const pane=$('#activityPane');
          pane.classList.toggle('hidden',tab!=='home');
          if(tab!=='home')return;
          pane.querySelector('h2').textContent=T.activity;
          // Keep the scrolling element mounted while new log entries arrive.
          const log=pane.querySelector('.log');
          const html=S.activity.length?S.activity.map(l=>l.map(s=>`<span class="${s.c}">${esc(s.t)}</span>`).join('')).join('\n'):esc(T.noActivity);
          if(activityHtml===html)return;
          const top=log.scrollTop;
          log.innerHTML=html;
          log.scrollTop=top;
          activityHtml=html;
        }
        // The report, in the window: loaded once, then again only when the counter rewrote it (new match, setting...).
        let repStamp=null,repObs=null;
        // Height of the report's content (not of its frame: it shrinks again when a list is folded).
        function fitReport(){const f=$('#rep');try{const m=f.contentDocument.querySelector('main');f.style.height=Math.ceil(m.getBoundingClientRect().height)+'px'}catch(e){}}
        function showReport(){
          const pane=$('#reportPane'),f=$('#rep');pane.classList.toggle('hidden',tab!=='report');
          if(tab!=='report'||S.reportStamp===repStamp)return;
          const y=scroller().scrollTop;repStamp=S.reportStamp;
          f.onload=()=>{fitReport();scroller().scrollTop=y;try{if(repObs)repObs.disconnect();repObs=new ResizeObserver(fitReport);repObs.observe(f.contentDocument.querySelector('main'))}catch(e){}};
          f.src='/report?t='+TOKEN+'&v='+encodeURIComponent(repStamp);
        }
        // Messages of content.json (a known problem, a fix to install...): above every tab.
        function notices(T){return (S.notices||[]).map(n=>`<div class="card notice ${n.level==='warning'?'warning':''}" role="${n.level==='warning'?'alert':'status'}"><span class="ni" aria-hidden="true">${n.level==='warning'?'!':'i'}</span><div class="nb">${n.title?`<div class="nt">${esc(n.title)}</div>`:''}<div class="nx">${esc(n.text)}</div>${n.link?`<div class="actions"><button class="b ${n.level==='warning'?'main':''}" onclick="window.open('${esc(n.link)}','_blank')">${esc(T.moreInfo)}</button></div>`:''}</div>${n.level==='info'?`<button class="nclose" title="${esc(T.close)}" aria-label="${esc(T.close)}" onclick="api('dismissNotice','${esc(n.id)}')">×</button>`:''}</div>`).join('')}
        function home(T){
          let h='';
          if(S.autoClose)h+=`<div class="card notice warning"><b>${esc(S.status.text)}</b><br>${esc(T.autoCloseText)}<div class="actions" style="margin-top:10px"><button class="b main" onclick="api('keepOpen')">${esc(T.keepOpen)}</button></div></div>`;
          if(S.firstRun){const s=S.settings;h+=`<div class="card welcome"><h2 class="pirate" style="color:#7a4a1e">${esc(T.welcome)}</h2><p style="margin-top:0">${esc(T.welcomeText)}</p>
            <div class="t" style="font-weight:600;margin-top:14px">${esc(T.welcomeQuick)}</div>
            ${row(esc(T.language),'',sel('language',s.language,s.languages))}
            ${row(esc(T.inGame),esc(T.inGameHelp),sw('wov',S.overlay.show,'showOverlay'))}
            ${s.windowed?row(esc(T.tray),esc(T.trayHelp),sw('wtr',s.minimizeToTray,'minimizeToTray')):''}
            <div class="actions" style="margin-top:12px"><button class="b main" onclick="api('dismissWelcome')">${esc(T.welcomeDone)}</button></div></div>`}
          if(S.progress)h+=`<div class="card"><b>${esc(T.analyzing)} ${S.progress.done} / ${S.progress.total}</b><div class="bar"><i style="width:${Math.round(100*S.progress.done/Math.max(1,S.progress.total))}%"></i></div></div>`;
          if(S.whatsNew&&S.whatsNew.length)h+=`<div class="card"><h2 class="pirate" style="color:#7a4a1e">${esc(fmt(T.whatsNew,S.version))}</h2><ul>${S.whatsNew.map(n=>`<li>${esc(n)}</li>`).join('')}</ul><button class="b main" onclick="api('dismissWhatsNew')">${esc(T.ok)}</button></div>`;
          if(S.update)h+=`<div class="card"><h2 class="pirate">${esc(fmt(T.newVersion,S.update.version))}</h2><ul>${S.update.notes.map(n=>`<li>${esc(n)}</li>`).join('')}</ul><button class="b main" onclick="api('installUpdate')">${esc(T.install)}</button></div>`;
          h+=`<section class="tiles"><div class="tile hero"><button type="button" class="editbtn" onclick="openManual()" title="${esc(T.editChests)}" aria-label="${esc(T.editChests)}">__PENCIL__</button><div class="l">${esc(T.total)}</div><div class="v num">${esc(S.total)}</div><div class="l">${esc(T.totalSub)}${S.manual?'<br>'+esc(fmt(T.byHand,S.manualText.replace('+',''))):''}</div></div>
            <div class="tile"><div class="v num">${esc(S.session)}</div><div class="l">${esc(T.session)} · ${esc(S.sessionMatches)} ${esc(T.matches)}</div></div>
            <div class="tile"><div class="v num">${esc(S.last?S.last.chests:'—')}</div><div class="l">${esc(T.last)}${S.last?'<br>'+esc(S.last.when)+' · '+esc(S.last.mode):''}</div></div>
            ${S.squad?`<div class="tile"><div class="v num">${esc(S.squad.total)}</div><div class="l">${esc(T.squad)}<span class="badge" title="${esc(T.inaccurateWhy)}">${esc(T.inaccurate)}</span><br>${esc(fmt(T.squadSub,S.squad.team))}
              ${(S.squad.players||[]).length?`<div class="sqplayers">${esc(fmt(T.squadPlayers,S.squad.players.map(p=>p.name+': '+p.chests).join(' · ')))}</div>`:''}</div></div>`:''}
            <div class="tile"><div class="v num">★ ${esc(S.treasures)}</div><div class="l">${esc(T.treasures)} · ${esc(S.matches)} ${esc(T.matches)} · ${esc(fmt(T.perMatch,S.average))}</div></div></section>`;
          h+=quickCard(T);
          h+=`<div class="actions"><button class="b main" onclick="setTab('report')">${esc(T.openReport)}</button>`;
          if(S.overlay.running)h+=`<button class="b" onclick="api('toggleOverlayVisible')">${esc(S.overlay.visible?T.hideOverlay:T.showOverlay)}</button><button class="b" onclick="api('toggleOverlayLock')">${esc(S.overlay.locked?T.unlock:T.lock)}</button>`;
          if(!S.update&&S.updatesOn)h+=`<button class="b" onclick="api('checkUpdate')">${esc(T.checkUpdate)}</button>`;
          h+='</div>';
          return h;
        }
        function overlay(T){
          const o=S.overlay;
          let h=`<div class="card">${row(esc(T.inGame),esc(T.inGameHelp),sw('ov',o.show,'showOverlay'))}
            ${row(esc(T.style),'',sel('overlayStyle',o.style,[['hud',T.hud],['classic',T.classic]]))}
            ${o.show?row(esc(T.size),'',sel('overlaySize',o.size,o.sizes.map(x=>[x,x+' %'])))+row(esc(T.opacity),'',sel('overlayOpacity',o.opacity,o.opacities.map(x=>[x,x+' %']))):''}
            ${row(esc(T.squadToggle)+`<span class="badge" title="${esc(T.inaccurateWhy)}">${esc(T.inaccurate)}</span>`,esc(T.squadHelp)+'<br>'+esc(T.inaccurateWhy),sw('sq',o.squad,'showSquadTotal'))}</div>
            <section><h2 class="pirate">${esc(T.obs)}</h2><div class="card"><span class="path">${esc(S.paths.overlay)}</span><p class="note" style="color:var(--cmuted)">${esc(T.obsSteps)}</p>
            <div class="actions"><button class="b main" onclick="copyObs()">${esc(copied?T.copied:T.copy)}</button><button class="b" onclick="window.open('/overlay?t='+TOKEN,'_blank')">${esc(T.preview)}</button></div></div></section>`;
          return h;
        }
        function settings(T){
          const s=S.settings;
          let h=`<div class="card">${row(esc(T.language),'',sel('language',s.language,s.languages))}
            ${row(esc(T.times),esc(T.timesHelp),sel('timeZone',s.timeZone,[['local',fmt(T.timesLocal,s.localZone)],['utc',T.timesUtc]]))}
            ${row(esc(T.clock),'',sel('clockFormat',s.clockFormat,[['auto',fmt(T.clockAuto,s.windowsClock==='24'?T.h24:T.h12)],['12',T.clock12],['24',T.clock24]]))}
            ${S.profiles.length>1?row(esc(T.profile),'',sel('profile',S.profileKey,S.profiles.map(p=>[p.key,p.name+' ('+p.matches+' · '+p.chests+')']))):''}
            ${s.windowed?row(esc(T.tray),esc(T.trayHelp),sw('tr',s.minimizeToTray,'minimizeToTray')):''}
            ${s.canStartWithFortnite?row(esc(T.safeLaunch),esc(T.safeLaunchHelp),`<label class="switch"><input type="checkbox" id="sf" ${s.autoLaunchConfirmed?'checked':''} onchange="safeLaunchSwitch(this.checked)"><span></span></label>`):''}
            ${row(esc(T.updates),'',S.updatesOn?sel('updateMode',s.updateMode,[['prompt',T.upPrompt],['auto',T.upAuto],['off',T.upOff]]):esc(T.upDisabled))}
            <div class="row"><div style="flex:1"><div class="t">${esc(T.demos)}</div>${s.demosExists?'':`<div class="h">${esc(T.demosMissing)}</div>`}<div class="actions" style="margin-top:6px"><input type="text" id="demos" value="${esc(s.demos)}"><button class="b" onclick="api('demosFolder',$('#demos').value)">${esc(T.save)}</button></div></div></div></div>`;
          return h;
        }
        // Chests added by hand (and the estimate from the Career matches): p = 's' in the settings, 'd' in the edit box.
        // The box starts empty each time: the number typed is added to what was already added, and each addition can be
        // undone with its cross (issue #27).
        function manualForm(T,p){
          const hist=S.manualHistory||[];
          return `<p class="note" style="color:var(--cmuted);margin-top:0">${esc(T.manualHelp)}</p>
            <div class="mtotal">${esc(fmt(T.manualTotal,S.manualText))}</div>
            <div class="actions"><input type="number" id="${p}manual" step="1" placeholder="0" aria-label="${esc(T.manual)}" onkeydown="if(event.key==='Enter')addManual('${p}')"><button class="b main" onclick="addManual('${p}')">${esc(T.addBtn)}</button></div>
            ${S.manualWeek?`<label class="mweek"><input type="checkbox" id="${p}week"><b>${esc(T.thisWeek)}</b><span>${esc(fmt(T.thisWeekHelp,S.manualWeek))}</span></label>`:''}
            ${hist.length?`<ul class="mhist">${hist.map(e=>`<li><b class="num">${esc(e.chests)}</b><span>${esc([e.what,e.when].filter(Boolean).join(' · '))}</span><button type="button" class="mx" title="${esc(T.removeEntry)}" aria-label="${esc(T.removeEntry)}" onclick="removeManual('${p}','${esc(e.id)}')">×</button></li>`).join('')}</ul>`:''}
            <div class="t" style="margin-top:16px;font-weight:600">${esc(T.estimate)}</div><p class="note" style="color:var(--cmuted)">${esc(T.estimateHelp)}</p>
            <div class="actions"><input type="number" id="${p}career" min="0" placeholder="${esc(T.career)}" aria-label="${esc(T.career)}"><button class="b" onclick="doEstimate('${p}')">${esc(T.compute)}</button></div>
            <div class="estimate" id="${p}est">${estimate&&estimate.p===p?estimateHtml(T,p):''}</div>`;
        }
        function estimateHtml(T,p){
          if(!estimate||estimate.p!==p)return '';
          if(estimate.error)return esc(estimate.error);
          return esc(estimate.text)+`<div class="actions" style="margin-top:8px"><button class="b main" onclick="addEstimate('${p}')">${esc(fmt(T.add,estimate.chestsText))}</button></div>`;
        }
        // Computed in the page: no round trip, no refresh of the dialog, and no silent button.
        function doEstimate(p){
          const T=S.txt,b=S.estimateBase||{counted:0,average:0,min:10},input=$('#'+p+'career');
          const career=Math.max(0,Math.floor(num(input&&input.value,0)));
          estimate={p,career,chests:0};
          if(b.counted<b.min)estimate.error=fmt(T.estimateTooFew,b.min);
          else if(career<=b.counted)estimate.error=T.estimateNothing;
          else{
            estimate.chests=Math.round((career-b.counted)*b.average);
            estimate.chestsText=fmtNum(estimate.chests);
            let avg='0';try{avg=new Intl.NumberFormat(S.lang||'es',{maximumFractionDigits:1}).format(b.average)}catch(e){avg=String(b.average)}
            estimate.text=fmt(T.estimateText,fmtNum(career),fmtNum(b.counted),avg,estimate.chestsText);
          }
          const e=$('#'+p+'est');if(e)e.innerHTML=estimateHtml(T,p);
        }
        async function addManual(p){const i=$('#'+p+'manual'),w=$('#'+p+'week'),n=parseInt(i&&i.value||'0',10);if(!n){if(i)i.focus();return}await api('manualAdd',{chests:n,thisWeek:!!(w&&w.checked)});redrawManual(p)}
        async function addEstimate(p){if(!estimate||estimate.error)return;await api('manualEstimate',{chests:estimate.chests,career:estimate.career});redrawManual(p)}
        async function removeManual(p,id){await api('manualRemove',id);redrawManual(p)}
        // After a change the box stays open, with the new total and history, ready for the next number.
        function redrawManual(p){estimate=null;if(p!=='d'){render(true);return}$('#dlgB').innerHTML=manualForm(S.txt,'d');const i=$('#dmanual');if(i)i.focus()}
        // The edit box of "chests in total" (home tab, and the report's pencil through a message).
        function openManual(){const T=S.txt,d=$('#dlg');estimate=null;$('#dlgT').textContent=T.editChests;$('#dlgB').innerHTML=manualForm(T,'d');$('#dlgX').setAttribute('aria-label',T.close);if(!d.open)d.showModal();const i=$('#dmanual');if(i){i.focus();i.select()}}
        $('#dlgX').onclick=()=>$('#dlg').close();
        $('#wmin').onclick=()=>winBtn('min');$('#wmax').onclick=()=>winBtn('max');$('#wclose').onclick=()=>winBtn('close');
        // A click on the dimmed backdrop closes the box, only when it starts there too: selecting the number with the mouse
        // and releasing the button outside the box must not close it.
        let dlgDownOut=false;
        function dlgOutside(e){const r=$('#dlg').getBoundingClientRect();return e.target.id==='dlg'&&(e.clientX<r.left||e.clientX>r.right||e.clientY<r.top||e.clientY>r.bottom)}
        $('#dlg').addEventListener('pointerdown',e=>{dlgDownOut=dlgOutside(e)});
        $('#dlg').addEventListener('click',e=>{if(dlgDownOut&&dlgOutside(e))$('#dlg').close();dlgDownOut=false});
        window.addEventListener('message',e=>{if(e.origin===location.origin&&e.data&&e.data.cc==='editChests'&&S)openManual()});
        async function copyObs(){await api('copyObsPath');copied=true;render(true);setTimeout(()=>{copied=false;render(true)},2000)}

        // ---- Custom edition: shared helpers ---------------------------------------------------------------
        // Whole chests only: 400, never 400.00 (or 400,00).
        const fmtNum=n=>{try{return new Intl.NumberFormat(S&&S.lang||'es',{maximumFractionDigits:0}).format(n)}catch(e){return String(Math.round(Number(n)||0))}};
        const num=(v,d)=>{const n=parseFloat(v);return isFinite(n)?n:d};
        const clamp=(n,a,b)=>Math.min(b,Math.max(a,n));
        function themeOf(id){
          const t=(S.waifu.themes||[]).find(x=>x[0]===id)||(S.waifu.themes||[])[0]||['bocchi','Bocchi','#ff8fb1','#ffe0ea','#ff6f9c','1.25','1.05','0.85',''];
          return {id:t[0],name:t[1],hair:t[2],accent:t[3],glow:t[4],pitch:parseFloat(t[5]||'1.2'),rate:parseFloat(t[6]||'1'),volume:parseFloat(t[7]||'0.9'),avatar:'/asset/'+encodeURIComponent(t[0])+'.png?t='+TOKEN};
        }
        function avatarSvg(t,cls){
          return `<div class="wavatar ${cls||''}" style="--hair:${esc(t.hair)};--accent:${esc(t.accent)};--glow:${esc(t.glow)}" title="${esc(t.name)}">
            ${t.avatar?`<img src="${t.avatar}" alt="${esc(t.name)}">`:`<span class="wfallback">✦</span>`}
            <span class="wspark">✦</span>
          </div>`;
        }
        function cheer(){document.querySelectorAll('.wavatar').forEach(a=>{a.classList.remove('cheer');void a.offsetWidth;a.classList.add('cheer');setTimeout(()=>a.classList.remove('cheer'),1900)})}
        // Companions speak with their own fish.audio clip; Windows TTS is only a fallback.
        let voiceAudio=null;
        function speak(text){
          const t=themeOf(S.waifu&&S.waifu.style);
          if(!t||!t.id)return;
          stopVoice();
          try{
            voiceAudio=new Audio('/asset/voice/'+encodeURIComponent(t.id)+'.mp3?t='+TOKEN);
            voiceAudio.volume=t.volume;
            voiceAudio.play().catch(()=>ttsSpeak(text,t));
          }catch(e){ttsSpeak(text,t)}
        }
        function ttsSpeak(text,t){
          if(!text||!('speechSynthesis' in window))return;
          try{speechSynthesis.cancel();const u=new SpeechSynthesisUtterance(text);
            u.lang=S.lang==='es'?'es-ES':S.lang==='fr'?'fr-FR':'en-US';
            u.pitch=t.pitch;u.rate=t.rate;u.volume=t.volume;speechSynthesis.speak(u);
          }catch(e){}
        }

        // ---- Quick estimate: editable assumptions, added with the counter's own manual entry ----------------
        function quickCard(T){
          let m=350,p=4,mi=20,se=8;
          try{const q=JSON.parse(localStorage.getItem('cc-quick')||'null');if(q){m=num(q.m,m);p=num(q.p,p);mi=num(q.mi,mi);se=num(q.se,se)}}catch(e){}
          if(!quick)quick={m,p,mi,se,chests:Math.round(m*p*mi*60/se)};
          return `<section><h2 class="pirate">${esc(T.quickTitle)}</h2><div class="card">
            <p class="note" style="color:var(--cmuted);margin-top:0">${esc(T.quickHelp)}</p>
            <div class="quickgrid">
              <label>${esc(T.qMatches)}<input type="number" id="qm" min="0" value="${quick.m}" oninput="quickCalc()"></label>
              <label>${esc(T.qSquad)}<input type="number" id="qp" min="1" value="${quick.p}" oninput="quickCalc()"></label>
              <label>${esc(T.qMinutes)}<input type="number" id="qmi" min="0" value="${quick.mi}" oninput="quickCalc()"></label>
              <label>${esc(T.qSeconds)}<input type="number" id="qse" min="1" value="${quick.se}" oninput="quickCalc()"></label>
            </div>
            <div class="quickline" id="qout">${quickHtml(T)}</div>
            <div class="droptip" style="justify-content:space-between;margin-top:10px">
              <div class="actions"><button class="b main" onclick="quickAdd()">${esc(T.qAdd)}</button></div>
              <div>${avatarSvg(themeOf(S.waifu.style),'mini')}</div>
            </div>
            ${Date.now()-quickDoneAt<3000?`<div class="note" style="color:#1d7a3c;font-weight:700">${esc(T.qAdded)}</div>`:''}
          </div></section>`;
        }
        function quickHtml(T){
          const q=quick||{m:0,p:0,mi:0,se:1,chests:0};
          return `<b>${esc(fmt(T.qAdd,fmtNum(q.chests)))}</b> · ${q.m} × ${q.p} × (${q.mi} × 60 ÷ ${q.se})`;
        }
        function quickCalc(){
          if(!S)return;
          const m=Math.max(0,parseInt($('#qm').value)||0),p=Math.max(1,parseInt($('#qp').value)||1),mi=Math.max(0,parseInt($('#qmi').value)||0),se=Math.max(1,parseInt($('#qse').value)||8);
          quick={m,p,mi,se,chests:Math.round(m*p*mi*60/se)};
          try{localStorage.setItem('cc-quick',JSON.stringify(quick))}catch(e){}
          const o=$('#qout');if(o)o.innerHTML=quickHtml(S.txt);
        }
        async function quickAdd(){if(!quick)quickCalc();if(!quick||quick.chests<=0)return;await api('manualAdd',{chests:quick.chests});quickDoneAt=Date.now();render(true)}

        // ---- Editable schematic map, drop assistant and have/want rewards ---------------------------------
        function normPoi(p){return {name:p.name??p.Name??'',x:num(p.x??p.X,0),y:num(p.y??p.Y,0),chests:num(p.chests??p.Chests,0),vaults:num(p.vaults??p.Vaults,0),risk:num(p.risk??p.Risk,3)}}
        function mapPois(){return (mapDraft||(S.map&&S.map.pois)||[]).map(normPoi)}
        function mapView(T){
          const pois=mapPois(),m=S.map,drop=m.drop||null;
          const best=drop&&drop.best?normPoi(drop.best):null,route=(drop&&drop.route||[]).map(normPoi);
          const stops=[best].concat(route).filter(Boolean);
          const lines=stops.slice(1).map((p,i)=>`<line x1="${stops[i].x}" y1="${stops[i].y}" x2="${p.x}" y2="${p.y}" stroke="#ffd36a" stroke-width=".6" stroke-dasharray="1.5 1" opacity=".9"/>`).join('');
          const accent=themeOf(S.waifu.style).accent;
          const marks=pois.map((p,i)=>`<button type="button" class="poi ${best&&best.name===p.name?'best':''} ${selectedPoi===i?'sel':''}" style="left:${p.x}%;top:${p.y}%;--poi:${esc(accent)}" data-poi="${i}" title="${esc(T.mapDrag)} · ${esc(p.name)} · ${p.chests} ${esc(T.mapChests)} · ${p.vaults} ${esc(T.mapVaults)}"><img src="/asset/${esc(m.pin||'map-pin-cutout.png')}?t=${TOKEN}" alt=""><span>${esc(p.name)}</span></button>`).join('');
          const rows=pois.map((p,i)=>`<div class="poirow" id="poi${i}"><div class="fields">
            <label>${esc(T.poiName)}<input class="pn" type="text" value="${esc(p.name)}" data-f="name"></label>
            <label>X<input type="number" min="0" max="100" value="${p.x}" data-f="x"></label>
            <label>Y<input type="number" min="0" max="100" value="${p.y}" data-f="y"></label>
            <label>${esc(T.mapChests)}<input type="number" min="0" value="${p.chests}" data-f="chests"></label>
            <label>${esc(T.mapVaults)}<input type="number" min="0" value="${p.vaults}" data-f="vaults"></label>
            <label>${esc(T.mapRisk)}<input type="number" min="1" max="5" value="${p.risk}" data-f="risk"></label>
            <button type="button" class="b danger" onclick="deletePoi(${i})" title="${esc(T.mapDelete)}" aria-label="${esc(T.mapDelete)}">×</button>
          </div></div>`).join('');
          const totals={chests:pois.reduce((s,p)=>s+p.chests,0),vaults:pois.reduce((s,p)=>s+p.vaults,0)};
          const rewards=S.rewards||[];
          const rewardHtml=rewards.length?`<div class="rewardlist">${rewards.map(r=>`<div class="reward ${r.Wanted?'want':''}">
            ${r.Image?`<img class="rimg" src="/asset/${esc(r.Image)}?t=${TOKEN}" alt="" loading="lazy">`:''}
            <label title="${esc(T.want)}"><input type="checkbox" ${r.Wanted?'checked':''} onchange="toggleReward('${esc(r.Id)}')">${esc(T.want)}</label>
            <label title="${esc(T.have)}"><input type="checkbox" ${r.Obtained?'checked':''} onchange="toggleObtained('${esc(r.Id)}',this.checked)">${esc(T.have)}</label>
            <span class="rn">${esc(r.Name)}</span></div>`).join('')}</div>`:`<p class="note">${esc(T.rewardNone)}</p>`;
          return `<section><h2 class="pirate">${esc(T.mapTitle)}</h2><p class="note" style="color:var(--cmuted);margin-top:0">${esc(T.mapHelp)}</p>
            <div class="card"><b>${esc(fmt(T.mapTotals,totals.chests,totals.vaults))}</b> · ${esc(T.mapDrag)}</div>
            <div class="mapgrid" style="margin-top:12px"><div class="maparea" id="maparea" title="${esc(T.mapOpen)}" onclick="if(!event.target.closest('.poi')&&Date.now()-(mapDragEndAt||0)>250)openMapLightbox()">
              <svg class="route" viewBox="0 0 100 100" preserveAspectRatio="none" aria-hidden="true">${lines}</svg>${marks}
            </div><div>
              <div class="card">${row(esc(T.mood),esc(T.moodHelp),sel('dropMood',m.mood,m.moods.map(x=>[x[0],x[1]])))}
                <div class="droptip" style="margin-top:10px"><b>${esc(T.recommend)}</b>${best?`<span class="routechip">${esc(best.name)} · ${best.chests} ${esc(T.mapChests)} · ${best.vaults} ${esc(T.mapVaults)}</span>`:`<span>${esc(T.noActivity)}</span>`}</div>
                <div style="margin-top:8px"><b>${esc(T.route)}</b> ${route.length?route.map(p=>`<span class="routechip">${esc(p.name)}</span>`).join(''):'—'}</div>
              </div>
              <div class="card" style="margin-top:12px"><div id="poiList">${rows}</div><div class="actions" style="margin-top:10px"><button class="b" onclick="addPoi()">${esc(T.mapAdd)}</button><button class="b main" onclick="saveMap()">${esc(T.mapSave)}</button></div>
              ${Date.now()-mapSavedAt<3000?`<div class="note" style="color:#1d7a3c;font-weight:700">${esc(T.mapSaved)}</div>`:''}</div>
            </div></div></section>
            <section style="margin-top:20px"><h2 class="pirate">${esc(T.rewardsTitle)}</h2><p class="note" style="color:var(--cmuted);margin-top:0">${esc(T.rewardHelp)}</p>${rewardHtml}</section>`;
        }
        function focusPoi(i){selectedPoi=i;render(true);requestAnimationFrame(()=>{const el=$('#poi'+i);if(el)el.scrollIntoView({block:'center'})})}
        // Drag a pin over the real map: the draft follows the pointer and the X/Y fields stay in sync. "Guardar mapa" persists it.
        document.addEventListener('pointerdown',e=>{
          const b=e.target&&e.target.closest&&e.target.closest('.poi[data-poi]');
          if(!b||!S)return;
          mapDragEndAt=0;
          dragPoi={i:Number(b.dataset.poi),area:$('#maparea'),el:b};
          selectedPoi=dragPoi.i;
          e.preventDefault();
          try{b.setPointerCapture(e.pointerId)}catch(err){}
        });
        document.addEventListener('pointermove',e=>{
          if(!dragPoi||!dragPoi.area)return;
          const a=dragPoi.area.getBoundingClientRect();
          if(!a.width||!a.height)return;
          const list=mapPois(),p=list[dragPoi.i];
          if(!p)return;
          p.x=+clamp((e.clientX-a.left)/a.width*100,0,100).toFixed(1);
          p.y=+clamp((e.clientY-a.top)/a.height*100,0,100).toFixed(1);
          mapDraft=list;
          dragPoi.el.style.left=p.x+'%';dragPoi.el.style.top=p.y+'%';
          const row=$('#poi'+dragPoi.i);
          if(row){const xi=row.querySelector('[data-f="x"]'),yi=row.querySelector('[data-f="y"]');if(xi)xi.value=p.x;if(yi)yi.value=p.y}
        });
        ['pointerup','pointercancel'].forEach(t=>document.addEventListener(t,()=>{if(dragPoi)mapDragEndAt=Date.now();dragPoi=null}));
        function addPoi(){const list=mapPois();list.push({name:'Zona '+(list.length+1),x:50,y:50,chests:8,vaults:1,risk:3});mapDraft=list;selectedPoi=list.length-1;render(true)}
        function deletePoi(i){const list=mapPois();list.splice(i,1);mapDraft=list;selectedPoi=-1;render(true)}
        async function saveMap(){
          const list=[];document.querySelectorAll('#poiList .poirow').forEach(r=>{
            const v=f=>{const e=r.querySelector('[data-f="'+f+'"]');return e?e.value:''};
            const name=v('name').trim();if(!name)return;
            list.push({name,x:clamp(num(v('x'),0),0,100),y:clamp(num(v('y'),0),0,100),chests:clamp(Math.round(num(v('chests'),0)),0,999),vaults:clamp(Math.round(num(v('vaults'),0)),0,999),risk:clamp(Math.round(num(v('risk'),3)),1,5)});
          });
          if(!list.length)return;
          await api('mapPois',list);mapDraft=null;selectedPoi=-1;mapSavedAt=Date.now();render(true);setTimeout(()=>render(true),3000);
        }
        // ---- Mapa a pantalla completa: zoom, arrastre de vista y descarga PNG con los pines -----------------
        function mapApplyView(){const c=$('#lbCanvas');if(c)c.style.transform='translate('+mapPanX+'px,'+mapPanY+'px) scale('+mapZoomLevel+')'}
        function mapZoom(f){mapZoomLevel=clamp(mapZoomLevel*f,0.1,8);mapApplyView()}
        function mapResetView(){const st=$('#lbStage');mapPanX=0;mapPanY=0;mapZoomLevel=1;if(st&&st.clientWidth&&st.clientHeight)mapZoomLevel=clamp(Math.min(st.clientWidth/1550,st.clientHeight/909),0.1,8);mapApplyView()}
        function loadMapImage(src){return new Promise((ok,bad)=>{const i=new Image();i.onload=()=>ok(i);i.onerror=bad;i.src=src})}
        async function drawMapCanvas(){
          const c=$('#lbCanvas');if(!c||!S)return;
          const W=1550,H=909,m=S.map||{},ctx=c.getContext('2d');
          c.width=W;c.height=H;
          try{
            const [mi,pi]=await Promise.all([
              loadMapImage('/asset/'+(m.image||'fortnite-map.png')+'?t='+TOKEN),
              loadMapImage('/asset/'+(m.pin||'map-pin-cutout.png')+'?t='+TOKEN)]);
            ctx.drawImage(mi,0,0,W,H);
            const drop=m.drop||null,best=drop&&drop.best?normPoi(drop.best):null,route=(drop&&drop.route||[]).map(normPoi);
            const stops=[best].concat(route).filter(Boolean);
            if(stops.length>1){ctx.strokeStyle='#ffd36a';ctx.lineWidth=4;ctx.setLineDash([12,9]);ctx.beginPath();stops.forEach((p,i)=>{const x=p.x/100*W,y=p.y/100*H;i?ctx.lineTo(x,y):ctx.moveTo(x,y)});ctx.stroke();ctx.setLineDash([])}
            const accent=themeOf(S.waifu.style).accent;
            mapPois().forEach(p=>{
              const x=p.x/100*W,y=p.y/100*H,s=52;
              ctx.drawImage(pi,x-s/2,y-s,s,s);
              ctx.font='700 21px "Segoe UI",sans-serif';ctx.textAlign='center';ctx.textBaseline='middle';
              const w=ctx.measureText(p.name).width+22;
              ctx.fillStyle='#fffaf0';ctx.strokeStyle=accent;ctx.lineWidth=3;ctx.beginPath();
              if(ctx.roundRect)ctx.roundRect(x-w/2,y+8,w,30,15);else ctx.rect(x-w/2,y+8,w,30);
              ctx.fill();ctx.stroke();ctx.fillStyle='#2a1c0f';ctx.fillText(p.name,x,y+23);
            });
          }catch(e){ctx.fillStyle='#1b2b38';ctx.fillRect(0,0,W,H)}
        }
        function openMapLightbox(){
          if(!S)return;const d=$('#mapLightbox');if(!d)return;
          const T=S.txt;
          $('#lbT').textContent=T.mapTitle;$('#lbHint').textContent=T.mapOpen;
          $('#lbIn').textContent=T.mapZoomIn;$('#lbOut').textContent=T.mapZoomOut;
          $('#lbReset').textContent=T.mapReset;$('#lbDl').textContent=T.mapDownload;$('#lbX').textContent=T.close;
          if(!d.open)d.showModal();
          mapResetView();drawMapCanvas();
        }
        function mapDownload(){
          const c=$('#lbCanvas');if(!c)return;
          const name='OpenChestForToken-mapa-pines.png';
          const save=u=>{const a=document.createElement('a');a.href=u;a.download=name;document.body.appendChild(a);a.click();a.remove()};
          if(c.toBlob)c.toBlob(b=>{if(!b)return;const u=URL.createObjectURL(b);save(u);setTimeout(()=>URL.revokeObjectURL(u),30000)},'image/png');
          else save(c.toDataURL('image/png'));
        }
        (function initMapLightbox(){
          const dlg=$('#mapLightbox'),stage=$('#lbStage');if(!dlg||!stage)return;
          $('#lbIn').addEventListener('click',()=>mapZoom(1.25));
          $('#lbOut').addEventListener('click',()=>mapZoom(0.8));
          $('#lbReset').addEventListener('click',mapResetView);
          $('#lbDl').addEventListener('click',mapDownload);
          $('#lbX').addEventListener('click',()=>dlg.close());
          dlg.addEventListener('close',mapResetView);
          dlg.addEventListener('click',e=>{if(e.target===dlg)dlg.close()});
          stage.addEventListener('wheel',e=>{if(!dlg.open)return;e.preventDefault();mapZoom(Math.exp(-e.deltaY*0.0015))},{passive:false});
          stage.addEventListener('pointerdown',e=>{if(e.target.closest('button'))return;mapViewDrag={x:e.clientX,y:e.clientY,px:mapPanX,py:mapPanY};stage.classList.add('drag');try{stage.setPointerCapture(e.pointerId)}catch(err){}});
          stage.addEventListener('pointermove',e=>{if(!mapViewDrag)return;mapPanX=mapViewDrag.px+e.clientX-mapViewDrag.x;mapPanY=mapViewDrag.py+e.clientY-mapViewDrag.y;mapApplyView()});
          ['pointerup','pointercancel'].forEach(t=>stage.addEventListener(t,()=>{mapViewDrag=null;stage.classList.remove('drag')}));
          window.addEventListener('resize',()=>{if(dlg.open)mapResetView()});
        })();
        async function toggleReward(id){await api('wantedReward',id)}
        async function toggleObtained(id,on){await api('obtained',{id,on})}

        // ---- Original-inspired companions with system speech ---------------------------------------------
        function waifuView(T){
          const cards=(S.waifu.themes||[]).map(t=>{const th=themeOf(t[0]);return `<div class="charcard ${th.id===S.waifu.style?'on':''}" onclick="chooseWaifu('${esc(th.id)}')">${avatarSvg(th)}<b>${esc(th.name)}</b><span class="vtag">${esc(T.voiceReady)}</span></div>`}).join('');
          return `<section><h2 class="pirate">${esc(T.charTitle)}</h2><p class="note" style="color:var(--cmuted);margin-top:0">${esc(T.charHelp)}</p><div class="chargrid">${cards}</div></section>
          <section style="margin-top:20px"><h2 class="pirate">${esc(T.voice)}</h2><div class="card">
            ${row(esc(T.voice),esc(T.voiceHelp),sw('wv',S.waifu.voice,'waifuVoice'))}
            ${row(esc(T.overlayChar),esc(T.overlayCharHelp),sw('wc',S.overlay.waifu,'overlayWaifu'))}
            <div class="droptip" style="justify-content:space-between;margin-top:10px"><div class="actions"><button class="b main" onclick="cheerTest()">${esc(T.cheerTest)}</button></div><div class="note">${esc(S.waifu.line)}</div>${avatarSvg(themeOf(S.waifu.style),'mini')}</div>
          </div></section>`;
        }
        function chooseWaifu(id){api('waifuStyle',id)}
        async function cheerTest(){await api('waifuTest')}

        // ---- Animated tutorial (CSS only, no video file) --------------------------------------------------
        const tutKeys=[['t1h','t1b'],['t2h','t2b'],['t3h','t3b'],['t4h','t4b'],['t5h','t5b'],['t6h','t6b']];
        function tutorial(T){
          const h=T[tutKeys[tutStep][0]],b=T[tutKeys[tutStep][1]];
          return `<section><h2 class="pirate">${esc(T.tutTitle)}</h2><p class="note" style="color:var(--cmuted);margin-top:0">${esc(T.tutHelp)}</p>
            <div class="tutwrap"><div class="tutstage s${tutStep+1}"><span class="hint">${esc(h)}</span><div class="floor"></div><div class="chest"></div>${avatarSvg(themeOf(S.waifu.style))}</div>
            <div class="tutbody card"><h3>${esc(h)}</h3><p>${esc(b)}</p>
              <div class="tutdots">${tutKeys.map((_,i)=>`<button class="${i===tutStep?'on':''}" onclick="tutGo(${i})" aria-label="${i+1}"></button>`).join('')}</div>
              <div class="actions"><button class="b" onclick="tutGo(${Math.max(0,tutStep-1)})">${esc(T.tutPrev)}</button><button class="b main" onclick="tutNext()">${esc(T.tutNext)}</button>
                ${tutPlaying?`<button class="b" onclick="tutPause()">${esc(tutPaused?T.tutResume:T.tutPause)}</button><button class="b" onclick="tutStop()">${esc(T.tutStop)}</button>`:`<button class="b" onclick="tutAuto()">${esc(T.tutAuto)}</button>`}</div>
              ${tutDone?`<div class="tutdone">${esc(T.tutDone)} <button class="b" onclick="tutRestart()">${esc(T.tutRestart)}</button></div>`:''}
            </div></div></section>`;
        }
        function tutNext(){
          if(tutStep>=5){tutDone=true;tutStop();render(true);return}
          tutGo(tutStep+1);
        }
        function tutGo(i){tutStep=clamp(Math.round(i),0,5);tutDone=false;render(true);if(tutPlaying&&!tutPaused&&S)speak(S.txt[tutKeys[tutStep][1]])}
        function tutAuto(){
          tutStop();tutDone=false;tutPlaying=true;tutPaused=false;
          tutTimer=setInterval(()=>{
            if(tutPaused)return;
            if(tutStep>=5){tutDone=true;tutStop();render(true);if(S)speak(S.txt.tutDone);return}
            tutStep++;render(true);if(S)speak(S.txt[tutKeys[tutStep][1]]);
          },6000);
          render(true);if(S)speak(S.txt[tutKeys[tutStep][1]]);
        }
        function tutPause(){
          tutPaused=!tutPaused;
          if(voiceAudio){try{if(tutPaused)voiceAudio.pause();else voiceAudio.play().catch(()=>{})}catch(e){}}
          if('speechSynthesis' in window){if(tutPaused)speechSynthesis.pause();else speechSynthesis.resume()}
          render(true);
        }
        function tutRestart(){tutStop();tutStep=0;tutDone=false;render(true);if(S)speak(S.txt[tutKeys[0][1]])}


        // ---- Nothing starts by itself without an explicit confirmation ------------------------------------
        async function safeLaunchSwitch(on){if(on&&!confirm(S.txt.safeConfirm)){const el=$('#sf');if(el)el.checked=false;return}await api('autoLaunchConfirm',on)}

        function help(T){
          return `<div class="card"><p style="margin-top:0">${esc(T.helpText)}</p><div class="actions"><button class="b" onclick="api('openDataFolder')">${esc(T.dataFolder)}</button>${S.paths.errorLog?`<button class="b" onclick="api('openErrorLog')">${esc(T.errorLog)}</button>`:''}<button class="b" onclick="api('openIssues')">${esc(T.issue)}</button><button class="b" onclick="api('openRepo')">${esc(T.project)}</button></div></div>
          ${S.canUninstall?`<section><h2 class="pirate">${esc(T.uninstall)}</h2><div class="card"><span class="path">${esc(S.paths.data)}</span>
          <div class="actions"><button class="b danger" onclick="uninstall(false)">${esc(T.uninstall)} · ${esc(T.keepData)}</button><button class="b danger" onclick="uninstall(true)">${esc(T.uninstall)} · ${esc(T.deleteData)}</button></div></div></section>`:''}`;
        }
        function closedView(){stopped=true;$('#app').innerHTML='<div class="card">'+esc(S.txt.closed)+'</div>';$('#foot').innerHTML='';appHtml=footHtml=null;$('#activityPane').classList.add('hidden');$('#reportPane').classList.add('hidden')}
        async function uninstall(all){if(!confirm(S.txt.uninstallConfirm))return;await api('uninstall',all);closedView()}
        async function quit(){if(!confirm(S.txt.quitConfirm))return;try{await api('quit')}catch(e){}closedView()}
        refresh(true);setInterval(()=>refresh(false),2000);
        </script></body></html>
        """;
}
