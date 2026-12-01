using MediatR;

namespace Wifi.Playlist.Application.Notifications
{
    /// <summary>
    /// Wird veröffentlicht, wenn eine Log-Meldung entsteht (z.B. durch das LoggingBehavior).
    /// Beliebig viele Handler (z.B. UI-Ausgabe, Datei) können darauf reagieren.
    /// </summary>
    public class LogNotification : INotification
    {
        public LogNotification(string message)
        {
            Message = message;
        }

        public string Message { get; }
    }
}
