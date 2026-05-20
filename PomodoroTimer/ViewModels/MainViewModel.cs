using System;
using System.Collections.Generic;
using System.Windows.Input;
using System.Windows.Media;
using PomodoroTimer.Services;

namespace PomodoroTimer.ViewModels;

public class MainViewModel : BaseViewModel
{
    private readonly TimerService _timerService;
    private readonly SettingsService _settingsService;
    private readonly StatisticsService _statisticsService;
    private readonly NotificationService _notificationService;

    private bool _isRunning;
    private bool _isPaused;
    private int _completedPomodorosInCycle;
    private int _remainingSeconds;
    private int _totalSeconds;
    private TimerMode _currentMode = TimerMode.Focus;

    public MainViewModel()
    {
        _timerService = new TimerService();
        _settingsService = new SettingsService();
        _statisticsService = new StatisticsService();
        _notificationService = new NotificationService();

        _timerService.Tick += OnTick;
        _timerService.TimerCompleted += OnTimerCompleted;

        StartCommand = new RelayCommand(_ => Start(), _ => CanStart);
        PauseCommand = new RelayCommand(_ => Pause(), _ => CanPause);
        ResumeCommand = new RelayCommand(_ => Resume(), _ => CanResume);
        ResetCommand = new RelayCommand(_ => Reset(), _ => CanReset);
        SkipBreakCommand = new RelayCommand(_ => SkipBreak());
        OpenSettingsCommand = new RelayCommand(_ => OpenSettings());

        UpdateDisplay();
    }

    // --- Commands ---

    public ICommand StartCommand { get; }
    public ICommand PauseCommand { get; }
    public ICommand ResumeCommand { get; }
    public ICommand ResetCommand { get; }
    public ICommand SkipBreakCommand { get; }
    public ICommand OpenSettingsCommand { get; }

    // --- Properties ---

    public string TimeDisplay
    {
        get
        {
            int minutes = _remainingSeconds / 60;
            int seconds = _remainingSeconds % 60;
            return $"{minutes:D2}:{seconds:D2}";
        }
    }

    public double Progress => _totalSeconds > 0 ? 1.0 - (double)_remainingSeconds / _totalSeconds : 0;

    public string CurrentPhase => _currentMode switch
    {
        TimerMode.Focus => "专注",
        TimerMode.ShortBreak => "休息",
        TimerMode.LongBreak => "长休息",
        _ => "FOCUS"
    };

    public string PhaseDisplay => _currentMode switch
    {
        TimerMode.Focus => "专注时间",
        TimerMode.ShortBreak => "短休息",
        TimerMode.LongBreak => "长休息",
        _ => "Focus Time"
    };

    public bool IsRunning
    {
        get => _isRunning;
        set
        {
            if (SetProperty(ref _isRunning, value))
            {
                OnPropertyChanged(nameof(CanStart));
                OnPropertyChanged(nameof(CanPause));
                OnPropertyChanged(nameof(CanResume));
                OnPropertyChanged(nameof(CanReset));
            }
        }
    }

    public bool IsPaused
    {
        get => _isPaused;
        set
        {
            if (SetProperty(ref _isPaused, value))
            {
                OnPropertyChanged(nameof(CanStart));
                OnPropertyChanged(nameof(CanPause));
                OnPropertyChanged(nameof(CanResume));
                OnPropertyChanged(nameof(CanReset));
            }
        }
    }

    public bool IsFocus => _currentMode == TimerMode.Focus;

    public SolidColorBrush PhaseColorBrush => _currentMode switch
    {
        TimerMode.Focus => new SolidColorBrush(Color.FromRgb(0xF3, 0x8B, 0xA8)),
        TimerMode.ShortBreak => new SolidColorBrush(Color.FromRgb(0xA6, 0xE3, 0xA1)),
        TimerMode.LongBreak => new SolidColorBrush(Color.FromRgb(0xA6, 0xE3, 0xA1)),
        _ => new SolidColorBrush(Color.FromRgb(0xF3, 0x8B, 0xA8))
    };

    public string StartButtonContent => _isPaused ? "继续" : "开始";

    public int CompletedPomodoros => _statisticsService.TodayCount;

    public int CycleCount
    {
        get
        {
            int cycle = _completedPomodorosInCycle + 1;
            int max = _settingsService.Settings.PomodorosBeforeLongBreak;
            int display = cycle > max ? max : cycle;
            return display;
        }
    }

    public int CycleMax => _settingsService.Settings.PomodorosBeforeLongBreak;

