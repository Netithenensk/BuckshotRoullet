using Microsoft.Maui.Controls;
using System;
using System.Threading.Tasks;

namespace BuckshotRoullet;

public partial class MainMenuPage : ContentPage
{
    private FirebaseService _firebaseService = new FirebaseService();

    public MainMenuPage()
    {
        InitializeComponent();
    }

    
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        
        AudioService.PlayMusic();

        
        await LoadScore();
    }

    private async Task LoadScore()
    {
        
        int score = await _firebaseService.GetUserHighScore();

        
        HighScoreLabel.Text = $"${score:N0}";
    }

    private async void OnStartGameClicked(object sender, EventArgs e)
    {
        
        Gun newGun = new Gun();
        await Navigation.PushModalAsync(new GamePage(newGun));
    }

    
    private async void OnTutorialClicked(object sender, EventArgs e)
    {
        
        await Navigation.PushModalAsync(new TutorialPage());
    }
    private async void OnLeaderboardClicked(object sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new LeaderboardPage());
    }

    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        
        await Navigation.PushModalAsync(new SettingsPage());
    }
}