    using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Wifi.Playlist.CoreTypes;
using Wifi.Playlist.Application.Commands;
using Wifi.Playlist.Application.Notifications;
using Wifi.Playlist.Application.Queries;
using Wifi.Playlist.FormsUI.Properties;

namespace Wifi.Playlist.FormsUI
{
    public partial class MainForm : Form,
                                    INotificationHandler<PlaylistChangedNotification>,
                                    INotificationHandler<LogNotification>
    {
        private IPlaylist _playlist;
        private readonly INewPlaylistDataProvider _newPlaylistDataProvider;
        private readonly ICurrentWeatherService _currentWeatherService;
        private readonly IMediator _controller;
        private string _startupPlaylistPath;

        public MainForm(INewPlaylistDataProvider newPlaylistDataProvider,
                        ICurrentWeatherService currentWeatherService,
                        IMediator controller)
        {
            InitializeComponent();

            _newPlaylistDataProvider = newPlaylistDataProvider;
            _currentWeatherService = currentWeatherService;
            _controller = controller;
            _playlist = null;
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            lbl_playlistName.Text = string.Empty;
            lbl_itemDetails.Text = string.Empty;
            lbl_playlistDetails.Text = string.Empty;

            EnableEditControls(false);

            if (!string.IsNullOrEmpty(_startupPlaylistPath))
            {
                //die Anzeige aktualisiert sich über die PlaylistChangedNotification
                await _controller.Send(new LoadPlaylistCommand(_startupPlaylistPath));
            }

            UpdateWeather();

            await _currentWeatherService.SetGeoLocationAsync("Dornbirn", "AT");
            await _currentWeatherService.UpdateCurrentWeatherAsync();            
        }

        private void UpdateWeather()
        {
            img_weatherIcon.Image = _currentWeatherService.Thumbnail;
            toolTip.SetToolTip(img_weatherIcon, $"{_currentWeatherService.LocationName} - {_currentWeatherService.Description}");
        }

        private void EnableEditControls(bool controlsEnabled)
        {
            addToolStripMenuItem.Enabled = controlsEnabled;
            removeToolStripMenuItem.Enabled = controlsEnabled;
            clearToolStripMenuItem.Enabled = controlsEnabled;
            saveToolStripMenuItem.Enabled = controlsEnabled;
        }

        private async void neuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_newPlaylistDataProvider.ShowEditor() != DialogResult.OK)
            {
                return;
            }

