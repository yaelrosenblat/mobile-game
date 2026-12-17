# Analytics Event Plan – Little Grocery Shop

## Project Overview

The analytics implementation for Little Grocery Shop was completed using Unity Gaming Services Analytics and Remote Config.

The system tracks player engagement, mini-game performance, store progression, daily gameplay activity, and Remote Config assignments.

All custom analytics events were configured in the Unity Dashboard under the `development` environment and integrated into the game through the `IAnalyticsService` interface.

## Implemented Analytics Events

### 1. game_started

**Description:** Triggered when a player starts a game session.

**Parameters:**
- `player_level` – Integer: The player's current level.
- `session_id` – String: Unique identifier for the current session.

**Question answered:** How many players start playing, and at what level do they enter the game?

### 2. minigame_started

**Description:** Triggered when a player starts a mini-game.

**Parameters:**
- `minigame_id` – String: Identifier of the mini-game.
- `player_level` – Integer: The player's current level.

**Question answered:** Which mini-games are players choosing to play?

### 3. minigame_completed

**Description:** Triggered when a player finishes a mini-game, whether successfully or unsuccessfully.

**Parameters:**
- `minigame_id` – String: Identifier of the mini-game.
- `success` – Boolean: Whether the player completed the mini-game successfully.
- `duration_seconds` – Float: Time spent completing the mini-game.

**Question answered:** What percentage of mini-games are completed successfully, and how long do they take?

### 4. shelf_restocked

**Description:** Triggered when a player successfully restocks a product on a supermarket shelf.

**Parameters:**
- `product_id` – String: Identifier of the product.
- `quantity` – Integer: Number of products restocked.

**Question answered:** How actively are players restocking their supermarket shelves?

### 5. level_up

**Description:** Triggered when a player reaches a new level.

**Parameters:**
- `new_level` – Integer: The level the player has reached.
- `xp_total` – Integer: The player's total experience points.

**Question answered:** How quickly are players progressing through the game?

### 6. daily_reward_claimed

**Description:** Triggered when a player claims their daily reward.

**Parameters:**
- `reward_type` – String: Type of reward received (coins, XP, or another prize).
- `reward_amount` – Integer: Amount of the reward received.

**Question answered:** How many players return to the game to collect daily rewards?

### 7. config_assigned

**Description:** Tracks the Remote Config Game Override assignment received by a player.

**Parameters:**
- `assignmentId` – String: Identifier of the Game Override assignment.
- `player_level` – Integer: The player's current level.

**Question answered:** Which Game Override assignment was received by each player?

### 8. day_started

**Description:** Triggered when a new in-game day begins.

**Parameters:**
- `day_number` – Integer: The current in-game day number.

**Question answered:** How many players begin a new in-game day?

### 9. day_completed

**Description:** Triggered when an in-game day finishes.

**Parameters:**
- `day_number` – Integer: The completed in-game day number.
- `success` – Boolean: Whether the day was completed successfully.
- `duration_seconds` – Float: Duration of the in-game day.

**Question answered:** How many players complete their in-game days, and how long does completion take?

## Conversion Funnel

### Daily Player Engagement Funnel

A conversion funnel was configured in the Unity Analytics Dashboard to measure daily player engagement.

The funnel consists of the following events in order:

1. `game_started` – Player starts the game.
2. `day_started` – Player begins an in-game day.
3. `day_completed` – Player completes an in-game day.
4. `daily_reward_claimed` – Player claims the daily reward.

**Goal:** Identify where players stop progressing through the daily gameplay cycle and measure the percentage of players who complete the cycle and claim their rewards.

## Remote Config Game Override

A Game Override was configured in the `development` environment using the existing Remote Config key `coinsPerLevel`.

The experiment compares two configurations:

| Group | coinsPerLevel |
|---|---:|
| Control | 50 |
| Treatment | 75 |

The intended audience allocation is 50% control and 50% treatment.

The purpose of this experiment is to evaluate whether increasing the number of coins earned per level improves player engagement and progression.

The `config_assigned` event is used to track Remote Config assignments.

## Analytics Architecture and Consent

Analytics functionality is implemented through the `IAnalyticsService` interface and the `UnityAnalyticsService` implementation.

Gameplay scripts communicate with the analytics interface rather than calling the Unity Analytics SDK directly.

Analytics data collection is controlled through the consent mechanism initialized by Bootstrap.

This separation keeps analytics code organized and makes the system easier to maintain.

## Analytics Environment and Testing

All custom events were configured in Unity Gaming Services under the `development` environment.

The game was run in Unity to test the analytics integration and verify that gameplay events could be recorded.

The Event Browser and Analytics Funnel were used to inspect analytics data and evaluate player progression.

