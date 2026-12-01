using System.Collections.Generic;
using MediatR;
using Wifi.Playlist.CoreTypes;

namespace Wifi.Playlist.Application.Commands
{
    /// <summary>
    /// Entfernt die angegebenen Items aus einer Playlist.
    /// </summary>
    public class RemovePlaylistItemsCommand : IRequest
    {
        public RemovePlaylistItemsCommand(IPlaylist playlist, IEnumerable<IPlaylistItem> items)
        {
            Playlist = playlist;
            Items = items;
        }

        public IPlaylist Playlist { get; }

        public IEnumerable<IPlaylistItem> Items { get; }
    }
}
