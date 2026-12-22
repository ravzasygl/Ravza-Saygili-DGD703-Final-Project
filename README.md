# Hollowwood: Path of the Ravens

> A small raven races through a misty, forgotten forest to gather its lost feathers and open the old gate and return to its home before time runs out.

**Name:** Ravza Saygılı · **Student No:** 2604040205 · **GitHub:** [ravzasygl](https://github.com/ravzasygl)
**Unity version:** 6000.3.4f1
**Figma board:** [Hollowwood – UI Board](https://www.figma.com/design/q9GiJJ6GRvCYZuYZSwB2xM/Hollowwood---UI-Board?node-id=0-1&t=jAhsgvEXk2qy50Nx-1) (moodboard · style guide · screen flow · wireframes)
**Gameplay video:** `Video/Ravza-Saygili-Gameplay.mp4`

---

## 1. Concept
Hollowwood is a short 2D platformer set in a quiet, melancholic forest town where the ravens have lost their feathers.
The player controls a small raven that jumps across branches and ruins, collecting every lost feather in the level.
When all feathers are found, the old gate at the end of the level opens. Pass through all three gates to help the raven return to its own world.

## 2. Core Mechanic
- **The player:** moves left/right, jumps between platforms and collects feathers. Collecting every feather opens the gate; entering the gate finishes the level.
- **Levels:** 3 short levels that get harder: Level 1 – 3 feathers / 90 s, Level 2 – 5 feathers / 75 s (spikes), Level 3 – 7 feathers / 60 s (moving hazards).
- **Win when:** all feathers are collected and the gate of Level 3 is reached.
- **Lose when:** all 3 lives are lost (touching spikes or falling) or the timer reaches 0.

## 3. Controls
| Key / Input | Action |
|---|---|
| A / D or ← / → | Move |
| Space (or W / ↑) | Jump |
| ESC | Pause / Resume |
| Mouse | Use menus and buttons |

## 4. UI Vision
- **Feel:** dark, quiet and mysterious, but soft and easy to read — like a melancholic fairy tale at night. Animations are slow and gentle (breathing title, soft fades), feedback is short and clear (punchy buttons, popping counters).
- **Inspirations:**
  - *Hollow Knight* – elegant, minimal HUD that uses icons instead of long text.
  - *Night in the Woods* – the melancholic small-town mood and muted colours.
  - *Ori and the Blind Forest* – glowing collectibles and smooth, gentle transitions.
  - *Alto's Odyssey* – layered silhouette backgrounds that create depth with very few colours.
- **How the UI helps the player:** the feather counter (e.g. `3 / 5`) shows progress at a glance, the timer warns the player by shaking and changing colour in the last seconds, lives are shown as icons, and the gate glows when it opens so the player knows where to go next.

## 5. Style Guide
| | |
|---|---|
| Font(s) | **Mystery Quest** (titles, buttons — curly, spooky-playful letters), **Spectral** (body text, settings labels, HUD numbers) |
| Colours | `#0A0D1C` night (background), `#241A3A` plum (panels, buttons), `#4D3373` dusk (hover, highlights), `#A89FC0` lilac (outlines, secondary text), `#E8E2D0` bone (main text, icons) |
| Button style | Rounded, 9-sliced, dark plum fill with a thin lilac outline and small diamond details; lighter dusk colour on hover; punches when clicked |
| Reference resolution | 1920 × 1080, Scale With Screen Size, Match 0.5 |

## 6. Project Structure
```
Assets/
  Scenes/     Splash, MainMenu, Game
  Scripts/    one script per class (Editor/ holds editor-only tools)
  Art/UI/     buttons, panels, icons, backgrounds
  Art/Game/   player, platforms, spikes, gate
  Fonts/      font files and TMP font assets
  Prefabs/    reusable UI pieces (styled button, settings panel)
  Audio/      music and sound effects
Video/        Ravza-Saygili-Gameplay.mp4
```
- **Scenes in Build order:** 0 Splash · 1 MainMenu · 2 Game
- **Naming:** PascalCase, no spaces, no Turkish characters (e.g. `UI_Button_Default.png`, `MainMenuController.cs`)

## 7. Screen List
| # | Screen | What's on it | Goes to | Status |
|---|---|---|---|---|
| 1 | Splash | Raven logo, game title, loading bar | Main Menu (auto) | Done |
| 2 | Main Menu | Title, subtitle, Play, Settings, Quit | Game Play, Settings | Done |
| 3 | Settings | Volume slider, music toggle, quality dropdown, Back | Main Menu / Pause | Done |
| 4 | Game Play | Feather counter, timer, lives, level number, Pause button | Pause, Game Over / Win | Done |
| 5 | Pause | Resume, Settings, Main Menu | Game Play, Settings, Main Menu | Done |
| 6 | Game Over / Win | Result, feathers, score, Restart, Main Menu | Game Play, Main Menu | Done |

**Status:** Planned / Wireframed / In Unity / Done

## 8. Juice List
| # | Where | Effect | Trigger | DOTween | Status |
|---|---|---|---|---|---|
| 1 | All buttons | Punch scale | Click | DOPunchScale | Done |
| 2 | Main Menu title | Slow breathing | Always (loop) | DOScale + Yoyo | Done |
| 3 | Splash logo | Scale up + fade in | Scene start | DOScale, DOFade | Done |
| 4 | Splash loading bar | Fill, then punch | Scene start / bar full | DOFillAmount, DOPunchScale | Done |
| 5 | Settings panel | Pop + fade in, faster close | Open / Back | DOScale, DOFade | Done |
| 6 | Feather counter | Pop | Feather collected | DOPunchScale | Done |
| 7 | Timer | Shake + colour change | Last 10 seconds | DOShakePosition, DOColor | Done |
| 8 | Life icons | Shake + fade out | Life lost | DOShakeRotation, DOFade | Done |
| 9 | Game Over / Win panel | Scale in + fade | Game ends | DOScale, DOFade | Done |
| 10 | Scene changes | Fade to black | Changing scenes | DOFade | Done |
| 11 | Feathers (world) | Float + rotate, pop on pickup | Always / collected | DOMoveY, DORotate, DOScale, DOFade | Done |
| 12 | Player | Squash & stretch | Jump / land | DOScale | Done |
| 13 | Gate | Punch, then glow pulse | All feathers collected | DOPunchScale, DOScale + Yoyo | Done |
| 14 | Banners & hints | Pop in, hold, fade out | Level start / complete, gate opens | DOFade, DOScale | Done |
| 15 | Result score | Counts up, then punches | Result panel opens | DOTween.To, DOPunchScale | Done |

## 9. Playtest
- **Tester:** Fethi Saygılı (my brother). I could not attend the in-class playtest on 17 December, so the game was tested at home: he played from the Splash screen to the end while I watched and took notes without helping.
- **What confused them:** The feather and clock icons in the HUD were too close to their numbers, so the counters were harder to read at a glance.
- **What they liked:** The UI felt consistent with the game's concept (the dark raven forest) and clear about what to do. He found the game easy to play.
- **Other feedback:** The background music felt a little irritating, but it fit the atmosphere of the game.
- **What I changed after the test:** I moved the feather and clock icons away from their numbers so the HUD reads more clearly. I kept the music, because it supports the mood the tester described.

## 10. AI Use
- **Claude (Anthropic):** planning the project; writing C# scripts; generating the placeholder UI/game art (the placeholder UI was later changed by the ones I made),the background image in the game and on the main menu, the wireframe drafts and helping write this README.
- **GitHub Copilot (VS Code):** once made unrequested changes to a script; they were reverted and are not part of the project.

## 11. Credits & Licences
| Asset | Author / Source | Licence |
|---|---|---|
| Mystery Quest font | Font Diner – [Google Fonts](https://fonts.google.com/specimen/Mystery+Quest) | SIL Open Font License 1.1 |
| Spectral font | Production Type – [Google Fonts](https://fonts.google.com/specimen/Spectral) | SIL Open Font License 1.1 |
| DOTween | Demigiant – [dotween.demigiant.com](http://dotween.demigiant.com) | DOTween free licence |
| TextMesh Pro | Unity Technologies | Unity Companion Licence |

