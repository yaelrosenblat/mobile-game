## 2026-11-04 — Choose a hybrid-casual supermarket simulator
**Options:** Simulation, Puzzle game, Hybrid-casual supermarket simulator

**Chose:** Hybrid-casual supermarket simulator: players manage a grocery store by completing short mini-games to restock shelves, satisfy customers, and earn rewards.

**Why:** Combines simple, quick gameplay with long-term progression through leveling up, unlocking products, and expanding the supermarket.

**AI:** Used ChatGPT to help refine the game concept, core loop, meta, goals, and player experience.

**Who:** Yael Rosenblat, Chen Weiss, May Solomon

## 2026-11-19 — Separate save and settings services

**Options:** Access PlayerPrefs directly from gameplay scripts; create separate service interfaces and implementations.

**Chose:** Use `ISaveService` and `ISettingsService` in a dedicated Services assembly, with `PlayerPrefsSaveService` and `PlayerPrefsSettingsService` as their implementations. Bootstrap initializes both services before loading the Home scene.

**Why:** Keeps gameplay code independent of PlayerPrefs, makes saving and settings easier to maintain or replace, and enforces a clear boundary between the Game and Services assemblies.

**AI:** Used ChatGPT to help plan the service architecture and implementation.

**Who:** Yael Rosenblat, Chen Weiss, May Solomon.


## 2026-11-26 — Manage economy values through a configuration service

**Options:** Hardcode economy values (rewards, upgrade prices, and progression numbers) in gameplay scripts; store economy values in a separate configuration asset accessed through a dedicated service.

**Chose:** Use an `EconomyConfig` ScriptableObject to store economy values and an `IConfigService` to provide access to the configuration through `Services.Config.Economy`. Bootstrap initializes the configuration service after the Save service.

**Why:** Keeps economy numbers in one central location instead of spreading them across gameplay scripts. This makes balancing and adjusting the game's economy easier without changing gameplay code. It also keeps the architecture organized by separating configuration data from game logic.

**AI:** Used ChatGPT to help document and explain the configuration service architecture decision.

**Who:** Yael Rosenblat, Chen Weiss, May Solomon.

## 2026-12-03 — Target 30 FPS on mobile

**Chose:** Set `Application.targetFrameRate = 30` in `Bootstrap.Awake()`.

**Why:** For a casual grocery management game, 30 FPS balances visual smoothness with a lower rendering workload. We considered battery use and device temperature when choosing the target.

## 2026-12-10 — Resolve progress conflicts by cloud revision

Each save contains the full grocery progress. The phone stores the cloud write lock it last saw. If the cloud is empty or still has that version, the phone can upload its pending progress. If another device has changed the cloud version, that cloud save wins as a whole. A new installation reads the returning account's cloud save before attempting an upload. A guest and a returning account have separate local saves.

This keeps balances, upgrades and claimed rewards consistent. Adding the two balances could double a reward, and comparing phone clocks could reverse the order of two purchases. For existing cloud data, Unity's write lock rejects an intervening edit between our read and write. The next sync reads again. A revision ID also lets the phone recognize its own write after a lost network acknowledgement and keep subsequent offline edits.
