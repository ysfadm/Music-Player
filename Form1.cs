using System.IO;
using System.Text.Json;
using System.Windows.Media;
using System.Drawing;

namespace Music_Player
{
    public partial class Form1 : Form
    {
        private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".mp3", ".wav", ".wma", ".aac", ".m4a", ".flac"
        };

        private enum PlaybackState
        {
            Stopped,
            Playing,
            Paused
        }

        private enum RepeatMode
        {
            Off,
            One,
            All
        }

        private enum ThemeMode
        {
            Light,
            Dark
        }

        private sealed class PlaylistItem
        {
            public PlaylistItem(string filePath)
            {
                FilePath = filePath;
            }

            public string FilePath { get; }

            public override string ToString()
            {
                return Path.GetFileName(FilePath);
            }
        }

        private readonly MediaPlayer _mediaPlayer;
        private readonly System.Windows.Forms.Timer _positionTimer;
        private readonly Random _random = new();
        private readonly List<PlaylistItem> _playlistItems = [];
        private readonly string _stateFilePath = Path.Combine(AppContext.BaseDirectory, "player-state.json");
        private readonly NotifyIcon _notifyIcon;
        private readonly ContextMenuStrip _trayMenu;
        private PlaybackState _playbackState = PlaybackState.Stopped;
        private RepeatMode _repeatMode = RepeatMode.Off;
        private ThemeMode _themeMode = ThemeMode.Light;
        private bool _isInternalSeekUpdate;
        private bool _isMiniMode;
        private string? _currentTrackPath;

        private sealed class PlayerState
        {
            public List<string> Playlist { get; set; } = [];
            public int SelectedIndex { get; set; }
            public int Volume { get; set; } = 70;
            public bool Shuffle { get; set; }
            public RepeatMode Repeat { get; set; } = RepeatMode.Off;
            public ThemeMode Theme { get; set; } = ThemeMode.Light;
        }

        public Form1()
        {
            InitializeComponent();
            KeyPreview = true;
            comboBoxRepeat.SelectedIndex = 0;
            comboBoxTheme.SelectedIndex = 0;

            _mediaPlayer = new MediaPlayer();
            _mediaPlayer.MediaOpened += MediaPlayer_MediaOpened;
            _mediaPlayer.MediaEnded += MediaPlayer_MediaEnded;
            _mediaPlayer.Volume = trackBarVolume.Value / 100.0;

            _positionTimer = new System.Windows.Forms.Timer
            {
                Interval = 500
            };
            _positionTimer.Tick += PositionTimer_Tick;
            _positionTimer.Start();

            _trayMenu = BuildTrayMenu();
            _notifyIcon = new NotifyIcon
            {
                Icon = SystemIcons.Application,
                Text = "Music Player",
                ContextMenuStrip = _trayMenu,
                Visible = true
            };
            _notifyIcon.DoubleClick += (_, _) => RestoreFromTray();

            Resize += Form1_Resize;

            LoadState();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "Audio Files|*.mp3;*.wav;*.wma;*.aac;*.m4a;*.flac|All Files|*.*"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            AddFilesToPlaylist(dialog.FileNames);
        }

        private void buttonRemove_Click(object sender, EventArgs e)
        {
            if (listBoxPlaylist.SelectedItem is not PlaylistItem selectedItem)
            {
                return;
            }

            int visibleIndex = listBoxPlaylist.SelectedIndex;
            bool removedCurrent = IsCurrentSelectionPlaying(selectedItem);
            _playlistItems.Remove(selectedItem);
            RefreshPlaylistView(autoSelectFirst: false);

            if (_playlistItems.Count == 0)
            {
                StopPlayback();
                return;
            }

            if (listBoxPlaylist.Items.Count > 0)
            {
                listBoxPlaylist.SelectedIndex = Math.Min(visibleIndex, listBoxPlaylist.Items.Count - 1);
            }

            if (removedCurrent)
            {
                if (listBoxPlaylist.SelectedItem is PlaylistItem)
                {
                    PlaySelectedTrack();
                }
                else
                {
                    StopPlayback();
                }
            }
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            _playlistItems.Clear();
            RefreshPlaylistView(autoSelectFirst: false);
            StopPlayback();
        }

