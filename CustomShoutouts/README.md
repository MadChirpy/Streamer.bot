# CustomShoutouts

A custom script for [Streamer.bot](https://streamer.bot/downloads).
Allows you trigger and manage custom shoutout messages through chat commands, with data saved to a JSON file. This can also be set up to automatically queue shoutouts, to avoid shoutouts being blocked by Twitch's 2 minute shoutout limit.

Consists of two actions:
- CustomShoutouts - Handles the actual shoutouts and the queue.
- ManageCustomShoutouts - Handles adding and removing new custom shoutouts.

### Chat Commands
- !so {username} - Shoutout to user.
- !soadd {username} {message} - Adds or overwrites a custom shoutout.
- !soremove {username} - Removes a custom shoutout.

## Streamer.bot Action configuration
### Triggers: CustomShoutouts
- Core > Commands | Command Triggered | !so

### Sub-Actions: CustomShoutouts
- Send Shoutout (%input0%)
- Execute Code (CustomShoutouts.cs)
- Action Queue Pause State (Shoutouts, Pause)
- Delay for 125000ms
- Action Queue Pause State (Shoutouts, Resume)

### Triggers: ManageCustomShoutouts
- Core > Commands | Command Triggered | !soadd
- Core > Commands | Command Triggered | !soremove

### Sub-Actions: ManageCustomShoutouts
- Execute Code (ManageCustomShoutouts.cs)

## About Me
I go by MadChirpy and I'm a indie game developer and content creator. I stream on [Twitch](https://www.twitch.tv/madchirpy), post videos on [YouTube](https://www.youtube.com/@MadChirpy), and I'm currently working on a point-and-click adventure called [Shroud of Gloom](https://store.steampowered.com/app/3453420/Shroud_of_Gloom/).
