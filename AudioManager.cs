using Microsoft.Maui.Media;
namespace BuckshotRoullet
{
    public class MediaService
    {
        

        public async Task SpeakAsync(string text)
        {
            
            bool isSfxOn = Preferences.Default.Get("SfxOn", true);

            if (!isSfxOn) return; 

            try
            {
                await TextToSpeech.Default.SpeakAsync(text);
            }
            catch { }
        }

        public async Task PlaySound(string soundName)
        {
            
            if (!Preferences.Default.Get("SfxOn", true)) return;

            
        }

        

    }
}
