using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Wifi.Playlist.Application.Commands;
using Wifi.Playlist.Application.Notifications;
using Wifi.Playlist.CoreTypes;

namespace Wifi.Playlist.Application.Handlers
{
    public class CreatePlaylistCommandHandler : IRequestHandler<CreatePlaylistCommand, IPlaylist>
    {
        private readonly IPlaylistFactory _playlistFactory;
        private readonly IPublisher _publisher;

        public CreatePlaylistCommandHandler(IPlaylistFactory playlistFactory, IPublisher publisher)
        {
            _playlistFactory = playlistFactory ?? throw new ArgumentNullException(nameof(playlistFactory));
            _publisher = publisher ?? throw new ArgumentNullException(nameof(publisher));
        }

        public async Task<IPlaylist> Handle(CreatePlaylistCommand request, CancellationToken cancellationToken)
        {
            var playlist = _playlistFactory.Create(request.Name, request.Author, request.DateOfCreation);

            await _publisher.Publish(new PlaylistChangedNotification(playlist), cancellationToken);
            return playlist;
        }
    }
}
