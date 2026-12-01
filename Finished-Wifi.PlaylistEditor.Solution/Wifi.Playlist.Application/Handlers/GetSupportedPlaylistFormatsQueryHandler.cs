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
    public class GetSupportedPlaylistFormatsQueryHandler : IRequestHandler<GetSupportedPlaylistFormatsQuery, IEnumerable<IFileInfo>>
    {
        private readonly IRepositoryFactory _repositoryFactory;

        public GetSupportedPlaylistFormatsQueryHandler(IRepositoryFactory repositoryFactory)
        {
            _repositoryFactory = repositoryFactory ?? throw new ArgumentNullException(nameof(repositoryFactory));
        }

        public Task<IEnumerable<IFileInfo>> Handle(GetSupportedPlaylistFormatsQuery request, CancellationToken cancellationToken)
        {
            var formats = _repositoryFactory.AvailableTypes ?? Enumerable.Empty<IFileInfo>();
            return Task.FromResult(formats);
        }
    }
}
