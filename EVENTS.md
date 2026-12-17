# Little Grocery Store — event plan

Create these custom events in Event Manager in **development**. Except for day_started and day_completed, each event below includes `player_level` (Integer), the saved level at the time of the action. Parameters below are additional. Names are case-sensitive. Send only with consent.

| Event | Additional parameters | Trigger | Question |
| --- | --- | --- | --- |
| game_started | session_id (String) | Online bootstrap after loading progress | At which level do players enter? |
| config_assigned | assignmentId (String), coins_per_level (Integer) | Fresh Remote Config response with a nonempty assignment ID | Which reward was served for this assignment? |
| day_started | day_number (Integer) | DayManager starts the timer | How many players enter gameplay? |
| day_completed | day_number (Integer), success (Boolean), duration_seconds (Float) | Day timer expires once. Success means the timer completed | How many players stay until the end? |
| daily_reward_claimed | reward_amount (Integer) | End-of-day coins credited automatically | How often does the end-of-day award reach the balance? |
| level_reward_claimed | reward_amount (Integer) | Level reward credited after the duplicate guard | Which level rewards are actually paid? |
| level_up | None | New level saved | Which levels do players reach? |
| upgrade_purchased | upgrade_cost (Integer) | Successful purchase, after balance and upgrade changes | Do players spend their rewards on upgrades? |
| level_completed | None | Optional legacy CompleteLevel callback only | How often is the legacy completion callback invoked? |

## Funnel — first day

In development, count unique players reaching each step in order within 10 minutes. Allow intervening events such as config_assigned.

1. game_started
2. day_started
3. day_completed
4. daily_reward_claimed

Compare entry to completion and check whether any finished days are missing a payout. The final step is automatic and measures delivery, not a deliberate claim. The optional legacy callback is outside this funnel.
