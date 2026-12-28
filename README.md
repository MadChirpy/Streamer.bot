# Custom Streamer.bot Actions

A small collection of hastily written scripts for Streamer.bot.

Download Streamer.bot here: https://streamer.bot/downloads

Note: I made no effort to make these generic, scripts are customized for my channel, so you may have to change certain usernames, values and chat messages yourself.

## Contents
* **SupportTracker** - Automatically tracks subscriptions, gifts, bits, donations and rewards to your channel, creates a JSON to store the data, and exports a text file with all users who have surpassed a certain threshold.
* **FirstViewer** - Announces the first, second and third viewer to arrive in the stream, stores their total values in Streamer.bot's Global Variables, also includes command to see a top 10 leaderboard.

## Known Issues
**SupportTracker:**
- The 'Cheer' notification announces bits as dollar values (i.e. 2 bits are announced as 0.02 bits), but it still tracks everything properly behind the scenes.
- If a viewer subscriber X months in advance, it will add values for all months immediately, but also for the following resubscriptions, it's basically a loophole for "extra points", whoops.

**FirstViewer:** 
- Only tracks chat messages, other notification such as channel point redeems and subscriptions are not recognized yet. 

## About Me
I go by MadChirpy and I'm a indie game developer and content creator. I stream on [Twitch](https://www.twitch.tv/madchirpy), post videos on [YouTube](https://www.youtube.com/@MadChirpy), and I'm currently working on a point-and-click adventure called [Shroud of Gloom](https://store.steampowered.com/app/3453420/Shroud_of_Gloom/).
