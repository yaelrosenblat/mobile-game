# Analytics Event Plan – Little Grocery Shop

## Purpose

The purpose of this event plan is to measure player engagement, mini-game performance, store progression, and daily retention in Little Grocery Shop.

These analytics events will help us understand how players interact with the supermarket, whether they complete mini-games, and how they progress through the game.

## Events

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

**Description:** Triggered when a player receives a Remote Config Game Override assignment.

**Parameters:**
- `assignmentId` – String: Identifier of the Game Override assignment.
- `player_level` – Integer: The player's current level.

**Question answered:** Which Game Override variation was assigned to each player?

## Conversion Funnel

### Mini-Game Engagement Funnel

The funnel measures how players progress through the main gameplay loop.

1. `game_started` – Player starts the game.
2. `minigame_started` – Player starts a mini-game.
3. `minigame_completed` – Player completes a mini-game.
4. `shelf_restocked` – Player successfully restocks a shelf.

**Goal:** Identify where players stop progressing through the main gameplay loop and measure the percentage of players who successfully reach the shelf-restocking stage.

## Analytics Environment

All custom analytics events will be configured and tested in the Unity Gaming Services Event Manager under the `development` environment.