# Little Grocery Store

Team: [Yael Rosenblat] · [Chen Weiss] · [May Solomon] Course: Mobile Game Development, Shenkar

# The game in one sentence

Managing a grocery store. Ensuring the shelves are full and the customers are satisfied

## Milestone 6

Open the project with Unity **6000.5.5f1**. Start at **Bootstrap**. On the Home screen, **Collect gift** changes the actual coin balance. **Settings** shows the Player ID, cloud status, and account controls. **Create account** links the current guest and its progress. **Sign in** opens the returning player's own save.

### Data flow v2

```mermaid
flowchart TD
    Bootstrap --> Local["Read last player's local save"]
    Local --> Auth{"UGS sign-in in development"}
    Auth -->|Available| Identity["Select player by ID"]
    Auth -->|Offline or slow| Play["Home and gameplay"]
    Identity --> Sync["Compare local and cloud revisions"]
    Identity --> Config["Fetch Remote Config over economy defaults"]
    Sync <--> Cloud["Cloud Save player data"]
    Sync --> Play
    Config --> Play
    Play -->|Reward, level or purchase| Save["ISaveService"]
    Save -->|Write immediately| Cache["PlayerPrefs on device"]
    Cache -->|Reconnect or pending edits| Sync
    Play -->|Link guest or sign in| Identity
```

The Game assembly uses Services for progress, settings and economy values. Each device keeps a save per Player ID. The first signed-in guest inherits existing Milestone 5 progress. Coins, level, upgrade level and the reward-claimed flag travel together in a single Cloud Save item. Sound remains a device preference. Bootstrap starts a sign-in attempt before Home and gives it four seconds before allowing local play. A later successful restore refreshes the visible progress.

### Team cloud setup

The committed project settings point to the **yael-rosenblat** organization. In the linked Unity project:

1. Confirm the **development** environment exists and enable Cloud Save for the project.
2. In **Services > Authentication > Configure**, add and save the **Username & Password** provider if it is missing.
3. In **Services > Deployment**, choose **development** and deploy `Assets/GroceryEconomy.rc`. If keys already exist for the team, review the proposed changes before deploying. The game's ScriptableObject supplies per-key defaults.

| Remote Config integer | Default | Used by |
| --- | ---: | --- |
| `coinsPerLevel` | 50 | End-of-day reward |
| `dailyGift` | 50 | Collect gift on Home |
| `upgradeBaseCost` | 100 | Upgrade purchase price |

### Android verification and reinstall video

- **Remote Config.** Change one integer in development, restart the game online and check the corresponding reward or price. The installed build stays the same.
- **Offline.** Open the game in airplane mode, collect a gift and restart while still offline. Check the balance, reconnect, then wait for **Cloud up to date** in Settings.
- **Reinstall video (30–60 seconds).** Create an account, collect a gift, show the balance and wait for **Cloud up to date**. Uninstall the app and reinstall the same APK. Open Settings, sign in to that account and show the matching Player ID and restored balance. Keep the password off camera.
- **Video link:** Pending the team's Android recording.

## Economy Sheet

Our economy configuration includes:
- Level completion rewards
- Daily gifts
- Upgrade costs and progression
- Customer capacity upgrades

[View Little Grocery Store Economy Sheet](https://docs.google.com/spreadsheets/d/11UQHof8FsOIq1-wzbGSrVRxJUgRclG8tPhEiRDfmBps/edit?usp=sharing)

Economy balance check: Yes
Economy progression check: Yes