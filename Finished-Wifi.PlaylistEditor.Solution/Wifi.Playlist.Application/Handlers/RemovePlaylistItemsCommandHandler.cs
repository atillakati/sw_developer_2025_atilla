using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Wifi.Playlist.Application.Commands;
using Wifi.Playlist.Application.Notifications;

namespace Wifi.Playlist.Application.Handlers
{
    public class RemovePlaylistItemsCommandHandler : IRequestHandler<RemovePlaylistItemsCommand>
    {
        private readonly IPublisher _publisher;

        public RemovePlaylistItemsCommandHandler(IPublisher publisher)
        {
            _publisher = publisher ?? throw new ArgumentNullException(nameof(publisher));
        }

        public async Task Handle(RemovePlaylistItemsCommand request, CancellationToken cancellationToken)
        {
            if (request.Playlist == null || request.Items == null)
            {
                return;
            }

            //ToList(): Kopie, falls Items direkt aus der Playlist stammen
            foreach (var item in request.Items.ToList())
            {
                request.Playlist.Remove(item);
            }

            await _publisher.Publish(new PlaylistChangedNotification(request.Playlist), cancellationToken);
        }
    }
}
