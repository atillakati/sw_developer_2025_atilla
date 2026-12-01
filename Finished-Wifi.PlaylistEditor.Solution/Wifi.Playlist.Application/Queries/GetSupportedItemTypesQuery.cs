using System.Collections.Generic;
using MediatR;
using Wifi.Playlist.CoreTypes;

namespace Wifi.Playlist.Application.Queries
{
    /// <summary>
    /// Liefert alle Dateitypen, die als Playlist-Item hinzugefügt werden können.
    /// </summary>
    public class GetSupportedItemTypesQuery : IRequest<IEnumerable<IFileInfo>>
    {
    }
}
