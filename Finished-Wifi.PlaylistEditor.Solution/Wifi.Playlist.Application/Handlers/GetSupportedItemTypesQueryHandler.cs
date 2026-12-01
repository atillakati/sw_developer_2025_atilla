using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Wifi.Playlist.Application.Queries;
using Wifi.Playlist.CoreTypes;

namespace Wifi.Playlist.Application.Handlers
{
    public class GetSupportedItemTypesQueryHandler : IRequestHandler<GetSupportedItemTypesQuery, IEnumerable<IFileInfo>>
    {
        private readonly IPlaylistItemFactory _playlistItemFactory;

        public GetSupportedItemTypesQueryHandler(IPlaylistItemFactory playlistItemFactory)
        {
            _playlistItemFactory = playlistItemFactory ?? throw new ArgumentNullException(nameof(playlistItemFactory));
        }

        public Task<IEnumerable<IFileInfo>> Handle(GetSupportedItemTypesQuery request, CancellationToken cancellationToken)
        {
            var types = _playlistItemFactory.AvailableTypes ?? Enumerable.Empty<IFileInfo>();
            return Task.FromResult(types);
        }
    }
}
