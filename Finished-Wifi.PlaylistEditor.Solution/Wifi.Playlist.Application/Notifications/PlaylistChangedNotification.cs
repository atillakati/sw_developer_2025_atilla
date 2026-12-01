using MediatR;
using Wifi.Playlist.CoreTypes;

namespace Wifi.Playlist.Application.Notifications
{
    /// <summary>
    /// Wird veröffentlicht, nachdem eine Playlist erzeugt, geladen oder verändert wurde.
    /// Beliebig viele Handler (z.B. eine UI) können darauf reagieren.
    /// </summary>
    public class PlaylistChangedNotification : INotification
    {
        public PlaylistChangedNotification(IPlaylist playlist)
        {
            Playlist = playlist;
        }

        public IPlaylist Playlist { get; }
    }
}
