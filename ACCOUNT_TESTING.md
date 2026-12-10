# Username/password accounts — Chen

Implementation based on milestone-6 commit 592815d. Developed with ChatGPT assistance.

## Setup
- Open with Unity 6000.6.7f1. No Android module is needed for Editor checks.
- In the linked Unity project, enable Authentication > Username & Password. Do not put credentials in Git.
- Start from Bootstrap; the account form is installed automatically on the home scene. No manual Inspector wiring is required.
- Use the Account button at the upper left. Existing Settings remains available.

## Manual acceptance checks (pending)
1. Play online, record Player ID and coins, create a new username/password. ID and progress must remain the same.
2. Sign in to that account after restarting. Confirm the same ID and progress.
3. Try an incorrect password. A clear error must appear; the original account and its progress must remain selected.
4. Sign in to another existing account. Confirm its own progress, not the previous account's coins.
5. Change progress offline for an already initialized account. Reconnect and wait for the 15-second sync retry. Confirm the correct player's values in Cloud Save.
6. On Android, register, make progress, and confirm cloud sync. Record username, Player ID and coins privately. Uninstall/reinstall; sign in using the same credentials and verify the same ID and values. Yael records the required 30–60 second video and adds its link to README.
7. Check portrait layout, password masking, keyboard entry, and all buttons on the device.

## Scope and safeguards
Registration links the anonymous player using AddUsernamePasswordAsync, preserving Player ID. Login selects a separate per-player local cache before fetching cloud data. Pending writes are drained before switching authentication. Old service instances cannot upload into a new session. Passwords are only supplied to the authentication SDK, never logged or stored in PlayerPrefs. Authentication is compiled for Editor and Android without custom scripting symbols.

The existing per-key conflict policy is retained: pending local changes win for that player; otherwise cloud values win. This is not cross-device transactional conflict resolution. Legacy unscoped progress migrates only once to the automatically restored initial player.

## Automated checks
Run `dotnet run --project Tests/AccountHarness/AccountTests.csproj` with .NET 8. The harness compiles the actual authentication and save implementation against lightweight test doubles. It verifies 11 account-isolation, recovery and in-flight-save cases. These checks passed during preparation. They do not compile the Unity UI or validate real Unity services, package resolution, or Android. Manual checks above remain pending.

Official API reference: https://docs.unity.com/en-us/authentication/platform-signin/username-password
