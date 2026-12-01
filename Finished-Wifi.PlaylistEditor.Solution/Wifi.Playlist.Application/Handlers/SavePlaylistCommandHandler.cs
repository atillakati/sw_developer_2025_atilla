using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Wifi.Playlist.Application.Commands;
using Wifi.Playlist.CoreTypes;

namespace Wifi.Playlist.Application.Handlers
{
    public class SavePlaylistCommandHandler : IRequestHandler<SavePlaylistCommand, bool>
    {
        private readonly IRepositoryFactory _repositoryFactory;

        public SavePlaylistCommandHandler(IRepositoryFactory repositoryFactory)
        {
            _repositoryFactory = repositoryFactory ?? throw new ArgumentNullException(nameof(repositoryFactory));
        }

        public Task<bool> Handle(SavePlaylistCommand request, CancellationToken cancellationToken)
        {
            if (request.Playlist == null)
            {
                return Task.FromResult(false);
            }

            var repository = _repositoryFactory.Create(request.FilePath);
            if (repository == null)
            {
                return Task.FromResult(false);
            }

            repository.Save(request.Playlist, request.FilePath);
            return Task.FromResult(true);
        }
    }
}
