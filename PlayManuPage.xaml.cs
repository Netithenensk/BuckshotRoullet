using Microsoft.Maui.Controls;
using System;

namespace BuckshotRoullet;

public partial class PlayMenuPage : ContentPage
{
    public PlayMenuPage()
    {
        InitializeComponent();
    }

    private async void OnPlayWithFriendClicked(object sender, EventArgs e)
    {
        Gun gun = new Gun();
        gun.LoadMagazine(3, 3);
        await Navigation.PushModalAsync(new GamePage(gun));
    }

    private async void OnTutorialClicked(object sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new TutorialPage());
    }

    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new SettingsPage());
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}