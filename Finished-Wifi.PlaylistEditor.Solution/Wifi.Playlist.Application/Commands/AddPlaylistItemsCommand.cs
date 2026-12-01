using System.Collections.Generic;
using MediatR;
using Wifi.Playlist.CoreTypes;

namespace Wifi.Playlist.Application.Commands
{
    /// <summary>
    /// Fügt einer Playlist Items aus Dateien hinzu.
    /// Nicht unterstützte Dateien werden übersprungen.
    /// Liefert die Anzahl der tatsächlich hinzugefügten Items.
    /// </summary>
    public class AddPlaylistItemsCommand : IRequest<int>
    {
        public AddPlaylistItemsCommand(IPlaylist playlist, IEnumerable<string> filePaths)
        {
            Playlist = playlist;
            FilePaths = filePaths;
        }

        public IPlaylist Playlist { get; }

        public IEnumerable<string> FilePaths { get; }
    }
}
