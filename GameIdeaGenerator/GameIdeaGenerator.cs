using System;
using System.Collections.Generic;
using Streamer.bot.Common.Events;

public class CPHInline
{
    private List<string> _phrases = new List<string> 
    {
        "So you want to make a game? Maybe you should try",
        "You need an idea for a game? How about",
        "Okay, hear me out… Imagine",
        "If this is your first game then I’d recommend",
        "Personally, my dream game is",
        "I definitely think you should make",
        "If I was you, I’d make",
        "If you want loads of money then you should make",
        "I just had an idea for a game! What if we made",
        "I heard that it’s really trendy to make",
        "I’m not sure if it would work, but maybe",
        "Everyone knows that real game developers make",
        "GTA6 is nothing compared to a"
    };

    private List<string> _styles = new List<string>()
    {
        "a 1-bit",
        "a 16-bit",
        "a 2D",
        "a 2.5D",
        "a 3D",
        "an anime-style",
        "a cartoony",
        "a cel-shaded",
        "a colorful",
        "a comic book style",
        "a dark",
        "a first-person",
        "a hand-drawn",
        "an isometric",
        "an old school",
        "a pixelated",
        "a realistic",
        "a retro",
        "a sidescrolling",
        "a stylistic",
        "a third-person",
        "a top-down"
    };

    private List<string> _themes = new List<string>()
    {
        "abstract",
        "addictive",
        "arcade",
        "atmospheric",
        "casual",
        "cinematic",
        "classic",
        "competitive",
        "cozy",
        "cute",
        "cyberpunk",
        "dystopian",
        "fantasy",
        "futuristic",
        "gothic",
        "grindy",
        "immersive",
        "linear",
        "lore-rich",
        "lovecraftian",
        "medieval",
        "minimalistic",
        "modern",
        "nonlinear",
        "open-world",
        "philosophical",
        "physics-based",
        "post-apocalyptic",
        "procedurally generated",
        "psychological",
        "mysterious",
        "sci-fi",
        "spooky",
        "steampunk",
        "story rich",
        "surreal",
        "tactical"
    };

    private List<string> _genres = new List<string>()
    {
        "4X",
        "action",
        "adventure",
        "anomaly",
        "ARPG",
        "auto battler",
        "Balatro-like",
        "battle royale",
        "beat ‘em up",
        "boomer-shooter",
        "bullet hell",
        "card",
        "city builder",
        "colony simulator",
        "crafting",
        "creature collector",
        "dating simulator",
        "deckbuilder",
        "deduction",
        "dungeon crawler",
        "escape room",
        "extraction shooter",
        "farming simulator",
        "fast-paced",
        "fighting",
        "hacking",
        "hack-n-slash",
        "horror",
        "idle",
        "incremental",
        "job simulator",
        "JRPG",
        "level-based",
        "life simulator",
        "looter-shooter",
        "metroidbrania",
        "metroidvania",
        "narrative focused",
        "point-and-click",
        "platformer",
        "precision platformer",
        "puzzle",
        "puzzle platformer",
        "rage",
        "racing",
        "real-time",
        "rhythm",
        "roguelike",
        "roguelite",
        "RPG",
        "sandbox",
        "shoot ‘em up",
        "shooter",
        "shop simulator",
        "soulslike",
        "sports",
        "stealth",
        "strategy",
        "survival",
        "survivor-like",
        "text-based",
        "tidy-up",
        "tower defense",
        "twin stick shooter",
        "turn-based",
        "tycoon",
        "typing",
        "visual novel",
        "walking simulator"
    };

    private List<string> _twists = new List<string>()
    {
        "but in virtual reality!", 
        "but it’s also an MMO!",
        "with a fishing mini-game!",
        "but you play as the bad guy!",
        "where you have magic abilities!",
        "but you play as a chicken!",
        "with permadeath!",
        "but you need to decipher an ancient language!",
        "where you play as Metapod!",
        "with a ton of character customization!",
        "with a built-in level editor!",
        "where everything is randomized!",
        "and the goal is to save a princess!",
        "but with really high difficulty!",
        "with multiplayer!",
        "but it’s co-op!",
        "with a huge skill tree!",
        "but set in hell… or Modesto, California.",
        "but it takes place in space!",
        "but it takes place underwater!",
        "with a bunch of microtransactions!",
        "with zombies!, where your choices matter!",
        "with multiple endings!",
        "but it’s like a board game!",
        "with time pressure!",
        "with cats!",
        "with quick-time events!",
        "with pirates!",
        "and you play as a samurai!"
    };

    private int _themeChance = 80;
    private int _secondGenreChance = 50;
    private int _thirdGenreChance = 15;
    private int _twistChance = 30;

    private List<string> _cooldownReplies = new List<string>()
    {
        "I just gave you an idea, was it not good enough? DansGame",
        "I already gave you an idea, go make it now! DansGame",
        "I need some time to figure out a new idea for you... madchiHmm",
        "Come back later, I'll figure something else out for you."
    };

    public bool Execute()
    {
        // Get the EventType for the current action.
        EventType eventType = CPH.GetEventType();

        // Check which event triggered, act accordingly.
        switch (eventType)
        {
            case EventType.CommandTriggered:
                GenerateGameIdea();
                break;
            case EventType.CommandCooldown:
                CooldownReply();
                break;
            default:
                break;
        }


        return true;
    }

    private void GenerateGameIdea()
    {
        string gameIdea = string.Empty;

        // Get a random phrase
        gameIdea += PickARandomString(_phrases);

        // Get a random style
        gameIdea += PickARandomString(_styles);

        // Roll for a random theme
        gameIdea += RandomChanceForString(_themes, _themeChance, string.Empty);

        // Get a random genre
        gameIdea += PickARandomString(_genres);

        // Roll for a random second genre
        gameIdea += RandomChanceForString(_genres, _secondGenreChance, string.Empty);

        // Roll for a random third genre
        gameIdea += RandomChanceForString(_genres, _thirdGenreChance, string.Empty);

        // Add the word game at the end
        gameIdea += " game";

        // Roll for a random twist
        gameIdea += RandomChanceForString(_twists, _twistChance, "!");

        CPH.TryGetArg("msgId", out string messageId);
        CPH.TwitchReplyToMessage(gameIdea, messageId);
    }

    private void CooldownReply()
    {
        string reply = PickARandomString(_cooldownReplies);

        CPH.TryGetArg("msgId", out string messageId);
        CPH.TwitchReplyToMessage(reply, messageId);
    }

    private string RandomChanceForString(List<string> strings, float chance, string defaultString)
    {
        int value = CPH.Between(0, 100);

        if (value < chance)
        {
            return PickARandomString(strings);
        }

        return defaultString;
    }

    private string PickARandomString(List<string> strings)
    {
        int index = CPH.Between(0, strings.Count - 1);

        // If we're picking genres, remove the entry so it can't be picked twice
        if (strings == _genres)
        {
            strings.RemoveAt(index);
        }

        return " " + strings[index];
    }
}