# Android permissions — Little Grocery Store

The merged manifest in milestone-9.apk (com.team10.littlegrocerystore, version 1.0) requests these 12 permissions. The APK confirms the names. The source column identifies the project declarations and likely library contributors. Shared permissions can come from several libraries, and exact dependency attribution requires the Gradle manifest merger report.

| Permission | Source or contributor | Purpose |
|---|---|---|
| `android.permission.VIBRATE` | Game manifest | Provides haptic feedback for rewards, daily gifts and day completion. Players can disable it in Settings. |
| `com.google.android.gms.permission.AD_ID` | Game manifest for Google Mobile Ads | Allows access to the Android advertising ID when available. |
| `android.permission.INTERNET` | Google Mobile Ads and Unity online services | Downloads ads and connects to game services. |
| `android.permission.ACCESS_NETWORK_STATE` | Google Mobile Ads and networking dependencies | Checks connectivity before network requests. |
| `android.permission.ACCESS_ADSERVICES_AD_ID` | Google Mobile Ads dependencies | Allows advertising ID access through Android AdServices. |
| `android.permission.ACCESS_ADSERVICES_ATTRIBUTION` | Google Mobile Ads dependencies | Supports attribution of conversions to ads. |
| `android.permission.ACCESS_ADSERVICES_TOPICS` | Google Mobile Ads dependencies | Allows eligible ad requests to use interest topics where supported. |
| `com.android.vending.BILLING` | Google Play Billing dependency | Supports Play purchase flows. The rewarded ad costs no money. |
| `android.permission.WAKE_LOCK` | Background work dependencies such as AndroidX WorkManager | Allows scheduled work to keep the CPU awake briefly. |
| `android.permission.FOREGROUND_SERVICE` | Background work dependencies such as AndroidX WorkManager | Supports running eligible long tasks in a foreground service. |
| `com.team10.littlegrocerystore.DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION` | AndroidX Core | Protects internal broadcast receivers. The app both declares and requests this signature permission. |
| `android.permission.POST_NOTIFICATIONS` | Unity Mobile Notifications | Displays return reminders after the player opts in. |

## Player choices

The game requests notification permission only after the player selects **Yes** on **Want a reminder?** Vibration needs no runtime prompt. Tapping **FREE COINS** starts a ready test ad. The reward callback grants 10 coins. The tap does not request an Android permission.
