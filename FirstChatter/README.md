# FirstChatter

A custom script for [Streamer.bot](https://streamer.bot/downloads).
Announces the first, second and third viewer to arrive in the stream, tracks their total amount of "Firsts" in Streamer.bot's Global Variables, also includes commands for viewers to see their total and rank, or a top 5 leaderboard.

### Chat Commands
- !resetearlybird - Resets the current session.
- !earlybird - Displays users total and rank.
- !earlybirds - Displays the top 5 leaderboard in chat.
- !addearlybird {user} - Manually increments a viewer's score by 1.
- !removeearlybird {user} - Manually decrements a viewer's score by 1.

## Streamer.bot Action configuration
### Triggers
- Core | Streamer.bot Started
- Twitch > Chat | First Words
- Twitch > Chat | Watch Streak | Any
- Twitch > Chat | Cheer | Any
- Twitch > Channel Reward | Reward Redemption | Any
- Twitch > Subscriptions | Subscription | Any
- Twitch > Subscriptions | Resubscription | Any
- Twitch > Subscriptions | Gift Subscription | Any
- Core > Commands | Command Triggered | !resetearlybird
- Core > Commands | Command Triggered | !earlybird
- Core > Commands | Command Triggered | !earlybirds
- Core > Commands | Command Triggered | !addearlybird
- Core > Commands | Command Triggered | !removeearlybird

### Sub-Actions
- Execute Code (FirstChatter.cs)

## About Me
I go by MadChirpy and I'm a indie game developer and content creator. I stream on [Twitch](https://www.twitch.tv/madchirpy), post videos on [YouTube](https://www.youtube.com/@MadChirpy), and I'm currently working on a point-and-click adventure called [Shroud of Gloom](https://store.steampowered.com/app/3453420/Shroud_of_Gloom/).
