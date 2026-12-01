using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO.Abstractions;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wifi.Playlist.CoreTypes;

namespace Wifi.Playlist.Repositories.Json
{
    public class JsonRepository : IPlaylistRepository
    {
        private readonly IFileSystem _fileSystem;
        private readonly IPlaylistItemFactory _playlistItemFactory;
        private readonly IPlaylistFactory _playlistFactory;

        public JsonRepository(IPlaylistItemFactory playlistItemFactory, IPlaylistFactory playlistFactory)
            : this(new FileSystem(), playlistItemFactory, playlistFactory) { }

        public JsonRepository(IFileSystem fileSystem, IPlaylistItemFactory playlistItemFactory,
                                                      IPlaylistFactory playlistFactory)
        {
            _fileSystem = fileSystem;
            _playlistItemFactory = playlistItemFactory;
            _playlistFactory = playlistFactory;
        }

        public string Description => "Wifi Playlist Format";

        public string Extension => ".wifi";

        public IPlaylist Load(string filePath)
        {
            var content = _fileSystem.File.ReadAllText(filePath);

            var entity = JsonConvert.DeserializeObject<PlaylistEntity>(content);

            return entity.ToDomain(_playlistItemFactory, _playlistFactory);
        }

        public void Save(IPlaylist playlist, string filePath)
        {
            var entity = playlist.ToEntity();

            string json = JsonConvert.SerializeObject(entity);

            _fileSystem.File.WriteAllText(filePath, json);
        }
    }
}
