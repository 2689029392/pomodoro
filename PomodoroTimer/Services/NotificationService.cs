using System.Media;

namespace PomodoroTimer.Services;

public class NotificationService
{
    public void PlayTimerComplete()
    {
        SystemSounds.Beep.Play();
    }

    public void PlayWarning()
    {
        SystemSounds.Exclamation.Play();
    }
}
