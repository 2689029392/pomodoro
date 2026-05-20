using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace PomodoroTimer.Services;

public class DailyRecord
{
    public DateTime Date { get; set; }
    public int CompletedPomodoros { get; set; }
    public int TotalFocusMinutes { get; set; }
}

public class StatisticsService
{
    private readonly string _filePath;
    private List<DailyRecord> _records;

    public IReadOnlyList<DailyRecord> Records => _records.AsReadOnly();

    public StatisticsService()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PomodoroTimer");
        Directory.CreateDirectory(folder);
        _filePath = Path.Combine(folder, "statistics.json");
        _records = Load();
    }

    private List<DailyRecord> Load()
    {
        try
        {
            if (File.Exists(_filePath))
            {
                string json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<List<DailyRecord>>(json) ?? new List<DailyRecord>();
            }
        }
        catch { }
        return new List<DailyRecord>();
    }

    public void RecordPomodoro(int focusMinutes)
    {
        var today = _records.FirstOrDefault(r => r.Date == DateTime.Today);
        if (today is null)
        {
            today = new DailyRecord { Date = DateTime.Today };
            _records.Add(today);
        }

        today.CompletedPomodoros++;
        today.TotalFocusMinutes += focusMinutes;
        Save();
    }

    private void Save()
    {
        try
        {
            string json = JsonSerializer.Serialize(_records, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
        catch { }
    }

    public int TodayCount => _records.FirstOrDefault(r => r.Date == DateTime.Today)?.CompletedPomodoros ?? 0;
    public int TotalCount => _records.Sum(r => r.CompletedPomodoros);
    public int TodayFocusMinutes => _records.FirstOrDefault(r => r.Date == DateTime.Today)?.TotalFocusMinutes ?? 0;
}
