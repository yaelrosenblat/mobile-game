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


## 2026-12-10 — Account linking and per-player progress

**Chose:** Link a guest to username/password credentials without replacing the Player ID. Keep local progress and dirty flags under each Player ID. Finish active cloud operations before changing accounts.

**Conflict rule:** For the selected player, locally dirty keys win; otherwise downloaded cloud keys win. Missing cloud keys use that player's local value or default. Never merge another player's cache. Clear a dirty flag only after successful upload of the same current value.

**Why:** Preserve guest progress on registration and prevent an unrelated guest or previous account from overwriting progress restored after reinstall. This retains the team's existing per-key policy; simultaneous multi-device edits are not transactionally resolved.

**AI:** Chen used ChatGPT to implement the account integration and prepare automated test doubles. Unity/device acceptance checks are documented separately and remain pending.

**Who:** Chen Weiss.




## 2026-12-17 — Test economy rewards using a Remote Config Game Override

**Options:** Keep the coins earned per level fixed at 50; increase the reward to 75 for all players; use a Game Override to compare two player groups.

**Chose:** Use a Unity Remote Config Game Override in the `development` environment with the existing `coinsPerLevel` key. The control group receives 50 coins per level, while the treatment group receives 75 coins per level. The intended audience allocation is 50% control and 50% treatment.

**Why:** The experiment allows the team to evaluate whether increasing level rewards encourages players to continue playing, complete more mini-games, and progress further through the supermarket simulator. Using separate groups makes it possible to compare player behavior without changing the reward for everyone.

**Success metric:** Average number of mini-games completed per player.

**Guard metric:** Mini-game completion rate must not decrease by more than 5 percentage points compared with the control group.

**AI:** Used ChatGPT to help plan the Remote Config experiment, define the metrics, and document the decision.

**Who:** Yael Rosenblat, Chen Weiss, May Solomon.


## 2026-12-29 — Mobile reminders, notification permission, and haptics

**Options:** Request notification permission at launch; request permission only after the player opts in; do not use notifications.

**Chose:** Ask the player "Want a reminder?" and request Android notification permission only if the player selects "Yes". If the player selects "No", do not request permission.

**Reminder rule:** When a player who opted in leaves the game, schedule one return reminder for approximately two hours later. Deliver reminders only during awake hours (08:00–20:00). If the calculated reminder time falls outside those hours, schedule it for 10:00 the following day. Cancel the scheduled reminder when the player returns to the game.

**Notification text:** "Your store is waiting! Come back and play."

**Frequency:** At most one pending reminder at a time. A new background session replaces the previous pending reminder.

**Haptics:** Use an `IHapticsService` with an Android implementation using `VibrationEffect`. Provide vibration feedback for level rewards, daily gifts, and day completion. Allow players to disable vibration in Settings.

**Why:** Permission is requested only after an explicit player choice, reminders encourage players to return without sending repeated notifications, and haptics provide feedback while allowing players to control the experience.

**AI:** Used ChatGPT to help implement and document mobile notifications, permission timing, and haptic feedback.

**Who:** Yael Rosenblat, Chen Weiss, May Solomon.

## 2026-12-31 — Optional rewarded ad on the home screen

**Decision**

Players can tap **FREE COINS** on the home screen to watch a test ad for 10 coins. The button stays disabled until an ad is ready. Closing an ad without earning the reward leaves the balance unchanged.

**Reason**

Players can see the coin balance before and after watching. Placing the offer between rounds keeps it out of timed gameplay and lets players start the next round even when no ad is available.

**AI assistance**

ChatGPT helped review the retry and reward logic and document the integration.
