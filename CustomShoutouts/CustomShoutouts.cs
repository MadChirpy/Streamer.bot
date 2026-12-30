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

        // Get the username
        CPH.TryGetArg("input0", out string user);
        if (string.IsNullOrWhiteSpace(user))
        {
            CPH.SendMessage("Error: Usage: !so {username}");
            return true;
        }

        // Send a message with the custom shoutout if one exists
        user = user.ToLower();
        if (_customShoutouts.ContainsKey(user))
        {
            CPH.SendMessage($"Check out @{user} - " + _customShoutouts[user]);
        }

        return true;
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
