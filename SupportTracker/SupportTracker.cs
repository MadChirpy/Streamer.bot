using System;
using System.IO;
using System.Collections.Generic;
using Streamer.bot.Common.Events;
using Newtonsoft.Json;

public class CPHInline
{
    // Create a Dictionary for the userlogs, testlogs, supporterlist
    private static Dictionary<string, UserData> _userLogs = null;
    private static Dictionary<string, UserData> _testLogs = null;

    // Whether or not the bot will announce events in the chat
    private bool _announceEvents = true; //"User just subscribed!"
    private bool _announceTests = true; //"Test Alert: X"
    private bool _announceErrors = true; //"Error: X not found"

    // Current subscription prices (Prime is considered tier 1).
    private decimal _tier1Sub = 4.99m;
    private decimal _tier2Sub = 9.99m;
    private decimal _tier3Sub = 24.99m;

    // Redemption price increase
    private int rewardCostIncrease = 5000;

    // Support threshold after which the bot will notify the viewer/broadcaster in the chat, set to 0 to disable.
    private decimal threshold = 24.99m;

    public bool Execute()
    {
        // Load existing data and populate the Dictionary.
        LoadData();
        if (_userLogs == null)
        {
            CPH.SendMessage($"Error: UserLogs are corrupted.");
            return true;
        }

        // Get the EventType for the current action.
        EventType eventType = CPH.GetEventType();

        // Check which event triggered, act accordingly.
        switch (eventType)
        {
            case EventType.TwitchSub:
                Sub();
                break;
            case EventType.TwitchReSub:
                Resub();
                break;
            case EventType.TwitchGiftSub:
                GiftSub();
                break;
            case EventType.TwitchGiftBomb:
                GiftBomb();
                break;
            case EventType.TwitchCheer:
                Cheer();
                break;
            case EventType.StreamlabsDonation:
                Donation();
                break;
            case EventType.TwitchRewardRedemption:
                Redemption();
                break;
            case EventType.CommandTriggered:
                string command = args["command"].ToString();
                if (command == "!supporter")
                    CheckUserStatus();
                else if (command == "!updatelogs")
                    UpdateLogs();
                else if (command == "!supportername")
                    SupporterNameOverride();
                break;
            default:
                if (_announceErrors)
                {
                    CPH.SendMessage($"Error: EventType not supported", true, true);
                }
                break;
        }

        // Save the new updated data
        SaveData();

        GenerateSupporterList();
        return true;
    }

    private void Sub()
    {
        // Get appropriate arguments from the event
        string isTest = args.ContainsKey("isTest") ? args["isTest"].ToString() : "False";
        string user = args["user"].ToString();
        string tier = args["tier"].ToString();
        decimal months = 1;
        try
        {
            months = Convert.ToDecimal(args["multiMonthDuration"].ToString());
        }
        catch { }

        // Check if bot should announce in chat
        if (isTest != "True" && _announceEvents)
        {
            if (months <= 1)
            {
                CPH.SendMessage($"{user} just subscribed with {tier}! madchiL", true, true);
            }
            else
            {
                CPH.SendMessage($"{user} subscribed at {tier} for {months} months in advance! madchiL", true, true);
            }
        }
        else if (isTest == "True" && _announceTests)
        {
            if (months <= 1)
            {
                CPH.SendMessage($"Test Alert: {user} just subscribed with {tier}! madchiL", true, true);
            }
            else
            {
                CPH.SendMessage($"Test Alert: {user} subscribed at {tier} for {months} months in advance! madchiL", true, true);
            }
        }

        // Update the userlog
        switch (tier)
        {
            case "tier 1":
            case "prime":
                //add 5.99 to user * months
                UpdateUserLog(user, "Subs", _tier1Sub);
                break;
            case "tier 2":
                //add 9.99 to user * months
                UpdateUserLog(user, "Subs", _tier2Sub);
                break;
            case "tier 3":
                //add 24.99 to user * months
                UpdateUserLog(user, "Subs", _tier3Sub);
                break;
            default:
                if (_announceErrors)
                {
                    CPH.SendMessage("Error: Tier not recognized!", true, true);
                }
                break;
        }
    }

