# fnaf_demo

Prototipo horror desktop ispirato a *Five Nights at Freddy's*, sviluppato in **C#** e **WPF** (`.NET` / Visual Studio) come progetto scolastico/personale.

fnaf_demo

Prototipo horror desktop ispirato a Five Nights at Freddy's, sviluppato in C# e WPF (.NET / Visual Studio).

Caratteristiche principali

Menu e difficoltà personalizzabile: configurazione dell'aggressività (0–20) per Procione, Rana e Fenicottero prima di avviare la notte.

Gestione dell'ufficio: controllo di porte sinistra/destra, luci sinistra/destra e sistema di shock.

Telecamere di sorveglianza: monitor multi-stanza (CameraMenuGrid) con aggiornamento dinamico della vista in base alla posizione degli animatronics.

Batteria e consumo visivo: indicatore orizzontale (ProgressBar chiamata consumo) che si aggiorna dinamicamente al click su porte e luci e cambia colore dal verde al rosso all'aumentare del carico attivo.

Blackout e jumpscare: effetto flash all'esaurimento della batteria, audio precaricati (jumpscare.wav, jumpscare2.wav), animazione di tremore e chiusura/ritorno a fine partita.

Condizione di vittoria: sopravvivenza fino alle 6:00 AM, con arresto dei timer e ritorno automatico al menu.

Struttura del progetto

Menu.xaml / Menu.xaml.cs — Selezione livelli di aggressività e avvio della sessione.

MainWindow.xaml / MainWindow.xaml.cs — Interfaccia dell'ufficio, telecamere, input utente, barra del consumo e aggiornamento HUD.

GameEngine.cs — Loop di gioco (DispatcherTimer), avanzamento animatronics, eventi (Tick, AnimatronicsMoved, FineGioco, VittoriaNotte) e jumpscare.

Ufficio.cs — Stato di porte, luci, batteria e orario.

Camere.cs — Selezione e risoluzione delle immagini delle telecamere.

Procione.cs, Rana.cs, Fenicottero.cs — Logica di movimento e aggressività dei singoli animatronics.

immagini/ e suoni/ — Asset grafici e audio del gioco.

Evoluzione del progetto

Base del gioco (GameEngine e MainWindow): creazione del loop principale con DispatcherTimer, gestione degli animatronics, delle telecamere, dell'orario, della batteria e dei jumpscare con aggiornamento delle luci tramite AnimatronicsMoved.

Menu e difficoltà (0–20): aggiunta della schermata Menu e passaggio dei livelli di aggressività tramite costruttore parametrizzato in MainWindow e GameEngine, con collegamento dell'evento FineGioco.

Batteria, blackout e vittoria alle 6:00 AM: implementazione di VerificaBatteria(), BlackoutFine() e dell'effetto flash (AvviaFlashBlackout), più il controllo delle 6:00 AM per tornare automaticamente al menu.

Barra del consumo (ProgressBar): integrazione dell'indicatore consumo collegato agli eventi di click (Porta_DX_clck, PortaSX_clck, LuceDX_Clck, LuceSX_Clck) con scala 0–4 e cambio colore progressivo verso il rosso.

Documentazione: stesura del presente README.md per riassumere architettura, funzionalità e avanzamento.

Requisiti e avvio

Apri la soluzione in Visual Studio (con workload di sviluppo desktop WPF).

Verifica che le cartelle immagini/ e suoni/ siano presenti nella directory del progetto con i nomi attesi dal codice (es. UfficioLuceDX.jpg, LuceDX_nessuno.jpg, UfficioLuceSX.jpg, LuceSX_nessuno.jpg, jumpscare.wav, jumpscare2.wav).

Compila e avvia con F5 (o Avvia).

Note di sviluppo

Il progetto è in fase di rifinitura per sincronizzare completamente la logica del consumo tra UI (MainWindow) e motore di gioco (GameEngine/Ufficio), oltre alla pulizia di eventuali timer secondari.
