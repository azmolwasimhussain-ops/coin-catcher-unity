# Coin Catcher

A polished 2D arcade game made with Unity 6.6. Catch the shining coins, dodge the cartoon bombs, and see how long you can keep your streak alive.

## Features

- Responsive left/right catcher movement with keyboard controls and screen bounds.
- Procedurally illustrated catcher, coins, bombs, starfield backdrop, and particle bursts.
- Trigger based coin and bomb collisions, three heart lives, and instant score updates.
- Best score stored locally with `PlayerPrefs`.
- Pause, resume, restart, game over, and main menu flows.
- Falling speed and spawn pace rise as your score grows.
- Original synthesized coin, explosion, and game over sounds.
- No paid assets or third party runtime dependencies.

## Controls

| Action | Keys |
| --- | --- |
| Move left | `A` or `←` |
| Move right | `D` or `→` |
| Pause / resume | Pause button in the HUD |

Catch a coin for **+1 point**. A bomb costs one of your **3 lives**. The round ends when you run out of hearts.

## Open and play

1. Install **Unity 6.6.7f1** (Unity 6000.6) with the 2D Core support.
2. Clone this repository and open the project folder in Unity Hub.
3. Open `Assets/Scenes/MainMenu.unity` or press Play with that scene first in Build Settings.
4. Press **Play** and use the keyboard controls above.

The project uses Unity's Built-in 2D Core template and its bundled Input System and uGUI packages. There are no manual asset imports or scene wiring steps.

## Project layout

```text
Assets/
├── Audio/                 # Generated game sound effects
├── Editor/                # One-click scene and prefab builder
├── Prefabs/Gameplay/      # Catcher, coin, and bomb prefabs
├── Scenes/                # Main menu and game scene
├── Scripts/               # Player, objects, managers, and UI
└── Sprites/               # Original procedural game art
```

The complete scene and prefab setup can be regenerated in the Editor using **Coin Catcher → Build Complete Game**.

## Gameplay screenshots

Screenshots will be added here after capture from the running game.

## Future improvements

- Add alternate catcher skins and collectible power-ups.
- Add difficulty presets and a local leaderboard.
- Add gamepad support and accessibility options.
- Add more arena themes and challenge modes.

## License

This project is provided for learning and personal use. Unity and its bundled packages remain subject to their respective licenses.