    private void Resub()
    {
        // Get appropriate arguments from the event
        string isTest = args.ContainsKey("isTest") ? args["isTest"].ToString() : "False";
        string user = args["user"].ToString();
        string tier = args["tier"].ToString();

        // Check if bot should announce in chat
        if (isTest != "True" && _announceEvents)
        {
            CPH.SendMessage($"{user} just resubscribed with {tier}! madchiL", true, true);
        }
        else if (isTest == "True" && _announceTests)
        {
            CPH.SendMessage($"Test Alert: {user} just resubscribed with {tier}! madchiL", true, true);
        }

        // Update the userlog
        switch (tier)
        {
            case "tier 1":
            case "prime":
                //add 5.99 to user
                UpdateUserLog(user, "Subs", _tier1Sub);
                break;
            case "tier 2":
                //add 9.99 to user
                UpdateUserLog(user, "Subs", _tier2Sub);
                break;
            case "tier 3":
                //add 24.99 to user
                UpdateUserLog(user, "Subs", _tier3Sub);
                break;
            default:
                if (_announceErrors)
                {
                    CPH.SendMessage("Error: Tier not recognized!", true, true);
                }
                break;
        }
    }

    private void GiftSub()
    {
        // Get appropriate arguments from the event
        string isTest = args.ContainsKey("isTest") ? args["isTest"].ToString() : "False";
        string user = args["user"].ToString();
        string tier = args["tier"].ToString();
        decimal months = Convert.ToDecimal(args["monthsGifted"].ToString());
        string recipient = args["recipientUser"].ToString();

        // Check if bot should announce in chat
        if (isTest != "True" && _announceEvents)
        {
            if (months == 1)
            {
                CPH.SendMessage($"{user} just gifted a {tier} sub to {recipient}! madchiL", true, true);
            }
            else
            {
                CPH.SendMessage($"{user} just gifted a {tier} sub x{months} to {recipient}! madchiL", true, true);
            }
        }
        else if (isTest == "True" && _announceTests)
        {
            if (months == 1)
            {
                CPH.SendMessage($"Test Alert: {user} just gifted a {tier} sub to {recipient}! madchiL", true, true);
            }
            else
            {
                CPH.SendMessage($"Test Alert: {user} just gifted a {tier} sub x{months} to {recipient}! madchiL", true, true);
            }
        }

        // Update the userlog
        switch (tier)
        {
            case "tier 1":
                //add 5.99 * months to user
                UpdateUserLog(user, "Gifts", _tier1Sub * months);
                break;
            case "tier 2":
                //add 9.99 * months to user
                UpdateUserLog(user, "Gifts", _tier2Sub * months);
                break;
            case "tier 3":
                //add 24.99 * months to user
                UpdateUserLog(user, "Gifts", _tier3Sub * months);
                break;
            default:
                if (_announceErrors)
                {
                    CPH.SendMessage("Error: Tier not recognized!", true, true);
                }
                break;
        }
    }

    private void GiftBomb()
    {
        // Get appropriate arguments from the event
        string isTest = args.ContainsKey("isTest") ? args["isTest"].ToString() : "False";
        string user = args["user"].ToString();
        string tier = args["tier"].ToString();
        decimal amount = Convert.ToDecimal(args["gifts"].ToString());

        // Check if bot should announce in chat
        if (isTest != "True" && _announceEvents)
        {
            CPH.SendMessage($"{user} just gifted {amount}x {tier} subs to the community! madchiL", true, true);
        }
        else if (isTest == "True" && _announceTests)
        {
            CPH.SendMessage($"Test Alert: {user} just gifted {amount}x {tier} subs to the community! madchiL", true, true);
        }

        // Update the userlog
        switch (tier)
        {
            case "tier 1":
                //add 5.99 * gifts to user
                UpdateUserLog(user, "Gifts", _tier1Sub * amount);
                break;
            case "tier 2":
                //add 9.99 * gifts to user
                UpdateUserLog(user, "Gifts", _tier2Sub * amount);
                break;
            case "tier 3":
                //add 24.99 * gifts to user
                UpdateUserLog(user, "Gifts", _tier3Sub * amount);
                break;
            default:
                if (_announceErrors)
                {
                    CPH.SendMessage("Error: Tier not recognized!", true, true);
                }
                break;
        }
    }