        private void buttonSavePlaylist_Click(object sender, EventArgs e)
        {
            if (listBoxPlaylist.Items.Count == 0)
            {
                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "Playlist JSON|*.json|M3U Playlist|*.m3u",
                DefaultExt = "json",
                AddExtension = true,
                FileName = "playlist"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                List<string> files = _playlistItems.Select(x => x.FilePath).ToList();
                SavePlaylist(dialog.FileName, files);
            }
            catch
            {
                MessageBox.Show("Playlist could not be saved.", "Music Player", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonLoadPlaylist_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "Playlist Files|*.json;*.m3u|Playlist JSON|*.json|M3U Playlist|*.m3u"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            List<string> files;
            try
            {
                files = LoadPlaylist(dialog.FileName);
            }
            catch
            {
                MessageBox.Show("Playlist could not be loaded.", "Music Player", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (files.Count == 0)
            {
                return;
            }

            StopPlayback();
            _playlistItems.Clear();
            RefreshPlaylistView(autoSelectFirst: false);
            AddFilesToPlaylist(files);
        }

        private void buttonPlay_Click(object sender, EventArgs e)
        {
            if (_playbackState == PlaybackState.Paused)
            {
                _mediaPlayer.Play();
                _playbackState = PlaybackState.Playing;
                return;
            }

            if (listBoxPlaylist.SelectedIndex == -1 && listBoxPlaylist.Items.Count > 0)
            {
                listBoxPlaylist.SelectedIndex = 0;
            }

            PlaySelectedTrack();
        }

        private void buttonPause_Click(object sender, EventArgs e)
        {
            if (_playbackState != PlaybackState.Playing)
            {
                return;
            }

            _mediaPlayer.Pause();
            _playbackState = PlaybackState.Paused;
        }

        private void buttonStop_Click(object sender, EventArgs e)
        {
            StopPlayback();
        }

        private void buttonPrevious_Click(object sender, EventArgs e)
        {
            if (listBoxPlaylist.Items.Count == 0)
            {
                return;
            }

            if (checkBoxShuffle.Checked && listBoxPlaylist.Items.Count > 1)
            {
                listBoxPlaylist.SelectedIndex = GetRandomIndexExcept(listBoxPlaylist.SelectedIndex);
                PlaySelectedTrack();
                return;
            }

            int targetIndex = Math.Max(0, listBoxPlaylist.SelectedIndex - 1);
            listBoxPlaylist.SelectedIndex = targetIndex;
            PlaySelectedTrack();
        }

        private void buttonNext_Click(object sender, EventArgs e)
        {
            PlayNextTrack(triggeredByMediaEnd: false);
        }

        private void listBoxPlaylist_DoubleClick(object sender, EventArgs e)
        {
            PlaySelectedTrack();
        }

        private void trackBarPosition_Scroll(object sender, EventArgs e)
        {
            if (_isInternalSeekUpdate || !_mediaPlayer.NaturalDuration.HasTimeSpan)
            {
                return;
            }

            _mediaPlayer.Position = TimeSpan.FromSeconds(trackBarPosition.Value);
            labelCurrentTime.Text = FormatTime(_mediaPlayer.Position);
        }

        private void trackBarVolume_Scroll(object sender, EventArgs e)
        {
            _mediaPlayer.Volume = trackBarVolume.Value / 100.0;
        }

        private void MediaPlayer_MediaOpened(object? sender, EventArgs e)
        {
            BeginInvoke(() =>
            {
                if (!_mediaPlayer.NaturalDuration.HasTimeSpan)
                {
                    return;
                }

                int totalSeconds = Math.Max(1, (int)_mediaPlayer.NaturalDuration.TimeSpan.TotalSeconds);
                _isInternalSeekUpdate = true;
                trackBarPosition.Maximum = totalSeconds;
                trackBarPosition.Value = 0;
                _isInternalSeekUpdate = false;
                labelCurrentTime.Text = "0:00";
                labelTotalTime.Text = FormatTime(_mediaPlayer.NaturalDuration.TimeSpan);
            });
        }

        private void MediaPlayer_MediaEnded(object? sender, EventArgs e)
        {
            BeginInvoke(() => PlayNextTrack(triggeredByMediaEnd: true));
        }

        private void comboBoxRepeat_SelectedIndexChanged(object sender, EventArgs e)
        {
            _repeatMode = comboBoxRepeat.SelectedIndex switch
            {
                1 => RepeatMode.One,
                2 => RepeatMode.All,
                _ => RepeatMode.Off
            };
        }

        private void comboBoxTheme_SelectedIndexChanged(object sender, EventArgs e)
        {
            _themeMode = comboBoxTheme.SelectedIndex == 1 ? ThemeMode.Dark : ThemeMode.Light;
            ApplyTheme();
        }

        private void Form1_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = e.Data?.GetDataPresent(DataFormats.FileDrop) == true
                ? DragDropEffects.Copy
                : DragDropEffects.None;
        }

        private void Form1_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is not string[] paths || paths.Length == 0)
            {
                return;
            }

            AddFilesToPlaylist(ExpandDroppedPaths(paths));
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            string? selectedPath = (listBoxPlaylist.SelectedItem as PlaylistItem)?.FilePath;
            RefreshPlaylistView(selectedPath, autoSelectFirst: false);
        }

        private void buttonClearSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxSearch.Text))
            {
                return;
            }

            textBoxSearch.Clear();
            textBoxSearch.Focus();
        }

        private void buttonMiniMode_Click(object sender, EventArgs e)
        {
            SetMiniMode(!_isMiniMode);
        }

        private void PositionTimer_Tick(object? sender, EventArgs e)
        {
            if (_playbackState == PlaybackState.Stopped || !_mediaPlayer.NaturalDuration.HasTimeSpan)
            {
                return;
            }

            TimeSpan position = _mediaPlayer.Position;
            int positionSeconds = (int)Math.Min(trackBarPosition.Maximum, Math.Max(trackBarPosition.Minimum, position.TotalSeconds));
            _isInternalSeekUpdate = true;
            trackBarPosition.Value = positionSeconds;
            _isInternalSeekUpdate = false;
            labelCurrentTime.Text = FormatTime(position);
        }

        private void PlaySelectedTrack()
        {
            if (listBoxPlaylist.SelectedItem is not PlaylistItem item)
            {
                return;
            }

            _mediaPlayer.Open(new Uri(item.FilePath));
            _mediaPlayer.Play();
            _playbackState = PlaybackState.Playing;
            _currentTrackPath = item.FilePath;
        }

        private void PlayNextTrack(bool triggeredByMediaEnd)
        {
            if (listBoxPlaylist.Items.Count == 0)
            {
                StopPlayback();
                return;
            }

            if (triggeredByMediaEnd && _repeatMode == RepeatMode.One)
            {
                PlaySelectedTrack();
                return;
            }

            if (checkBoxShuffle.Checked && listBoxPlaylist.Items.Count > 1)
            {
                listBoxPlaylist.SelectedIndex = GetRandomIndexExcept(listBoxPlaylist.SelectedIndex);
                PlaySelectedTrack();
                return;
            }

            int selectedIndex = listBoxPlaylist.SelectedIndex;
            if (selectedIndex < 0)
            {
                listBoxPlaylist.SelectedIndex = 0;
                PlaySelectedTrack();
                return;
            }

            int nextIndex = selectedIndex + 1;
            if (nextIndex >= listBoxPlaylist.Items.Count)
            {
                if (_repeatMode == RepeatMode.All)
                {
                    listBoxPlaylist.SelectedIndex = 0;
                    PlaySelectedTrack();
                    return;
                }

                StopPlayback();
                return;
            }

            listBoxPlaylist.SelectedIndex = nextIndex;
            PlaySelectedTrack();
        }

        private void StopPlayback()
        {
            _mediaPlayer.Stop();
            _playbackState = PlaybackState.Stopped;
            _currentTrackPath = null;
            _isInternalSeekUpdate = true;
            trackBarPosition.Value = 0;
            _isInternalSeekUpdate = false;
            labelCurrentTime.Text = "0:00";
        }

        private bool IsCurrentSelectionPlaying(PlaylistItem selectedItem)
        {
            return _playbackState != PlaybackState.Stopped
                && !string.IsNullOrWhiteSpace(_currentTrackPath)
                && string.Equals(selectedItem.FilePath, _currentTrackPath, StringComparison.OrdinalIgnoreCase);
        }

        private void AddFilesToPlaylist(IEnumerable<string> files)
        {
            foreach (string file in files)
            {
                if (!File.Exists(file) || !SupportedExtensions.Contains(Path.GetExtension(file)))
                {
                    continue;
                }

                if (_playlistItems.Any(x =>
                        string.Equals(x.FilePath, file, StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }

                _playlistItems.Add(new PlaylistItem(file));
            }

            RefreshPlaylistView();
        }

        private void RefreshPlaylistView(string? preferredPath = null, bool autoSelectFirst = true)
        {
            string filterText = textBoxSearch.Text.Trim();
            List<PlaylistItem> visibleItems = string.IsNullOrWhiteSpace(filterText)
                ? _playlistItems
                : _playlistItems.Where(x => Path.GetFileName(x.FilePath)
                    .Contains(filterText, StringComparison.OrdinalIgnoreCase)).ToList();

            listBoxPlaylist.BeginUpdate();
            listBoxPlaylist.Items.Clear();
            foreach (PlaylistItem item in visibleItems)
            {
                listBoxPlaylist.Items.Add(item);
            }

            if (!string.IsNullOrWhiteSpace(preferredPath))
            {
                int preferredIndex = listBoxPlaylist.Items
                    .OfType<PlaylistItem>()
                    .ToList()
                    .FindIndex(x => string.Equals(x.FilePath, preferredPath, StringComparison.OrdinalIgnoreCase));
                if (preferredIndex >= 0)
                {
                    listBoxPlaylist.SelectedIndex = preferredIndex;
                }
            }

            if (autoSelectFirst && listBoxPlaylist.SelectedIndex == -1 && listBoxPlaylist.Items.Count > 0)
            {
                listBoxPlaylist.SelectedIndex = 0;
            }

            listBoxPlaylist.EndUpdate();
        }

        private IEnumerable<string> ExpandDroppedPaths(IEnumerable<string> paths)
        {
            foreach (string path in paths)
            {
                if (Directory.Exists(path))
                {
                    foreach (string file in Directory.EnumerateFiles(path, "*.*", SearchOption.AllDirectories))
                    {
                        if (SupportedExtensions.Contains(Path.GetExtension(file)))
                        {
                            yield return file;
                        }
                    }
                }
                else
                {
                    yield return path;
                }
            }
        }

        private int GetRandomIndexExcept(int excludedIndex)
        {
            if (listBoxPlaylist.Items.Count <= 1)
            {
                return 0;
            }

            int index;
            do
            {
                index = _random.Next(0, listBoxPlaylist.Items.Count);
            } while (index == excludedIndex);

            return index;
        }

        private static void SavePlaylist(string filePath, List<string> files)
        {
            string extension = Path.GetExtension(filePath);
            if (extension.Equals(".m3u", StringComparison.OrdinalIgnoreCase))
            {
                List<string> lines = ["#EXTM3U"];
                lines.AddRange(files);
                File.WriteAllLines(filePath, lines);
                return;
            }

            File.WriteAllText(filePath, JsonSerializer.Serialize(files, new JsonSerializerOptions
            {
                WriteIndented = true
            }));
        }

        private static List<string> LoadPlaylist(string filePath)
        {
            string extension = Path.GetExtension(filePath);
            return extension.Equals(".m3u", StringComparison.OrdinalIgnoreCase)
                ? LoadM3u(filePath)
                : JsonSerializer.Deserialize<List<string>>(File.ReadAllText(filePath)) ?? [];
        }

        private static List<string> LoadM3u(string filePath)
        {
            string baseDirectory = Path.GetDirectoryName(filePath) ?? string.Empty;
            List<string> result = [];

            foreach (string rawLine in File.ReadLines(filePath))
            {
                string line = rawLine.Trim();
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#", StringComparison.Ordinal))
                {
                    continue;
                }

                string resolved = Path.IsPathRooted(line) ? line : Path.GetFullPath(Path.Combine(baseDirectory, line));
                result.Add(resolved);
            }

            return result;
        }

        private static string FormatTime(TimeSpan time)
        {
            return $"{(int)time.TotalMinutes}:{time.Seconds:D2}";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SaveState();
            _positionTimer.Stop();
            _mediaPlayer.Close();
            _notifyIcon.Visible = false;
            _notifyIcon.Dispose();
            _trayMenu.Dispose();
            base.OnFormClosing(e);
        }

        private void SaveState()
        {
            try
            {
                PlayerState state = new()
                {
                    Playlist = _playlistItems.Select(x => x.FilePath).ToList(),
                    SelectedIndex = listBoxPlaylist.SelectedIndex,
                    Volume = trackBarVolume.Value,
                    Shuffle = checkBoxShuffle.Checked,
                    Repeat = _repeatMode,
                    Theme = _themeMode
                };

                File.WriteAllText(_stateFilePath, JsonSerializer.Serialize(state, new JsonSerializerOptions
                {
                    WriteIndented = true
                }));
            }
            catch
            {
            }
        }

        private void LoadState()
        {
            if (!File.Exists(_stateFilePath))
            {
                return;
            }

            try
            {
                PlayerState? state = JsonSerializer.Deserialize<PlayerState>(File.ReadAllText(_stateFilePath));
                if (state is null)
                {
                    return;
                }

                AddFilesToPlaylist(state.Playlist);

                if (listBoxPlaylist.Items.Count > 0)
                {
                    listBoxPlaylist.SelectedIndex = Math.Clamp(state.SelectedIndex, 0, listBoxPlaylist.Items.Count - 1);
                }

                trackBarVolume.Value = Math.Clamp(state.Volume, trackBarVolume.Minimum, trackBarVolume.Maximum);
                _mediaPlayer.Volume = trackBarVolume.Value / 100.0;

                checkBoxShuffle.Checked = state.Shuffle;

                comboBoxRepeat.SelectedIndex = state.Repeat switch
                {
                    RepeatMode.One => 1,
                    RepeatMode.All => 2,
                    _ => 0
                };

                comboBoxTheme.SelectedIndex = state.Theme == ThemeMode.Dark ? 1 : 0;
            }
            catch
            {
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Space)
            {
                if (_playbackState == PlaybackState.Playing)
                {
                    buttonPause_Click(this, EventArgs.Empty);
                }
                else
                {
                    buttonPlay_Click(this, EventArgs.Empty);
                }

                return true;
            }

            if (keyData == Keys.Delete)
            {
                buttonRemove_Click(this, EventArgs.Empty);
                return true;
            }

            if (keyData == (Keys.Control | Keys.O))
            {
                buttonAdd_Click(this, EventArgs.Empty);
                return true;
            }

            if (keyData == (Keys.Control | Keys.F))
            {
                textBoxSearch.Focus();
                textBoxSearch.SelectAll();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void Form1_Load(object sender, EventArgs e)
        {


        }

        private ContextMenuStrip BuildTrayMenu()
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Show", null, (_, _) => RestoreFromTray());
            menu.Items.Add("Play/Pause", null, (_, _) => TogglePlayPause());
            menu.Items.Add("Next", null, (_, _) => PlayNextTrack(triggeredByMediaEnd: false));
            menu.Items.Add("Stop", null, (_, _) => StopPlayback());
            menu.Items.Add("Exit", null, (_, _) => Close());
            return menu;
        }

        private void Form1_Resize(object? sender, EventArgs e)
        {
            if (WindowState != FormWindowState.Minimized)
            {
                return;
            }

            Hide();
            _notifyIcon.ShowBalloonTip(800, "Music Player", "Running in system tray.", ToolTipIcon.Info);
        }

        private void RestoreFromTray()
        {
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
        }

        private void TogglePlayPause()
        {
            if (_playbackState == PlaybackState.Playing)
            {
                buttonPause_Click(this, EventArgs.Empty);
            }
            else
            {
                buttonPlay_Click(this, EventArgs.Empty);
            }
        }

        private void SetMiniMode(bool enabled)
        {
            _isMiniMode = enabled;

            listBoxPlaylist.Visible = !enabled;
            labelSearch.Visible = !enabled;
            textBoxSearch.Visible = !enabled;
            buttonClearSearch.Visible = !enabled;
            buttonAdd.Visible = !enabled;
            buttonRemove.Visible = !enabled;
            buttonClear.Visible = !enabled;
            buttonSavePlaylist.Visible = !enabled;
            buttonLoadPlaylist.Visible = !enabled;
            labelTheme.Visible = !enabled;
            comboBoxTheme.Visible = !enabled;

            if (enabled)
            {
                ClientSize = new Size(560, 160);
                FormBorderStyle = FormBorderStyle.FixedSingle;
                MaximizeBox = false;

                trackBarPosition.Location = new Point(12, 12);
                trackBarPosition.Size = new Size(536, 45);
                labelCurrentTime.Location = new Point(12, 40);
                labelTotalTime.Location = new Point(514, 40);

                buttonPrevious.Location = new Point(12, 62);
                buttonPlay.Location = new Point(96, 62);
                buttonPause.Location = new Point(180, 62);
                buttonStop.Location = new Point(264, 62);
                buttonNext.Location = new Point(348, 62);

                labelVolume.Location = new Point(12, 108);
                trackBarVolume.Location = new Point(64, 100);
                trackBarVolume.Size = new Size(170, 45);

                checkBoxShuffle.Location = new Point(248, 106);
                labelRepeat.Location = new Point(323, 108);
                comboBoxRepeat.Location = new Point(372, 104);
                comboBoxRepeat.Size = new Size(96, 23);

                buttonMiniMode.Location = new Point(474, 100);
                buttonMiniMode.Text = "Full Mode";
            }
            else
            {
                ClientSize = new Size(788, 385);
                FormBorderStyle = FormBorderStyle.Sizable;
                MaximizeBox = true;

                trackBarPosition.Location = new Point(12, 277);
                trackBarPosition.Size = new Size(764, 45);
                labelCurrentTime.Location = new Point(12, 304);
                labelTotalTime.Location = new Point(742, 304);

                buttonPrevious.Location = new Point(12, 321);
                buttonPlay.Location = new Point(114, 321);
                buttonPause.Location = new Point(216, 321);
                buttonStop.Location = new Point(318, 321);
                buttonNext.Location = new Point(420, 321);

                labelVolume.Location = new Point(548, 329);
                trackBarVolume.Location = new Point(606, 321);
                trackBarVolume.Size = new Size(170, 45);

                checkBoxShuffle.Location = new Point(12, 357);
                labelRepeat.Location = new Point(96, 357);
                comboBoxRepeat.Location = new Point(152, 354);
                comboBoxRepeat.Size = new Size(121, 23);

                buttonMiniMode.Location = new Point(680, 192);
                buttonMiniMode.Text = "Mini Mode";
            }
        }

        private void ApplyTheme()
        {
            bool dark = _themeMode == ThemeMode.Dark;
            System.Drawing.Color formBack = dark ? System.Drawing.Color.FromArgb(32, 32, 32) : SystemColors.Control;
            System.Drawing.Color formFore = dark ? System.Drawing.Color.Gainsboro : SystemColors.ControlText;
            System.Drawing.Color inputBack = dark ? System.Drawing.Color.FromArgb(45, 45, 48) : System.Drawing.Color.White;
            System.Drawing.Color inputFore = dark ? System.Drawing.Color.Gainsboro : SystemColors.WindowText;

            BackColor = formBack;
            ForeColor = formFore;
            ApplyThemeToControl(this, dark, formBack, formFore, inputBack, inputFore);
        }

        private static void ApplyThemeToControl(Control parent, bool dark, System.Drawing.Color formBack, System.Drawing.Color formFore, System.Drawing.Color inputBack, System.Drawing.Color inputFore)
        {
            foreach (Control control in parent.Controls)
            {
                control.BackColor = formBack;
                control.ForeColor = formFore;

                if (control is TextBox or ListBox or ComboBox)
                {
                    control.BackColor = inputBack;
                    control.ForeColor = inputFore;
                }

                if (control is Button button)
                {
                    button.FlatStyle = FlatStyle.Standard;
                    if (dark)
                    {
                        button.BackColor = System.Drawing.Color.FromArgb(60, 60, 60);
                        button.ForeColor = System.Drawing.Color.Gainsboro;
                    }
                }

                if (control.HasChildren)
                {
                    ApplyThemeToControl(control, dark, formBack, formFore, inputBack, inputFore);
                }
            }
        }
    }
}
