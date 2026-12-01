using MediatR;
using Wifi.Playlist.CoreTypes;

namespace Wifi.Playlist.Application.Commands
{
    /// <summary>
    /// Speichert eine Playlist in eine Datei. Das Format ergibt sich aus der Dateiendung.
    /// Liefert false, wenn das Dateiformat nicht unterstützt wird.
    /// </summary>
    public class SavePlaylistCommand : IRequest<bool>
    {
        public SavePlaylistCommand(IPlaylist playlist, string filePath)
        {
            Playlist = playlist;
            FilePath = filePath;
        }

        public IPlaylist Playlist { get; }

        public string FilePath { get; }
    }
}
