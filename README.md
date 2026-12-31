# Little Grocery Store

Team: [Yael Rosenblat] · [Chen Weiss] · [May Solomon] Course: Mobile Game Development, Shenkar

# The game in one sentence

Managing a grocery store. Ensuring the shelves are full and the customers are satisfied

## Milestone 6 — Data flow v2

```mermaid
flowchart TD
    B["Bootstrap: initialize local save and settings"] --> A["UGS development: restore session or anonymous sign-in"]
    A -->|"Authenticated"| C["CloudSaveGameService behind ISaveService"]
    A -->|"Unavailable"| L["Local PlayerPrefs progress"]
    C <-->|"Read and write this player's cache"| L
    C <-->|"Load keys and upload pending changes"| D["Unity Cloud Save: current Player ID"]
    A -->|"After successful sign-in"| R["Remote Config: three economy values"]
    R --> E["ConfigService with ScriptableObject defaults"]
    C --> H["Home and gameplay"]
    L --> H
    E --> H
    H -->|"Progress changes through ISaveService"| L
    H --> F["Account: register or sign in"]
    F -->|"Link guest credentials or authenticate existing account"| A
```

Registration links credentials to the guest's existing Player ID. Signing in to an existing account first finishes outstanding writes, then selects that player's local cache and loads their cloud progress. The home scene reloads so counters display the selected account's values. Passwords are not stored in project files or PlayerPrefs.

Gameplay keys are `coins`, `Level`, `upgrade_level`, and `level_reward_claimed`. Local values and pending-change flags are namespaced by Player ID. An existing cloud-save instance retries pending uploads or failed loads every 15 seconds after connectivity returns.