            await _controller.Send(new CreatePlaylistCommand(_newPlaylistDataProvider.PlaylistName,
                                                             _newPlaylistDataProvider.PlaylistAuthor));
        }

        /// <summary>
        /// Wird von MediatR aufgerufen, sobald ein Command eine Playlist erzeugt, geladen oder verändert hat.
        /// Zentrale Stelle zum Aktualisieren der Anzeige.
        /// Explizit implementiert, weil Form bereits eine Eigenschaft "Handle" (Fenster-Handle) besitzt.
        /// </summary>
        Task INotificationHandler<PlaylistChangedNotification>.Handle(PlaylistChangedNotification notification, CancellationToken cancellationToken)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ShowPlaylist(notification.Playlist)));
            }
            else
            {
                ShowPlaylist(notification.Playlist);
            }

            return Task.CompletedTask;
        }

        private void ShowPlaylist(IPlaylist playlist)
        {
            _playlist = playlist;

            EnableEditControls(_playlist != null);
            if (_playlist == null)
            {
                return;
            }

            ShowPlaylistDetails();
            ShowPlaylistItems();
        }

        private void ShowPlaylistItems()
        {
            int imageIndex = 0;

            lst_itemsView.Items.Clear();
            imageList.Images.Clear();

            foreach (var item in _playlist.Items)
            {
                var listViewItem = new ListViewItem(item.ToString());
                listViewItem.Tag = item;

                if (item.Thumbnail != null)
                {
                    imageList.Images.Add(item.Thumbnail);
                }
                else
                {
                    imageList.Images.Add(Resource.no_image_available);
                }

                listViewItem.ImageIndex = imageIndex++;
                lst_itemsView.Items.Add(listViewItem);
            }

            lst_itemsView.LargeImageList = imageList;
        }

        private void ShowPlaylistDetails()
        {
            lbl_playlistName.Text = _playlist.Name;
            lbl_playlistDetails.Text = $"Gesamt Spieldauer: {_playlist.Duration.ToString("hh\\:mm\\:ss")} Autor: {_playlist.Author}";
        }

        private async void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var supportedItemTypes = await _controller.Send(new GetSupportedItemTypesQuery());

            SetupFileDialog(openFileDialog, "Select Item", string.Empty,
                            true, supportedItemTypes);

            if (openFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            await _controller.Send(new AddPlaylistItemsCommand(_playlist, openFileDialog.FileNames));
        }

        private void SetupFileDialog(FileDialog fileDialog, string title, string defaultFileName, bool multiselect, IEnumerable<IFileInfo> availableTypes)
        {           
            if(fileDialog is OpenFileDialog openFileDialog)
            {                
                openFileDialog.Multiselect = multiselect;
            }
            
            fileDialog.Title = title;
            fileDialog.FileName = defaultFileName;
            fileDialog.Filter = CreateFilter(availableTypes);            
        }

        private string CreateFilter(IEnumerable<IFileInfo> availableTypes)
        {
            string filter = string.Empty;

            filter = "All supported types|";

            var extensions = availableTypes.Select(x => x.Extension);
            extensions.ToList().ForEach(extension => filter += "*" + extension + ";");

            filter += "|";

            foreach (var type in availableTypes)
            {
                filter += $"{type.Description}|*{type.Extension}|";
            }

            //remove last | from filter string
            filter = filter.Substring(0, filter.Length - 1);
            return filter;
        }

        private void lst_itemsView_SelectedIndexChanged(object sender, EventArgs e)
        {
            var items = GetSelectedPlaylistItem(sender);
            if(items == null)
            {
                return;
            }

            ShowPlaylistItemDetails(items.FirstOrDefault());
        }

        private void ShowPlaylistItemDetails(IPlaylistItem item)
        {
            if(item == null)
            {
                return;
            }

            lbl_itemDetails.Text =  $"Pfad:  {item.FilePath} {Environment.NewLine}";
            lbl_itemDetails.Text += $"Dauer: {item.Duration.ToString("hh\\:mm\\:ss")}";
        }

        private IEnumerable<IPlaylistItem> GetSelectedPlaylistItem(object sender)
        {
            List<IPlaylistItem> playlistItems = new List<IPlaylistItem>();

            var listView = sender as ListView;
            if (listView == null || listView.SelectedItems.Count == 0)
            {
                return null;
            }

            foreach (ListViewItem item in listView.SelectedItems)
            {
                var playlistItem = item.Tag as IPlaylistItem;
                if (playlistItem == null)
                {
                    continue;
                }

                playlistItems.Add(playlistItem);
            }            
            
            return playlistItems;
        }

        private async void removeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var itemsToRemove = GetSelectedPlaylistItem(lst_itemsView);
            if(itemsToRemove == null)
            {
                return;
            }

            await _controller.Send(new RemovePlaylistItemsCommand(_playlist, itemsToRemove));
        }

        private async void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await _controller.Send(new ClearPlaylistCommand(_playlist));
        }

        private void quitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private async void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var supportedFormats = await _controller.Send(new GetSupportedPlaylistFormatsQuery());

            SetupFileDialog(saveFileDialog1, "Save playlist as",
                            _playlist.Name, false, supportedFormats);

            if(saveFileDialog1.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            await _controller.Send(new SavePlaylistCommand(_playlist, saveFileDialog1.FileName));
        }

        private async void loadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var supportedFormats = await _controller.Send(new GetSupportedPlaylistFormatsQuery());

            SetupFileDialog(openFileDialog, "Select Playlist", "", false,
                            supportedFormats);

            if(openFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            await _controller.Send(new LoadPlaylistCommand(openFileDialog.FileName));
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            UpdateWeather();
            timer.Enabled = false;
        }

        /// <summary>
        /// Merkt sich eine Playlist, die beim Anzeigen der Form (MainForm_Load) geladen wird.
        /// </summary>
        public void LoadPlaylist(string playlistPath)
        {
            _startupPlaylistPath = playlistPath;
        }

        /// <summary>
        /// Wird von MediatR für jede LogNotification aufgerufen (z.B. aus dem LoggingBehavior).
        /// Explizit implementiert, weil Form bereits eine Eigenschaft "Handle" (Fenster-Handle) besitzt.
        /// </summary>
        Task INotificationHandler<LogNotification>.Handle(LogNotification notification, CancellationToken cancellationToken)
        {
            Log(notification.Message);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Schreibt eine Log-Zeile in txt_logOutput.
        /// Handler können nach einem await auf einem anderen Thread laufen,
        /// daher wird der Zugriff auf das Control in den UI-Thread umgeleitet.
        /// </summary>
        private void Log(string message)
        {
            if (txt_logOutput.InvokeRequired)
            {
                txt_logOutput.BeginInvoke(new Action(() => Log(message)));
                return;
            }

            txt_logOutput.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
        }
    }
}
