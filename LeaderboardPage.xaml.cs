using Microsoft.Maui.Controls;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace BuckshotRoullet 
{
    public partial class LeaderboardPage : ContentPage
    {
        private FirebaseService _firebaseService = new FirebaseService();

        public LeaderboardPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadLeaderboard();
        }

        private async Task LoadLeaderboard()
        {
            try
            {
                LoadingIndicator.IsRunning = true;

                var topPlayers = await _firebaseService.GetGlobalLeaderboard();

                LeaderboardList.ItemsSource = topPlayers;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Could not load scores", "OK");
            }
            finally
            {
                LoadingIndicator.IsRunning = false;
            }
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopModalAsync();
        }
    }
}