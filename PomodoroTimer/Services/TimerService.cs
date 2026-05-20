using System;

namespace PomodoroTimer.Services;

public enum TimerMode
{
    Focus,
    ShortBreak,
    LongBreak
}

public class TimerService : IDisposable
{
    private System.Timers.Timer? _timer;
    private int _remainingSeconds;
    private int _totalSeconds;
    private TimerMode _currentMode;

    public event Action<int>? Tick;
    public event Action? TimerCompleted;

    public TimerMode CurrentMode => _currentMode;
    public int RemainingSeconds => _remainingSeconds;
    public int TotalSeconds => _totalSeconds;
    public double Progress => _totalSeconds > 0 ? 1.0 - (double)_remainingSeconds / _totalSeconds : 0;

    public void Start(int durationSeconds, TimerMode mode)
    {
        Stop();
        _currentMode = mode;
        _totalSeconds = durationSeconds;
        _remainingSeconds = durationSeconds;

        _timer = new System.Timers.Timer(1000);
        _timer.Elapsed += OnTick;
        _timer.AutoReset = true;
        _timer.Start();
    }

    public void Pause()
    {
        _timer?.Stop();
    }

    public void Resume()
    {
        _timer?.Start();
    }

    public void Stop()
    {
        _timer?.Stop();
        _timer?.Dispose();
        _timer = null;
    }

    public void Reset()
    {
        _remainingSeconds = _totalSeconds;
    }

    private void OnTick(object? sender, System.Timers.ElapsedEventArgs e)
    {
        _remainingSeconds--;
        Tick?.Invoke(_remainingSeconds);

        if (_remainingSeconds <= 0)
        {
            _timer?.Stop();
            TimerCompleted?.Invoke();
        }
    }

    public void Dispose()
    {
        Stop();
    }
}
