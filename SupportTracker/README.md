# SupportTracker

A custom script for [Streamer.bot](https://streamer.bot/downloads). 

Automatically tracks subscriptions, gifts, bits, donations and rewards to your channel, creates a JSON to store the data (*UserLogs*), and exports a text file with all users who have surpassed a certain threshold (*SupporterList*). Also allows users to become a 'Supporter' through redeeming a certain channel point reward on Twitch.

### Chat Commands
- !supporter - Checks how close the user is to the threshold, or displays what rank they currently hold in the SupporterList.
- !supportername - Allows users to override their name in the SupporterList, if they want a different name to their Twitch username.
- !updatelogs - Force-updates all JSON files (UserLogs and SupporterList).

## Streamer.bot Action configuration
### Triggers
- Twitch > Subscriptions | Subscription
- Twitch > Subscriptions | Resubscription
- Twitch > Subscriptions | Gift Subscription
- Twitch > Subscriptions | Gift Bomb
- Twitch > Chat | Cheer
- Streamlabs | Donation
- Twitch > Channel Reward | Reward Redemption
- Core > Commands | Command Triggered | !supporter
- Core > Commands | Command Triggered | !updatelogs
- Core > Commands | Command Triggered | !supportername

### Sub-Actions
- Execute Code (SupportTracker.cs)

## About Me
I go by MadChirpy and I'm a indie game developer and content creator. I stream on [Twitch](https://www.twitch.tv/madchirpy), post videos on [YouTube](https://www.youtube.com/@MadChirpy), and I'm currently working on a point-and-click adventure called [Shroud of Gloom](https://store.steampowered.com/app/3453420/Shroud_of_Gloom/).