    public IReadOnlyList<Brush> Dots
    {
        get
        {
            int max = CycleMax;
            var brushes = new List<Brush>(max);
            for (int i = 0; i < max; i++)
            {
                brushes.Add(i < _completedPomodorosInCycle
                    ? new SolidColorBrush(Color.FromRgb(0xF3, 0x8B, 0xA8))
                    : new SolidColorBrush(Color.FromRgb(0x31, 0x32, 0x44)));
            }
            return brushes;
        }
    }

    public bool CanStart => !_isRunning || _isPaused;
    public bool CanPause => _isRunning && !_isPaused;
    public bool CanResume => _isRunning && _isPaused;
    public bool CanReset => _isRunning || _isPaused;

    // --- Methods ---

    public void Start()
    {
        _currentMode = TimerMode.Focus;
        _completedPomodorosInCycle = 0;

        int seconds = _settingsService.Settings.FocusDuration * 60;
        _remainingSeconds = seconds;
        _totalSeconds = seconds;

        _timerService.Start(seconds, TimerMode.Focus);
        IsRunning = true;
        IsPaused = false;
        RefreshAllProperties();
    }

    private void Pause()
    {
        _timerService.Pause();
        IsPaused = true;
    }

    private void Resume()
    {
        _timerService.Resume();
        IsPaused = false;
    }

    private void Reset()
    {
        _timerService.Stop();
        IsRunning = false;
        IsPaused = false;

        _remainingSeconds = _totalSeconds;
        RefreshAllProperties();
    }

    public void OpenSettings()
    {
        var settingsWindow = new Views.SettingsWindow(_settingsService);
        settingsWindow.Owner = System.Windows.Application.Current.MainWindow;
        settingsWindow.ShowDialog();

        // Refresh if not running to show updated durations
        if (!_isRunning)
        {
            UpdateDisplay();
        }
    }

    public void SkipBreak()
    {
        _timerService.Stop();
        OnTimerCompleted(); // skip to the next phase
    }

    private void OnTick(int remainingSeconds)
    {
        System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            _remainingSeconds = remainingSeconds;
            RefreshAllProperties();
        });
    }

    private void OnTimerCompleted()
    {
        System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            _notificationService.PlayTimerComplete();

            if (_currentMode == TimerMode.Focus)
            {
                // Record completed pomodoro
                _statisticsService.RecordPomodoro(_settingsService.Settings.FocusDuration);
                _completedPomodorosInCycle++;
                OnPropertyChanged(nameof(CompletedPomodoros));

                // Start break
                TimerMode breakMode;
                int breakSeconds;

                if (_completedPomodorosInCycle >= _settingsService.Settings.PomodorosBeforeLongBreak)
                {
                    breakMode = TimerMode.LongBreak;
                    breakSeconds = _settingsService.Settings.LongBreakDuration * 60;
                    _completedPomodorosInCycle = 0;
                }
                else
                {
                    breakMode = TimerMode.ShortBreak;
                    breakSeconds = _settingsService.Settings.ShortBreakDuration * 60;
                }

                _currentMode = breakMode;
                _remainingSeconds = breakSeconds;
                _totalSeconds = breakSeconds;
                _timerService.Start(breakSeconds, breakMode);
                RefreshAllProperties();
            }
            else
            {
                // Break finished, start next focus
                _currentMode = TimerMode.Focus;
                int seconds = _settingsService.Settings.FocusDuration * 60;
                _remainingSeconds = seconds;
                _totalSeconds = seconds;
                _timerService.Start(seconds, TimerMode.Focus);
                RefreshAllProperties();
            }
        });
    }

    private void UpdateDisplay()
    {
        int minutes = _settingsService.Settings.FocusDuration;
        _remainingSeconds = minutes * 60;
        _totalSeconds = minutes * 60;
        RefreshAllProperties();
    }

    private void RefreshAllProperties()
    {
        OnPropertyChanged(nameof(TimeDisplay));
        OnPropertyChanged(nameof(Progress));
        OnPropertyChanged(nameof(CurrentPhase));
        OnPropertyChanged(nameof(PhaseDisplay));
        OnPropertyChanged(nameof(IsFocus));
        OnPropertyChanged(nameof(CycleCount));
        OnPropertyChanged(nameof(CycleMax));
        OnPropertyChanged(nameof(CompletedPomodoros));
        OnPropertyChanged(nameof(IsRunning));
        OnPropertyChanged(nameof(IsPaused));
        OnPropertyChanged(nameof(CanStart));
        OnPropertyChanged(nameof(CanPause));
        OnPropertyChanged(nameof(CanResume));
        OnPropertyChanged(nameof(CanReset));
        OnPropertyChanged(nameof(Dots));
        OnPropertyChanged(nameof(PhaseColorBrush));
        OnPropertyChanged(nameof(StartButtonContent));
    }
}
