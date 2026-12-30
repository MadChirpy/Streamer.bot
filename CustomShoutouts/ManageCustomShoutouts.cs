using System;
using System.IO;
using System.Collections.Generic;
using Streamer.bot.Common.Events;
using Newtonsoft.Json;

public class CPHInline
{
    // Create a Dictionary for the custom shoutouts
    private static Dictionary<string, string> _customShoutouts = null;

    private string _jsonName = "CustomShoutouts.json";

    public bool Execute()
    {
        // Load existing data and populate the Dictionary.
        LoadData();
        if (_customShoutouts == null)
        {
            CPH.SendMessage($"Error: CustomShoutouts are corrupted.");
            return true;
        }

        string command = args["command"].ToString();
        if (command == "!soadd")
        {
            AddCustomShoutout();
        }
        else if (command == "!soremove")
        {
            RemoveCustomShoutout();
        }

        SaveData();

        return true;
    }

    private void AddCustomShoutout()
    {
        CPH.TryGetArg("input0", out string user);
        CPH.TryGetArg("rawInput", out string rawInput);
        string customMessage = rawInput.Substring(user.Length).Trim();

        if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(customMessage))
        {
            CPH.SendMessage("Error: Usage: !soadd {username} {customShoutout}");
            return;
        }

        //if (!_customShoutouts.ContainsKey(user))
        //{
        //    // Initialize the user if they don't exist in logs
        //    _customShoutouts[user] = new StreamerData
        //    {
        //        Username = user,
        //        CustomMessage = string.Empty,
        //    };
        //}

        // Update the custom message
        user = user.ToLower();
        _customShoutouts[user] = customMessage;

        // Notify the update
        CPH.SendMessage($"New custom shoutout has been added for {user}.");
    }

    private void RemoveCustomShoutout()
    {
        string user = args.ContainsKey("input0") ? args["input0"].ToString() : null;

        if (string.IsNullOrWhiteSpace(user))
        {
            CPH.SendMessage("Error: Usage: !soremove {username}");
            return;
        }

        // Check if a custom shoutout exists
        user = user.ToLower();
        if (!_customShoutouts.ContainsKey(user))
        {
            CPH.SendMessage($"Error: Cannot find custom shoutout for {user}.");
            return;
        }
        else
        {
            _customShoutouts.Remove(user);
            CPH.SendMessage($"Removed custom shoutout for {user}.");
        }
    }

    private void SaveData()
    {
        try
        {
            if (_customShoutouts == null)
            {
                CPH.SendMessage($"Error: CustomShoutouts are corrupted.");
                return;
            }

            string filename = _jsonName;

            // Save the current data
            string json = JsonConvert.SerializeObject(_customShoutouts, Formatting.Indented);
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
            if (File.Exists(_jsonName))
            {
                string json = File.ReadAllText(_jsonName);
                var loadedData = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);

                if (loadedData != null)
                {
                    _customShoutouts = loadedData; // Successfully loaded
                }
                else
                {
                    // If deserialization fails, rename the corrupted file
                    RenameCorruptedFile(_jsonName);
                    _customShoutouts = new Dictionary<string, string>();
                    CPH.LogDebug("CustomShoutouts.json was corrupted and renamed.");
                }
            }
            else
            {
                CPH.LogDebug("CustomShoutouts.json not found. Starting with an empty user log.");
                _customShoutouts = new Dictionary<string, string>();
            }
        }
        catch (Exception ex)
        {
            CPH.LogDebug($"Error loading logs: {ex.Message}");
            _customShoutouts = null;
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
}