    public void Cheer()
    {
        // Get appropriate arguments from the event
        string isTest = args.ContainsKey("isTest") ? args["isTest"].ToString() : "False";
        string user = args["user"].ToString();
        decimal bits = Convert.ToDecimal(args["bits"].ToString());
        decimal amount = bits / 100m;

        // Check if bot should announce in chat
        if (isTest != "True" && _announceEvents)
        {
            CPH.SendMessage($"{user} cheered {bits} bits! madchiL", true, true);
        }
        else if (isTest == "True" && _announceTests)
        {
            CPH.SendMessage($"Test Alert: {user} cheered {bits} bits! madchiL", true, true);
        }

        // Add bits / 100 to user
        UpdateUserLog(user, "Cheers", amount);
    }

    private void Donation()
    {
        // Get appropriate arguments from the event
        string user = args["donationFrom"].ToString();
        decimal amount = Convert.ToDecimal(args["donationAmount"].ToString());
        string currency = args["donationCurrency"].ToString();
        string formattedAmount = args["donationFormattedAmount"].ToString();
        string isTest = args.ContainsKey("isTest") ? args["isTest"].ToString() : "False";

        if (isTest != "True")
        {
            CPH.SendMessage($"{user} just donated {formattedAmount}! madchiL", true, true);
        }
        else
        {
            CPH.SendMessage($"Test Alert: {user} just donated {formattedAmount}! madchiL", true, true);
        }

        if (currency == "USD" || currency == "EUR")
        {
            UpdateUserLog(user, "Donations", amount);
        }
    }

    private void Redemption()
    {
        // Get appropriate arguments from the event
        string isTest = args.ContainsKey("isTest") ? args["isTest"].ToString() : "False";
        string user = args["user"].ToString();
        CPH.TryGetArg("rewardId", out string rewardId);
        CPH.TryGetArg("redemptionId", out string redemptionId);

        // Check if they are already a supporter
        bool isSupporter = false;
        string[] supporterList = File.ReadAllLines("SupporterList.txt");
        for (int i = 0; i < supporterList.Length; i++)
        {
            if (supporterList[i] == user)
            {
                isSupporter = true;
                CPH.SendMessage($"{user} is already a Supporter.", true, true);
                RefundRedemption(user, redemptionId, rewardId, false);
                break;
            }
        }
        if (isSupporter)
            return;

        // If they're not already a Supporter, then increase the price, notify the success, update the userlog
        int rewardCost = 0;
        List<TwitchReward> rewardList = CPH.TwitchGetRewards();
        foreach (TwitchReward reward in rewardList)
        {
            if (reward.Id == rewardId)
            {
                rewardCost = reward.Cost;
            }
        }
        rewardCost += rewardCostIncrease;
        CPH.UpdateRewardCost(rewardId, rewardCost);
        CPH.SendMessage($"{user} redeemed 'Name in Credits' and became an official Supporter! The cost has now increased to {rewardCost}.", true, true);
        UpdateRedemption(user, redemptionId, rewardId);
    }

