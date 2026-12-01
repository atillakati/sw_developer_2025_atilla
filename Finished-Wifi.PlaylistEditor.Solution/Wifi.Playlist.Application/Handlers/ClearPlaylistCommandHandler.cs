using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Wifi.Playlist.Application.Commands;
using Wifi.Playlist.Application.Notifications;

namespace Wifi.Playlist.Application.Handlers
{
    public class ClearPlaylistCommandHandler : IRequestHandler<ClearPlaylistCommand>
    {
        private readonly IPublisher _publisher;

        public ClearPlaylistCommandHandler(IPublisher publisher)
        {
            _publisher = publisher ?? throw new ArgumentNullException(nameof(publisher));
        }

        public async Task Handle(ClearPlaylistCommand request, CancellationToken cancellationToken)
        {
            if (request.Playlist == null)
            {
                return;
            }

            request.Playlist.Clear();

            await _publisher.Publish(new PlaylistChangedNotification(request.Playlist), cancellationToken);
        }
    }
}
