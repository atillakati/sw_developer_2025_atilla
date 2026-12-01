using MediatR;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Wifi.Playlist.Application.Notifications;

namespace Wifi.Playlist.Application.Handlers
{
    public class FileLoggerNotificationHandler : INotificationHandler<LogNotification>
    {
        private string _logFileName;

        public FileLoggerNotificationHandler()
        {
            _logFileName = @"c:\temp\PlaylistEditor.log";
        }

        public Task Handle(LogNotification notification, CancellationToken cancellationToken)
        {

            if (notification == null) 
            {
                return Task.CompletedTask;
            }


            using (var writer = new StreamWriter(_logFileName, true))
            {
                writer.WriteLine($"[{ DateTime.Now:dd.mm.yy HH:mm:ss}] " + notification.Message);
            }

            return Task.CompletedTask;
        }
    }
}
