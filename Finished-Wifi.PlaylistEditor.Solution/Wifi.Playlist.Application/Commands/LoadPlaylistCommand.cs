using MediatR;
using Wifi.Playlist.CoreTypes;

namespace Wifi.Playlist.Application.Commands
{
    /// <summary>
    /// Lädt eine Playlist aus einer Datei.
    /// Liefert null, wenn das Dateiformat nicht unterstützt wird.
    /// </summary>
    public class LoadPlaylistCommand : IRequest<IPlaylist>
    {
        public LoadPlaylistCommand(string filePath)
        {
            FilePath = filePath;
        }

        public string FilePath { get; }
    }
}
