using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage; 
using System;

namespace BuckshotRoullet;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
        VolumeSlider.Value = Preferences.Default.Get("MusicVolume", 0.5);
        LoadSettings();
    }

    private void LoadSettings()
    {

        VolumeSlider.Value = Preferences.Default.Get("MusicVolume", 0.5);
        SfxSwitch.IsToggled = Preferences.Default.Get("SfxOn", true);
    }
    private void OnVolumeChanged(object sender, ValueChangedEventArgs e)
    {
        AudioService.SetVolume(e.NewValue);
    }



    private void OnSfxToggled(object sender, ToggledEventArgs e)
    {
        
        Preferences.Default.Set("SfxOn", e.Value);
    }

    private async void OnResetScoreClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("WARNING", "Reset your High Score to 0?", "YES", "CANCEL");
        if (confirm)
        {
            
            await DisplayAlert("Done", "Score reset request sent.", "OK");
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}