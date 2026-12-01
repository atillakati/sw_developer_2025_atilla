using MediatR;
using System;
using Wifi.Playlist.CoreTypes;

namespace Wifi.Playlist.Application.Commands
{
    /// <summary>
    /// Erzeugt eine neue, leere Playlist.
    /// </summary>
    public class CreatePlaylistCommand : IRequest<IPlaylist>
    {
        public CreatePlaylistCommand(string name, string author, DateTime dateOfCreation)
        {
            Name = name;
            Author = author;
            DateOfCreation = dateOfCreation;
        }

        public CreatePlaylistCommand(string name, string author)
            : this(name, author, DateTime.Now)
        {
        }

        public string Name { get; }

        public string Author { get; }

        public DateTime DateOfCreation { get; }
    }
}
