# Garden — CrazyGames Basic Launch roadmap

**Planning snapshot · 23 December 2026 · Desktop WebGL**

The goal is a relaxing puzzle game where every solved board helps a garden grow. Start with the existing 50 levels. Make the first minute easy to understand, make each move feel rewarding, and give players a reason to return.

**Next up — Phase 2 verification.** Check the desktop release in CrazyGames Preview and review asset rights before submission.

## Progress

| Phase | Area | Status | Priority |
| --- | --- | --- | --- |
| 1 | Startup and onboarding | Complete locally | Critical |
| 2 | CrazyGames compliance | Partial · local tests passed | Critical |
| 3 | Gameplay feedback | Partial | Very high |
| 4 | Level balance and hints | Partial | Very high |
| 5 | Garden progression and retention | Pending | High |
| 6 | UI and visual polish | Partial | High |
| 7 | Performance and testing | Partial | Critical |
| 8 | Publishing and marketing | Pending | Critical |

**1 complete locally, 5 partial, 2 pending.** Seven phases have work remaining. Recommended order after Phase 1 is **2 → 3 → 4 → 6 → 5 → 7 → 8**.

The Phase 1 and Phase 2 results below come from local desktop builds. Update the table and checklists as work lands, and link the implementation commits and test results.

## Phase 1 — Startup and onboarding

- [x] Open the first puzzle directly and resume the highest unlocked level on return.
- [x] Simplify the first five levels and add skippable animated hand guidance.
- [x] Save progress and allow play while the SDK initializes or is unavailable.
- [x] Produce a desktop WebGL release with the CrazyGames builder.
- [x] In local Chrome with the SDK blocked, complete level 1 and reload into level 2.

The local release contained 19 files totaling 31.5 MB, including alternative textures. The estimated desktop download was 18.6 MB. Measure the actual cold download in Preview. The local test did not verify live SDK events or all 50 levels.

## Phase 2 — CrazyGames compliance

- [x] Replace the local fixed 960 × 600 canvas with a responsive Unity WebGL template. Remove the Unity footer, extra fullscreen button and white borders.
- [x] Test local Chrome and Edge at 800 × 450, 907 × 510, 1280 × 720 and 1920 × 1080. Inspect the first puzzle, completion panel and home screen at 800 × 450.
- [x] Check startup, restart, completion, reload into level 2 and return home. Chrome used a delayed SDK test double to check start/stop ordering. Edge blocked the SDK. Neither test served ads.
- [x] Pause audio on focus loss, restore it appropriately and persist master mute across reloads. Local checks used synthetic blur/focus events and sampled Web Audio output.
- [x] Verify relative loader and asset paths and release limits. The build contains 7 files totaling 31,457,299 bytes. The desktop files excluding the report and alternate ASTC data total 18,582,971 bytes.
- [ ] In CrazyGames Preview, check all screens for legible English text (minimum 11 px at 800 × 450), clipping, unwanted prompts and real tab switching.
- [ ] Verify live GameplayStart when the board is playable, GameplayStop when play ends, ad-disabled transitions and the measured initial download ≤ 50 MB.
- [ ] Review originality, asset rights, age suitability and cross-promotion rules.

The SDK is optional for Basic Launch. Garden already integrates it. Monetization is disabled during Basic Launch. Desktop is the first target. Revisit touch controls and the 20 MB mobile homepage download limit before enabling mobile.

