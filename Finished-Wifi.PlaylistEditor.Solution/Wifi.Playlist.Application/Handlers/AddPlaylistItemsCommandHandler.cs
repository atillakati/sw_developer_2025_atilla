using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Wifi.Playlist.Application.Commands;
using Wifi.Playlist.Application.Notifications;
using Wifi.Playlist.CoreTypes;

namespace Wifi.Playlist.Application.Handlers
{
    public class AddPlaylistItemsCommandHandler : IRequestHandler<AddPlaylistItemsCommand, int>
    {
        private readonly IPlaylistItemFactory _playlistItemFactory;
        private readonly IPublisher _publisher;

        public AddPlaylistItemsCommandHandler(IPlaylistItemFactory playlistItemFactory, IPublisher publisher)
        {
            _playlistItemFactory = playlistItemFactory ?? throw new ArgumentNullException(nameof(playlistItemFactory));
            _publisher = publisher ?? throw new ArgumentNullException(nameof(publisher));
        }

        public async Task<int> Handle(AddPlaylistItemsCommand request, CancellationToken cancellationToken)
        {
            if (request.Playlist == null || request.FilePaths == null)
            {
                return 0;
            }

            int addedItems = 0;

            foreach (var filePath in request.FilePaths)
            {
                var newItem = _playlistItemFactory.Create(filePath);
                if (newItem == null)
                {
                    continue;
                }

                request.Playlist.Add(newItem);
                addedItems++;
            }

            if (addedItems > 0)
            {
                await _publisher.Publish(new PlaylistChangedNotification(request.Playlist), cancellationToken);
            }

            return addedItems;
        }
    }
}
