# Android Permissions

This document lists the Android permissions used by Little Grocery Store.

| Permission | Added by | Purpose |
|---|---|---|
| POST_NOTIFICATIONS | Unity Mobile Notifications package | Allows the game to display reminder notifications after the player opts in. |
| VIBRATE | Unity / Android haptics implementation | Allows the game to provide vibration feedback during gameplay. |
| ADS | google | allow google to send ads |

## Permission Timing

- Notification permission is requested only after the player selects "Yes" on the "Want a reminder?" prompt.
- The game does not request notification permission at launch.
- Vibration does not require a runtime permission prompt on Android, but the player can disable it in Settings.
- When the player want to get 10 coins for free and press free coins button.
