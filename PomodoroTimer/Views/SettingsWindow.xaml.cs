using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using PomodoroTimer.Services;

namespace PomodoroTimer.Views;

public partial class SettingsWindow : Window, INotifyPropertyChanged
{
    private readonly AppSettings _original;
    private readonly AppSettings _editing;
    private readonly SettingsService _settingsService;

    public event PropertyChangedEventHandler? PropertyChanged;

    private void Notify([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    public int FocusDuration
    {
        get => _editing.FocusDuration;
        set { _editing.FocusDuration = value; Notify(); }
    }

    public int ShortBreakDuration
    {
        get => _editing.ShortBreakDuration;
        set { _editing.ShortBreakDuration = value; Notify(); }
    }

    public int LongBreakDuration
    {
        get => _editing.LongBreakDuration;
        set { _editing.LongBreakDuration = value; Notify(); }
    }

    public bool AutoStartBreaks
    {
        get => _editing.AutoStartBreaks;
        set { _editing.AutoStartBreaks = value; Notify(); }
    }

    public bool AutoStartFocus
    {
        get => _editing.AutoStartFocus;
        set { _editing.AutoStartFocus = value; Notify(); }
    }

    public SettingsWindow(SettingsService settingsService)
    {
        _settingsService = settingsService;
        _original = settingsService.Settings;
        _editing = new AppSettings
        {
            FocusDuration = _original.FocusDuration,
            ShortBreakDuration = _original.ShortBreakDuration,
            LongBreakDuration = _original.LongBreakDuration,
            PomodorosBeforeLongBreak = _original.PomodorosBeforeLongBreak,
            AutoStartBreaks = _original.AutoStartBreaks,
            AutoStartFocus = _original.AutoStartFocus,
        };

        InitializeComponent();
        DataContext = this;
    }

    private void IncreaseFocus_Click(object sender, RoutedEventArgs e)
    {
        if (FocusDuration < 60) FocusDuration++;
    }

    private void DecreaseFocus_Click(object sender, RoutedEventArgs e)
    {
        if (FocusDuration > 1) FocusDuration--;
    }

    private void IncreaseShortBreak_Click(object sender, RoutedEventArgs e)
    {
        if (ShortBreakDuration < 30) ShortBreakDuration++;
    }

    private void DecreaseShortBreak_Click(object sender, RoutedEventArgs e)
    {
        if (ShortBreakDuration > 1) ShortBreakDuration--;
    }

    private void IncreaseLongBreak_Click(object sender, RoutedEventArgs e)
    {
        if (LongBreakDuration < 60) LongBreakDuration++;
    }

    private void DecreaseLongBreak_Click(object sender, RoutedEventArgs e)
    {
        if (LongBreakDuration > 1) LongBreakDuration--;
    }

    private void SaveBtn_Click(object sender, RoutedEventArgs e)
    {
        _original.FocusDuration = _editing.FocusDuration;
        _original.ShortBreakDuration = _editing.ShortBreakDuration;
        _original.LongBreakDuration = _editing.LongBreakDuration;
        _original.PomodorosBeforeLongBreak = _editing.PomodorosBeforeLongBreak;
        _original.AutoStartBreaks = _editing.AutoStartBreaks;
        _original.AutoStartFocus = _editing.AutoStartFocus;
        _settingsService.Save();
        DialogResult = true;
        Close();
    }

    private void CancelBtn_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private void CloseBtn_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