    private void RefundRedemption(string user, string redemptionId, string rewardId, bool lowerCost)
    {
        bool refundSuccess = CPH.TwitchRedemptionCancel(rewardId, redemptionId);
        if (refundSuccess)
        {
            CPH.SendMessage($"{user}'s redemption was refunded.", true, true);
            if (lowerCost)
            {
                int rewardCost = 0;
                List<TwitchReward> rewardList = CPH.TwitchGetRewards();
                foreach (TwitchReward reward in rewardList)
                {
                    if (reward.Id == rewardId)
                    {
                        rewardCost = reward.Cost;
                    }
                }
                rewardCost -= rewardCostIncrease;
                CPH.UpdateRewardCost(rewardId, rewardCost);
                CPH.SendMessage($"The cost has now decreased to {rewardCost}.", true, true);
            }
        }
        else
            CPH.SendMessage($"{user}'s redemption could not be refunded.", true, true);
    }

    private void UpdateLogs()
    {
        foreach (var user in _userLogs.Values)
        {
            user.TotalAmount = user.Subs + user.Gifts + user.Cheers + user.Donations;
        }
        CPH.SendMessage("Logs have been updated.");
    }

    private int GetUserRank(string user)
    {
        // Read the supporter list from the file
        string[] supporterList = File.ReadAllLines("SupporterList.txt");

        // Get the user's NameOverride
        string nameOverride = string.Empty;
        if (_userLogs.ContainsKey(user))
        {
            nameOverride = _userLogs[user].NameOverride;
        }

        // Check if the user is in the supporter list
        int rank = -1;
        for (int i = 0; i < supporterList.Length; i++)
        {
            if (supporterList[i] == user || (nameOverride != string.Empty && supporterList[i] == nameOverride))
            {
                rank = i + 1; // Rank is 1-based
                break;
            }
        }

        // Return rank, if none, returns -1
        return rank;
    }

    private void CheckUserStatus()
    {
        string isTest = args.ContainsKey("isTest") ? args["isTest"].ToString() : "False";
        string user = args["user"].ToString();

        // Check if the SupporterList.txt file exists
        if (!File.Exists("SupporterList.txt"))
        {
            CPH.SendMessage("Error: Supporter list not found. Please generate the supporter list first.");
            return;
        }

        int rank = GetUserRank(user);

        if (rank != -1)
        {
            CPH.SendMessage($"Congratulations, @{user}! You are officially a Supporter (rank #{rank})! Your name will be added to the credits of the game, thank you for your support!");
            if (_userLogs[user].Notified == false && IsOverThreshold(_userLogs[user].TotalAmount))
            {
                _userLogs[user].Notified = true;
            }
        }
        else
        {
            // If the user is not in the supporter list, check their progress
            if (!_userLogs.ContainsKey(user))
            {
                CPH.SendMessage($"@{user} is 0% of the way to becoming a 'Supporter' and getting their name in the credits of 'Shroud of Gloom'!");
            }
            else
            {
                // Calculate their percentage progress toward the threshold
                decimal percent = Math.Min((_userLogs[user].TotalAmount / threshold) * 100, 100);
                CPH.SendMessage($"@{user} is {percent:F2}% of the way to becoming a 'Supporter' and getting their name in the credits of 'Shroud of Gloom'!");
            }
        }
    }

    private void SupporterNameOverride()
    {
        string username = args.ContainsKey("input0") ? args["input0"].ToString() : null;
        string newName = args.ContainsKey("input1") ? args["input1"].ToString() : null;

        if (username == null || newName == null)
        {
            CPH.SendMessage($"Error: Command requires the user key and the name override; use 'clear' to nullify.");
            return;
        }

        if (!_userLogs.ContainsKey(username))
        {
            CPH.SendMessage($"Error: User key cannot be found in the logs.");
            return;
        }

        if (newName == "clear")
        {
            _userLogs[username].NameOverride = null;
            CPH.SendMessage($"Override cleared: {username} will be credited with their username.");
            return;
        }

        _userLogs[username].NameOverride = newName;
        CPH.SendMessage($"Successful override: {username} will now be credited as {newName}.");
    }

