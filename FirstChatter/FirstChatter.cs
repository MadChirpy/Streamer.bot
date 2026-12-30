using System;
using System.Collections.Generic;
using Streamer.bot.Common.Events;

public class CPHInline
{
    private string[] ignoredChatters = { "MadChirpy", "BotChirpy", "Streamlabs" };
    private bool debugLogsInChat = false;

    public bool Execute()
    {
        // Get the EventType for the current action.
        EventType eventType = CPH.GetEventType();

        // Check which event triggered, act accordingly.
        switch (eventType)
        {
            case EventType.StreamerbotStarted:
                Reset();
                break;
            case EventType.CommandTriggered:
                CheckCommand();
                break;
            default:
                GetFirstChatter();
                break;
        }

        return true;
    }

    private void CheckCommand()
    {
        string command = args["command"].ToString();

        switch (command)
        {
            case "!resetearlybirds":
                Reset();
                break;
            case "!earlybirds":
                ShowLeaderboard();
                break;
            case "!earlybird":
                CheckUserFirsts();
                break;
            case "!addearlybird":
                AddEarlyBirdScore();
                break;
            case "!removeearlybird":
                RemoveEarlyBirdScore();
                break;
            default:
                CPH.SendMessage("Command not recognized.");
                break;
        }
    }

    private void Reset()
    {
        CPH.ResetFirstWords();
        CPH.SetGlobalVar("EarlyBirdCount", 0);
        //CPH.SetGlobalVar("FirstChatterArrived", false);
    }

    private void GetFirstChatter()
    {
        string user = args["user"].ToString();
        int earlyBirdCount = CPH.GetGlobalVar<int>("EarlyBirdCount") + 1;
        bool isAlreadyFirst = CPH.GetTwitchUserVar<bool>(user, "IsFirstToday", false);

        if (IsUserIgnored(user) || earlyBirdCount >= 4 || isAlreadyFirst) {  return; }

        // Set this user as a first chatter this session
        CPH.SetTwitchUserVar(user, "IsFirstToday", true, false);

        CPH.SetGlobalVar("EarlyBirdCount", earlyBirdCount);

        int firstChats = CPH.GetTwitchUserVar<int?>(user, "FirstChats") ?? 0;
        firstChats++;

        CPH.SetTwitchUserVar(user, "FirstChats", firstChats);

        string times = firstChats == 1 ? "time" : "times";
        int rank = GetUserRank(user);

        string ordinalNumber = "first";
        if (earlyBirdCount == 2)
        {
            ordinalNumber = "second";
        }
        else if (earlyBirdCount == 3)
        {
            ordinalNumber = "third";
        }

        CPH.SendMessage($"{user} was the {ordinalNumber} one to arrive! They have been an early bird {firstChats} {times} (rank #{rank})! madchiGG", true, true);
    }

    private int GetUserRank(string user)
    {
        List<UserVariableValue<int>> userVarList = CPH.GetTwitchUsersVar<int>("FirstChats", true);
        userVarList.Sort((a, b) => b.Value.CompareTo(a.Value));

        for (int i = 0; i < userVarList.Count; i++)
        {
            if (userVarList[i].UserName == user)
            {
                return i + 1;
            }
        }

        return 0;
    }

    private bool IsUserIgnored(string user)
    {
        foreach (string ignoredUser in ignoredChatters)
        {
            if (ignoredUser == user)
                return true; // User is ignored
        }
        return false; // User is not ignored
    }

    private void ShowLeaderboard()
    {
        List<UserVariableValue<int>> userVarList = CPH.GetTwitchUsersVar<int>("FirstChats", true);
        userVarList.Sort((a, b) => b.Value.CompareTo(a.Value));
        string leaderboard = "madchiGG Top Early Birds 🐤 ";

        int count = 5;

        if (userVarList.Count <= 4)
        {
            count = userVarList.Count;
        }

        for (int i = 0; i < count; i++)
        {
            string displayName = userVarList[i].UserName;
            int value = userVarList[i].Value;
            leaderboard += $"{i + 1}. {displayName} ({value}) 🐤 ";
        }

        CPH.SendMessage(leaderboard);
    }

    private void CheckUserFirsts()
    {
        string userName = args["user"].ToString();
        int firstChats = CPH.GetTwitchUserVar<int?>(userName, "FirstChats") ?? 0;
        string times = firstChats == 1 ? "time" : "times";

        if (firstChats == 0)
        {
            CPH.SendMessage($"{userName} has never been an early bird.");
            return;
        }

        int rank = GetUserRank(userName);
        string rankString = firstChats != 0 ? $" (ranked #{rank})" : "";
        CPH.SendMessage($"{userName} has been an early bird {firstChats} {times}{rankString}.");
    }

    private void AddEarlyBirdScore()
    {
        ChangeEarlyBirdScore(true);
    }

    private void RemoveEarlyBirdScore()
    {
        ChangeEarlyBirdScore(false);
    }

    private void ChangeEarlyBirdScore(bool doIncrement)
    {
        string user = args.ContainsKey("input0") ? args["input0"].ToString() : null;

        if (string.IsNullOrWhiteSpace(user))
        {
            CPH.SendMessage("Error: Missing user parameter. Usage: !addearlybird <username>");
            return;
        }

        int firstChats = CPH.GetTwitchUserVar<int?>(user, "FirstChats") ?? 0;

        firstChats = (doIncrement) ? firstChats + 1 : firstChats - 1;

        CPH.SetTwitchUserVar(user, "FirstChats", firstChats);

        string times = firstChats == 1 ? "time" : "times";
        int rank = GetUserRank(user);

        string value = (doIncrement) ? "+1" : "-1";
        CPH.SendMessage($"Added {value} score to {user}, they have now been an early bird {firstChats} {times} (rank #{rank})!");
    }
}