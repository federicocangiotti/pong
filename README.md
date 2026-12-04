# Pong

Implementazione base di Pong per due giocatori in locale, sviluppata in **Godot Engine 4.7.2 (.NET C#)**.

## Caratteristiche

- Due giocatori sulla stessa tastiera
- Primo a 5 punti vince
- Effetti sonori per pareti, racchette e punti
- Menu di pausa, riavvio partita e schermata di game over

## Requisiti

- [Godot Engine 4.7.2 (.NET)](https://godotengine.org/download)
- [.NET SDK 11.0+](https://dotnet.microsoft.com/download)
- Opzionale: `mise` e `gdvm` (versioni già fissate in `mise.toml` e `gdvm.toml`)

## Asset del gioco (non versionati)

La cartella `assets/` contiene font, suoni e sprite ed è **esclusa dal repository** (vedi `.gitignore`).

1. Scarica la cartella da [questo link](https://drive.google.com/drive/folders/1slXvAT2ZLM5pUcy_FYH6ADT4FvI23Tb3?usp=sharing).
2. Copiala nella root del progetto, mantenendo la struttura `assets/fonts`, `assets/sounds`, `assets/sprites`.
3. Assicurati che i file siano presenti prima di aprire il progetto.

Senza questi file Godot segnalerà risorse mancanti e il gioco non funzionerà correttamente.

## Avvio

1. Clona il repository.
2. Scarica e posiziona gli asset come descritto sopra.
3. Apri `project.godot` con Godot 4.7.2 (.NET).
4. Premi F5 per avviare la scena principale.

Con `mise` e `gdvm`:

```bash
mise install
gdvm install
```

## Controlli

| Azione           | Giocatore 1 | Giocatore 2 |
| ---------------- | ----------- | ----------- |
| Muovi su         | W           | ↑           |
| Muovi giù        | S           | ↓           |
| Apri/chiudi menu | Esc         | Esc         |

## Regole

- Ogni round vinto fornisce 1 punto.
- Dopo 5 punti totali vince chi ha il punteggio più alto.
- Dal menu di pausa puoi riavviare la partita o uscire.

## Crediti

- SFX generati con [ChipTone](https://sfbgames.itch.io/chiptone)
- Fonts | `bit5x3` | `my_3x5_tiny_mono_pixel_font`

## Licenza

**MIT + Commons Clause**

Il codice del progetto è distribuito sotto MIT License + Commons Clause License Condition v1.0.

È consentito utilizzare, modificare, fare fork e distribuire il software. Non è consentito vendere il software, né fornire prodotti o servizi a pagamento il cui valore deriva interamente o sostanzialmente dalla funzionalità del software.
