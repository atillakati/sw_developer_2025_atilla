using MediatR;
using Wifi.Playlist.CoreTypes;

namespace Wifi.Playlist.Application.Commands
{
    /// <summary>
    /// Entfernt alle Items aus einer Playlist.
    /// </summary>
    public class ClearPlaylistCommand : IRequest
    {
        public ClearPlaylistCommand(IPlaylist playlist)
        {
            Playlist = playlist;
        }

        public IPlaylist Playlist { get; }
    }
}
