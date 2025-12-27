using Microsoft.Win32;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Music_Player_Musica_
{
    public partial class MainWindow : Window
    {
        private IWavePlayer outputDevice;
        private AudioFileReader audioFile;
        private string currentFilePath = "";
        private DispatcherTimer timer;
        private List<Track> likedTracks = new List<Track>();

        public int CurrentUserId { get; set; } = 0;

        public MainWindow()
        {
            InitializeComponent();
            InitializeTimer();
            LoadLikedTracks();

            lblCurrentTime.Content = "00:00";
            lblTotalTime.Content = "00:00";
            lblCurrentTrack.Content = "Нет трека";
        }

        private void InitializeTimer()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(500);
            timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (audioFile != null)
            {
                sliderPosition.Maximum = audioFile.TotalTime.TotalSeconds;
                sliderPosition.Value = audioFile.CurrentTime.TotalSeconds;
                lblCurrentTime.Content = audioFile.CurrentTime.ToString(@"mm\:ss");
                lblTotalTime.Content = audioFile.TotalTime.ToString(@"mm\:ss");
            }
        }

        private void LoadLikedTracks()
        {
            likedTracks.Clear();
            lstLiked.Items.Clear();
        }

        public void UpdateProfileDisplay()
        {
            if (CurrentUserId == 0)
            {
                txtProfileName.Text = "Гость";
                txtProfileEmail.Text = "Войдите в аккаунт";
                txtProfileName.IsReadOnly = true;
                btnSaveNickname.Visibility = Visibility.Collapsed;
            }
            else
            {
                var userInfo = DbHelper.GetUserInfo(CurrentUserId);
                if (userInfo.HasValue)
                {
                    txtProfileName.Text = userInfo.Value.Username;
                    txtProfileEmail.Text = userInfo.Value.Email;
                }
                else
                {
                    txtProfileName.Text = "Ошибка загрузки";
                    txtProfileEmail.Text = "Ошибка";
                }

                txtProfileName.IsReadOnly = false;
                btnSaveNickname.Visibility = Visibility.Visible;
            }
        }

        private void BtnSaveNickname_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentUserId == 0)
            {
                MessageBox.Show("Гости не могут менять никнейм.");
                return;
            }

            string newUsername = txtProfileName.Text.Trim();

            if (string.IsNullOrWhiteSpace(newUsername))
            {
                MessageBox.Show("Никнейм не может быть пустым!");
                return;
            }

            var currentInfo = DbHelper.GetUserInfo(CurrentUserId);
            if (currentInfo.HasValue && newUsername == currentInfo.Value.Username)
            {
                MessageBox.Show("Никнейм не изменился.");
                return;
            }

            bool success = DbHelper.UpdateUsername(CurrentUserId, newUsername);

            if (success)
            {
                MessageBox.Show("Никнейм успешно изменён!");
                UpdateProfileDisplay();
            }
        }

        private void BtnOpenFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Audio Files|*.mp3;*.wav";
            if (dlg.ShowDialog() == true)
            {
                StopPlayback();
                currentFilePath = dlg.FileName;
                lblCurrentTrack.Content = System.IO.Path.GetFileName(currentFilePath);
            }
        }
        private void BtnPlay_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath)) return;

            if (outputDevice == null)
            {
                outputDevice = new WaveOutEvent();
                audioFile = new AudioFileReader(currentFilePath);
                outputDevice.Init(audioFile);
                outputDevice.PlaybackStopped += OutputDevice_PlaybackStopped;
            }

            outputDevice.Play();
            timer.Start();
        }

        private void BtnPause_Click(object sender, RoutedEventArgs e)
        {
            outputDevice?.Pause();
            timer.Stop();
        }

        private void BtnStop_Click(object sender, RoutedEventArgs e)
        {
            StopPlayback();
        }

        private void StopPlayback()
        {
            timer.Stop();

            if (outputDevice != null)
            {
                outputDevice.Stop();
            }

            if (audioFile != null)
            {
                audioFile.CurrentTime = TimeSpan.Zero;
                sliderPosition.Value = 0;
                lblCurrentTime.Content = "00:00";
                lblTotalTime.Content = "00:00";
            }
        }

        private void OutputDevice_PlaybackStopped(object sender, StoppedEventArgs e)
        {
            StopPlayback();
        }

        private void sliderPosition_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (audioFile != null && outputDevice != null && outputDevice.PlaybackState == PlaybackState.Playing)
            {
                audioFile.CurrentTime = TimeSpan.FromSeconds(sliderPosition.Value);
            }
        }

        private void BtnLike_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                MessageBox.Show("Выберите трек!");
                return;
            }

            Track track = new Track
            {
                Title = System.IO.Path.GetFileNameWithoutExtension(currentFilePath),
                Artist = "Неизвестно",
                FilePath = currentFilePath
            };

            if (likedTracks.Exists(t => t.FilePath == track.FilePath))
            {
                MessageBox.Show("Трек уже в понравившихся!");
                return;
            }

            likedTracks.Add(track);
            lstLiked.Items.Add($"{track.Title} — {track.Artist}");

            if (CurrentUserId != 0)
            {
                int trackId = DbHelper.GetOrAddTrack(track.FilePath, track.Title, track.Artist);
                DbHelper.AddLike(CurrentUserId, trackId);
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            StopPlayback();
            outputDevice?.Dispose();
            audioFile?.Dispose();
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            StopPlayback();
            outputDevice?.Dispose();
            audioFile?.Dispose();
            base.OnClosed(e);
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e) { }
        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e) { }
    }

    public class Track
    {
        public string Title { get; set; }
        public string Artist { get; set; }
        public string FilePath { get; set; }
    }
}
