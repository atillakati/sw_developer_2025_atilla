using System.Collections.Generic;
using MediatR;
using Wifi.Playlist.CoreTypes;

namespace Wifi.Playlist.Application.Queries
{
    /// <summary>
    /// Liefert alle Dateiformate, in denen eine Playlist geladen und gespeichert werden kann.
    /// </summary>
    public class GetSupportedPlaylistFormatsQuery : IRequest<IEnumerable<IFileInfo>>
    {
    }
}