    private void UpdateUserLog(string user, string type, decimal amount)
    {
        // Get appropriate arguments from the event
        string isTest = args.ContainsKey("isTest") ? args["isTest"].ToString() : "False";

        Dictionary<string, UserData> logs = isTest == "True" ? _testLogs : _userLogs;

        if (!logs.ContainsKey(user))
        {
            // Initialize the user if they don't exist in logs
            logs[user] = new UserData
            {
                Username = user,
                TotalAmount = 0,
                Subs = 0,
                Gifts = 0,
                Cheers = 0,
                Donations = 0,
                RedemptionId = null,
                RewardId = null,
                Notified = false
            };
        }

        // Update the user data
        switch (type)
        {
            case "Subs":
                logs[user].Subs += amount;
                break;
            case "Gifts":
                logs[user].Gifts += amount;
                break;
            case "Cheers":
                logs[user].Cheers += amount;
                break;
            case "Donations":
                logs[user].Donations += amount;
                break;
            default:
                if (_announceErrors)
                {
                    CPH.SendMessage("Error: Type not supported");
                }
                break;
        }

        logs[user].TotalAmount = logs[user].Subs + logs[user].Gifts + logs[user].Cheers + logs[user].Donations;

        // Check whether to announce and if threshold is enabled
        if (threshold > 0m)
        {
            // Check if the user has not been notified but is over the threshold, if so announce
            if (logs[user].Notified == false && IsOverThreshold(logs[user].TotalAmount))
            {
                AnnounceThresholdReached(user, isTest);
            }
            else if (logs[user].Notified == true && IsOverThreshold(logs[user].TotalAmount))
            {
                AnnounceCurrentRank(user, isTest);
            }
        }
    }

    private void UpdateRedemption(string user, string redemptionId, string rewardId)
    {
        // Get appropriate arguments from the event
        string isTest = args.ContainsKey("isTest") ? args["isTest"].ToString() : "False";

        Dictionary<string, UserData> logs = isTest == "True" ? _testLogs : _userLogs;

        if (!logs.ContainsKey(user))
        {
            // Initialize the user if they don't exist in logs
            logs[user] = new UserData
            {
                Username = user,
                TotalAmount = 0,
                Subs = 0,
                Gifts = 0,
                Cheers = 0,
                Donations = 0,
                RedemptionId = null,
                RewardId = null,
                Notified = false
            };
        }

        logs[user].RedemptionId = redemptionId;
        logs[user].RewardId = rewardId;
    }