CrazyGames [uses its own Unity loader](https://docs.crazygames.com/resources/optimization-tips/). The project's HTML template controls the local preview. Keep required game behavior inside Unity.

### Repeat the desktop checks

Build with **WildBloom → Build CrazyGames Desktop**. Use Node.js, Python 3.9+, Chrome and Edge. From the project root, install the test dependency once and start the loopback server.

```sh
npm install --prefix Tests/WebGL --no-save --no-package-lock playwright-core@1.66.1
python Tests/WebGL/serve.py
```

Run these commands in a second terminal at the project root. The tests use fresh browser sessions and save screenshots under `Builds/phase2-*.png`. Stop the server with Ctrl+C after testing.

```sh
node Tests/WebGL/phase2.mjs chrome
node Tests/WebGL/phase2.mjs msedge
```

## Phase 3 — Gameplay feedback

- [ ] Highlight the selected number and valid next tiles. Show how many tiles remain.
- [ ] Keep fast drags smooth. Give invalid moves a gentle shake and a quiet sound.
- [ ] Pair grass growth with small leaf effects and ascending notes. Bloom completed regions in sequence.
- [ ] Celebrate a solved board with a brief flower wave or butterflies. Reserve golden sparkles for three stars.
- [ ] Keep feedback subtle and make the next puzzle available quickly.

## Phase 4 — Level balance and hints

| Levels | Proposed chapter | Focus | Target time per puzzle |
| --- | --- | --- | --- |
| 1–3 | Spring Meadow | Learn the rules | 10–20 seconds |
| 4–10 | Spring Meadow | Build confidence | 20–40 seconds |
| 11–20 | Rose Garden | Plan paths | 30–60 seconds |
| 21–30 | Butterfly Valley | Work in tight spaces | 45–90 seconds |
| 31–40 | Enchanted Forest | Plan several moves ahead | 1–3 minutes |
| 41–50 | Moonlight Garden | Master the mechanics | 1–3 minutes |

- [ ] Record a valid solution for every level. Remove repetitive layouts and smooth sudden difficulty jumps.
- [ ] Add one-step undo, optional hints and contextual help when stuck. Keep restarts unlimited.
- [ ] Test star scoring against real play. The current three-star allowance is up to three times the calculated perfect move count.
- [ ] Use playtest observations to adjust the proposed times and scoring.

## Phase 5 — Garden progression and retention

- [ ] Prototype a personal garden with visible progress and saved unlocks. Award decorations for first clears.
- [ ] Test a daily puzzle after the garden loop works.
- [ ] Consider collectible flowers, personal bests, chapter rewards and optional achievements after feedback.

| Level cleared | Proposed garden reward |
| --- | --- |
| 1 | First flower |
| 3 | Butterfly |
| 5 | Flower pot |
| 10 | Fountain |
| 20 | Rose arch |
| 30 | Small pond |
| 40 | Fireflies |
| 50 | Fully restored garden |

## Phase 6 — UI and visual polish

- [ ] Preserve the grass and wooden borders. Enlarge the board where space permits.
- [ ] Show level number and chapter progress. Make undo, hints and restart easy to distinguish.
- [ ] Add hover and press feedback. Keep controls clear of the puzzle.
- [ ] Show earned stars, personal bests and garden rewards on completion. Prioritize Next Level and keep replay accessible.
- [ ] Explore a garden path for level selection with clear locked, available and completed states.

## Phase 7 — Performance and testing

- [ ] Measure cold load time and transferred bytes in Preview. Target under 5 seconds, 15–18 MB initially, stable 60 FPS on the test desktop and transitions under one second. Record device and network conditions.
- [ ] Complete all 50 levels, replay earlier puzzles and verify the final completion flow.
- [ ] Test fast drags, pointer release outside the board, restarts during animations and tab switching.
- [ ] Reload mid-puzzle, close and reopen the browser, test missing or damaged saves and verify mute persistence.
- [ ] Check memory during extended play and repeat tests with the SDK available and blocked. Resolve game-breaking bugs.
- [ ] Invite 10–20 first-time players to play without coaching. Record first-move confusion, sticking points, playtime and voluntary continuation.

## Phase 8 — Publishing and marketing

- [ ] Check availability and originality of the working title **Wild Bloom: Garden Puzzle**. Alternatives include Bloom Paths, Flowerbound, Garden Trails, Blossom Grid and Petal Puzzle.
- [ ] Prepare consistent landscape (1920 × 1080), portrait (800 × 1200) and square (800 × 800) covers. Feature a clear numbered board, a partially grown path and bright flowers with minimal text.
- [ ] Record actual gameplay in landscape (16:9) and portrait (2:3) at 1080p. Aim for 15–20 seconds per video and stay within 50 MB each.
- [ ] Verify the description and controls against the final build. Review the portal preview and current requirements before submitting.
- [ ] Track the dashboard during Basic Launch and prioritize fixes where players leave.

**Draft description**

Grow a beautiful garden one puzzle at a time! Drag from numbered tiles to transform empty soil into colorful flowers. Plan your paths carefully, fill every space, and discover increasingly challenging puzzles across 50 levels.

**Draft controls**

Click and drag from a number to grow a path. Click the number to clear its path. Use Restart to try again.

## Measuring success

CrazyGames describes a Basic Launch period of at least 7 days and 500 plays, ending after 21 days if the game has fewer than 500 plays. These benchmarks describe strong performance. They do not guarantee acceptance.

| Metric | CrazyGames benchmark | Garden target |
| --- | --- | --- |
| Average playtime | 10+ minutes | 12–15 minutes |
| Day 1 retention | 10–15% | 15–20% |
| Player conversion | 80%+ | 85%+ |
| Loading time | Under 10 seconds | Under 5 seconds |
| Initial download | Below 20 MB | 15–18 MB |

Defer monetization, lives, currencies, mandatory accounts, timers, multiplayer and large level expansions. Test the core puzzles first.

## Official references

Recheck these pages before submission because platform requirements can change.

- [Basic Launch metrics and duration](https://docs.crazygames.com/resources/basic-launch-metrics/)
- [Basic and Full Launch requirements](https://docs.crazygames.com/requirements/intro/)
- [Technical requirements](https://docs.crazygames.com/requirements/technical/)
- [Gameplay requirements](https://docs.crazygames.com/requirements/gameplay/)
- [Quality guidelines](https://docs.crazygames.com/requirements/quality/)
- [Advertisement requirements](https://docs.crazygames.com/requirements/ads/)
- [Cover and preview video specifications](https://docs.crazygames.com/requirements/game-covers/)
