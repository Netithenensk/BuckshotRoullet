using Plugin.Maui.Audio;
using Microsoft.Maui.Storage;
using System;

namespace BuckshotRoullet
{
    public static class AudioService
    {
        private static IAudioPlayer _player;

        public static async void PlayMusic()
        {
            
            if (_player != null && _player.IsPlaying)
                return;

            try
            {
                var audioStream = await FileSystem.OpenAppPackageFileAsync("music.mp3");
                _player = AudioManager.Current.CreatePlayer(audioStream);
                _player.Loop = true;

                
                _player.Volume = Preferences.Default.Get("MusicVolume", 0.5);

                _player.Play();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Audio Error: {ex.Message}");
            }
        }

        public static void SetVolume(double volume)
        {
            if (_player != null)
            {
                _player.Volume = volume;
            }
            
            Preferences.Default.Set("MusicVolume", volume);
        }
    }
}