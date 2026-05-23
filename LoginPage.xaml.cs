using Microsoft.Maui.Controls;
using System;

namespace BuckshotRoullet;

public partial class LoginPage : ContentPage
{
    
    private FirebaseService _firebaseService = new FirebaseService();

    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        
        string email = EmailEntry.Text;
        string password = PasswordEntry.Text;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlert("Error", "Please enter email and password", "OK");
            return;
        }

        
        if (sender is Button btn) btn.IsEnabled = false;

        bool success = await _firebaseService.Login(email, password);

        if (sender is Button btn2) btn2.IsEnabled = true;

        if (success)
        {

            await Navigation.PushModalAsync(new MainMenuPage());
        }
        else
        {
            await DisplayAlert("Login Failed", "Incorrect email or password.", "Try Again");
        }
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        string email = EmailEntry.Text;
        string password = PasswordEntry.Text;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlert("Error", "Please enter email and password", "OK");
            return;
        }

        bool success = await _firebaseService.Register(email, password);

        if (success)
        {
            await DisplayAlert("Welcome", "Account created successfully! Please Log In.", "OK");
        }
        else
        {
            await DisplayAlert("Error", "Registration failed. Email might be taken.", "OK");
        }
    }
}