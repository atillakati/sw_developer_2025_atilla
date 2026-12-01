using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Wifi.Playlist.Application.Commands;
using Wifi.Playlist.Application.Notifications;
using Wifi.Playlist.CoreTypes;

namespace Wifi.Playlist.Application.Handlers
{
    public class LoadPlaylistCommandHandler : IRequestHandler<LoadPlaylistCommand, IPlaylist>
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IPublisher _publisher;

        public LoadPlaylistCommandHandler(IRepositoryFactory repositoryFactory, IPublisher publisher)
        {
            _repositoryFactory = repositoryFactory ?? throw new ArgumentNullException(nameof(repositoryFactory));
            _publisher = publisher ?? throw new ArgumentNullException(nameof(publisher));
        }

        public async Task<IPlaylist> Handle(LoadPlaylistCommand request, CancellationToken cancellationToken)
        {
            var repository = _repositoryFactory.Create(request.FilePath);
            if (repository == null)
            {
                return null;
            }

            var playlist = repository.Load(request.FilePath);
            if (playlist != null)
            {
                await _publisher.Publish(new PlaylistChangedNotification(playlist), cancellationToken);
            }

            return playlist;
        }
    }
}
