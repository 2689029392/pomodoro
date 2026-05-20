using System;
using System.IO;
using System.Text.Json;

namespace PomodoroTimer.Services;

public class AppSettings
{
    public int FocusDuration { get; set; } = 25;
    public int ShortBreakDuration { get; set; } = 5;
    public int LongBreakDuration { get; set; } = 15;
    public int PomodorosBeforeLongBreak { get; set; } = 4;
    public bool AutoStartBreaks { get; set; } = false;
    public bool AutoStartFocus { get; set; } = false;
}

public class SettingsService
{
    private readonly string _filePath;
    private AppSettings _settings;

    public AppSettings Settings => _settings;

    public SettingsService()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PomodoroTimer");
        Directory.CreateDirectory(folder);
        _filePath = Path.Combine(folder, "settings.json");
        _settings = Load();
    }

    private AppSettings Load()
    {
        try
        {
            if (File.Exists(_filePath))
            {
                string json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
            }
        }
        catch { }
        return new AppSettings();
    }

    public void Save()
    {
        try
        {
            string json = JsonSerializer.Serialize(_settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
        catch { }
    }
}