    private bool IsOverThreshold(decimal totalAmount)
    {
        if (totalAmount >= threshold)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private void AnnounceCurrentRank(string user, string isTest)
    {
        // Save data first to make sure correct rank is displayed.
        SaveData();
        if (isTest == "True")
        {
            return;
        }
        int rank = GetUserRank(user);
        CPH.SendMessage($"{user} is in the credits as Supporter #{rank}! Thank you for your support! madchiL");
    }

    private void AnnounceThresholdReached(string user, string isTest)
    {
        // Save data first to make sure correct rank is displayed.
        SaveData();

        if (isTest != "True" && _userLogs.ContainsKey(user))
        {
            _userLogs[user].Notified = true;
            CPH.SendMessage($"Congratulations, @{user}! You've reached the Supporter threshold! Your name will now be added to the credits of 'Shroud of Gloom'! Thank you for your support! madchiL");
            // Check if they have redeemed Name in Credits, if so, refund
            if (_userLogs[user].RedemptionId != null)
            {
                RefundRedemption(user, _userLogs[user].RedemptionId, _userLogs[user].RewardId, true);
                UpdateRedemption(user, null, null);
            }
        }
        else if (isTest == "True" && _testLogs.ContainsKey(user))
        {
            _testLogs[user].Notified = true;
            CPH.SendMessage($"Test Alert: Congratulations, @{user}! You've reached the supporter threshold! Your name will now be added to the credits of 'Shroud of Gloom'! Thank you for your support madchiL!");
        }
    }

    private void SaveData()
    {
        try
        {
            if (_userLogs == null)
            {
                CPH.SendMessage($"Error: UserLogs are corrupted.");
                return;
            }

            string isTest = args.ContainsKey("isTest") ? args["isTest"].ToString() : "False";
            string filename = isTest == "True" ? "TestLogs.json" : "UserLogs.json";

            // Save the current data
            string json = JsonConvert.SerializeObject(isTest == "True" ? _testLogs : _userLogs, Formatting.Indented);
            File.WriteAllText(filename, json);

            CPH.LogDebug($"{filename} saved successfully.");
        }
        catch (Exception ex)
        {
            CPH.LogDebug($"Error saving logs: {ex.Message}");
        }
    }

    private void LoadData()
    {
        try
        {
            if (File.Exists("UserLogs.json"))
            {
                string json = File.ReadAllText("UserLogs.json");
                var loadedData = JsonConvert.DeserializeObject<Dictionary<string, UserData>>(json);

                if (loadedData != null)
                {
                    _userLogs = loadedData; // Successfully loaded
                }
                else
                {
                    // If deserialization fails, rename the corrupted file
                    RenameCorruptedFile("UserLogs.json");
                    _userLogs = new Dictionary<string, UserData>();
                    CPH.LogDebug("UserLogs.json was corrupted and renamed.");
                }
            }
            else
            {
                CPH.LogDebug("UserLogs.json not found. Starting with an empty user log.");
                _userLogs = new Dictionary<string, UserData>();
            }

            if (File.Exists("TestLogs.json"))
            {
                string json = File.ReadAllText("TestLogs.json");
                var loadedTestData = JsonConvert.DeserializeObject<Dictionary<string, UserData>>(json);

                if (loadedTestData != null)
                {
                    _testLogs = loadedTestData; // Successfully loaded
                }
                else
                {
                    RenameCorruptedFile("TestLogs.json");
                    _testLogs = new Dictionary<string, UserData>();
                    CPH.LogDebug("TestLogs.json was corrupted and renamed.");
                }
            }
            else
            {
                CPH.LogDebug("TestLogs.json not found. Starting with an empty test log.");
                _testLogs = new Dictionary<string, UserData>();
            }
        }
        catch (Exception ex)
        {
            CPH.LogDebug($"Error loading logs: {ex.Message}");
            _userLogs = null;
            _testLogs = null;
        }
    }

    private void RenameCorruptedFile(string filename)
    {
        try
        {
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            string backupFilename = filename.Replace(".json", $"-Corrupted-{timestamp}.json");
            File.Move(filename, backupFilename);
            CPH.LogDebug($"Renamed corrupted file to: {backupFilename}");
        }
        catch (Exception ex)
        {
            CPH.LogDebug($"Error renaming corrupted file {filename}: {ex.Message}");
        }
    }

    private void GenerateSupporterList()
    {
        var supporterNames = new List<string>();

        foreach (var user in _userLogs.Values)
        {
            if (user.TotalAmount >= threshold || user.RedemptionId != null)
            {
                supporterNames.Add(user.Username);
            }
        }

        // Sort by TotalAmount in descending order (safe check for keys)
        supporterNames.Sort((user1, user2) =>
        {
            if (_userLogs.ContainsKey(user1) && _userLogs.ContainsKey(user2))
            {
                return _userLogs[user2].TotalAmount.CompareTo(_userLogs[user1].TotalAmount);
            }
            return 0; // Fallback to no sorting if keys are missing
        });

        for (int i = 0; i < supporterNames.Count; i++)
        {
            string username = supporterNames[i];
            if (_userLogs.ContainsKey(username) && _userLogs[username].NameOverride != null)
            {
                supporterNames[i] = _userLogs[username].NameOverride;
            }
        }

        // Write the names to a file, one per line
        File.WriteAllLines("SupporterList.txt", supporterNames);
    }

    // User data class
    private class UserData
    {
        public string Username { get; set; }
        public string NameOverride { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Subs { get; set; }
        public decimal Gifts { get; set; }
        public decimal Cheers { get; set; }
        public decimal Donations { get; set; }
        public string RedemptionId { get; set; }
        public string RewardId { get; set; }
        public bool Notified { get; set; }
    }
}