**Conflict policy:** pending local changes win per key for the selected player; otherwise cloud values win. Missing cloud keys use that player's local value or default. Other players' caches are never merged. See the dated rationale in [DECISIONS.md](DECISIONS.md#2026-12-10--account-linking-and-per-player-progress).

## Assembly Structure

- **Game**: Gameplay, customer systems, UI, and level management.
- **Services**: Save and settings interfaces and their implementations.
- Game references Services.
- Services does not reference Game.

## Startup Flow

1. Open `Assets/Scenes/Bootstrap.unity` with Unity **6000.6.7f1**.
2. Initialize local save and sound settings.
3. Initialize UGS with `SetEnvironmentName("development")`, then restore the cached session or sign in anonymously.
4. If authenticated, select the player's cache and load/synchronize the four gameplay keys through `CloudSaveGameService`.
5. Fetch Remote Config after sign-in. The `EconomyConfig` ScriptableObject supplies defaults when values are unavailable.
6. Initialize `ConfigService` and load `home`. The Account button is created at runtime and displays Player ID, username/password fields and registration/sign-in actions.

## Backend setup

- UGS project: `Little Grocery Store 2026-11-11_14-42-50`.
- Project ID: `abe1b61b-4078-49c4-9c3a-fdfcc33b3c7f`.
- Environment: `development` (explicitly selected in code).
- Enable Cloud Save and the **Username & Password** authentication provider in this same project. The provider was enabled on 2026-12-10.
- Publish the following integer Remote Config keys in `development`:

| Key | ScriptableObject fallback | Purpose |
| --- | --- | --- |
| `coinsPerLevel` | 50 | Level completion reward |
| `dailyGift` | 50 | Configured daily gift amount |
| `customersPerUpgrade` | 1 | Additional customers per upgrade |

Defaults above are declared in `EconomyConfig.cs`; values assigned in the Bootstrap asset take precedence. Do not commit passwords, service-account credentials or secrets.

## Validation

The account harness passed 11 checks for guest linking, account isolation, failed-password recovery, cloud failure, reconnect retry, and writes during an account switch. Run `dotnet run --project Tests/AccountHarness/AccountTests.csproj` with .NET 8. These use test doubles, not real UGS or Android. Chen and Yael confirmed that registration, sign-in with the real Unity services, and progress restoration after Android reinstallation were tested successfully. The demonstration recording is available in the linked Google Drive folder.

Use [ACCOUNT_TESTING.md](ACCOUNT_TESTING.md) for the full device checklist. Acceptance checklist (account and reinstall checks confirmed by the team):

- Player ID remains the same after guest registration and after login to the same account.
- Actual changed progress appears under that Player ID in Cloud Save's `development` environment.
- Airplane-mode launch and play, then reconnect without restarting, synchronizes progress.
- A 30–60 second Android video shows progress, uninstall/reinstall, sign-in and restored progress.

**Known code limitations to verify/address:** if initial UGS sign-in fails during an offline launch, Bootstrap retains a local-only save and its periodic retry currently does not establish a new cloud service. Automatic reconnect is implemented only for an existing cloud-save instance. Also, `dailyGift` is fetched into configuration, but `CoinCounter.AddDailyGift()` still awards a hardcoded 10 coins. These are not marked as passed by the automated account tests.

## Android reinstall demonstration

[Android reinstall demonstration — Google Drive folder](https://drive.google.com/drive/folders/1k57BCvJ6e4ov_IePypr04VIKmCINtS_7)



Show the same Player ID and changed gameplay values before uninstall and after reinstall/sign-in. Keep the password private. Confirm cloud synchronization before uninstalling.

## Submission

One team member submits the team name and repository URL on Moodle. The submission branch is **`milestone-6`**. Deadline: **2026-12-10 at 23:59 (Israel time)**; do not commit to this branch after the deadline. Every contributor commits under their own identity.

## Economy Sheet

Our economy configuration includes:
- Level completion rewards
- Daily gifts
- Upgrade costs and progression
- Customer capacity upgrades

[View Little Grocery Store Economy Sheet](https://docs.google.com/spreadsheets/d/11UQHof8FsOIq1-wzbGSrVRxJUgRclG8tPhEiRDfmBps/edit?usp=sharing)

Economy balance check: Yes
Economy progression check: Yes

## Milestone 8 — Mobile lifecycle, reminders, and haptics

### Save Progress on App Backgrounding
The game saves local progress when the application is paused, loses focus, or quits. It also attempts to flush pending cloud-save changes when cloud services are ready.

### Pause on Return
When the player returns to an active level after leaving the app, the game displays the pause screen. The level timer uses `Time.deltaTime`, so background time does not count toward the level duration.

### Return Reminders
The game asks the player "Want a reminder?" before requesting notification permission. Permission is requested only after the player selects Yes.

When an opted-in player leaves the game, one return reminder is scheduled for approximately two hours later, within the 08:00–20:00 awake-hours window. The pending reminder is cancelled when the player returns.

### Haptic Feedback
The game uses `IHapticsService` with an Android implementation using `VibrationEffect`.

Vibration feedback is provided for:
- Claiming a level reward.
- Collecting a daily gift.
- Completing a day.

Players can enable or disable vibration in Settings. The preference is saved locally.

### Documentation
- [PERMISSIONS.md](PERMISSIONS.md) — Android permission documentation.
- [DECISIONS.md](DECISIONS.md) — dated implementation decisions.

### Demonstration Evidence
Add the following evidence before submission:
- A 20–30 second Android video showing progress saved after swiping the game away and reopening it.
- A screenshot of the delivered return reminder notification.
- Evidence of the pause screen appearing when returning to an active level.
- Evidence of Android vibration feedback and the Settings toggle.

## Milestone 9 — Rewarded ad

Start from Bootstrap. On the home screen, **FREE COINS** offers 10 coins for watching a Google test ad. The Editor simulates a reward immediately. The Android build uses the Google Mobile Ads SDK.

[Watch the Android rewarded ad demo (10 to 20 coins)](https://drive.google.com/file/d/1zqkZ4V5INtMyLwF3GJnozr0100BgE8Y8/view?usp=drivesdk)

### Android checks

1. Build from a clean checkout on a second computer. Launch on a phone and note the balance. The button should stay disabled until the ad is ready.
2. Tap **FREE COINS** and complete the test ad. The balance should increase by exactly 10 once. Wait for the next ad to load and check that the button becomes available again.
3. If the ad allows an early exit, close before earning the reward and confirm that the balance stays unchanged.

See [Integration](INTEGRATION.md), [Placement decision](DECISIONS.md) and [Android permissions](PERMISSIONS.md).
