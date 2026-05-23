using Microsoft.Maui.Controls;
using System;

namespace BuckshotRoullet;

public partial class TutorialPage : ContentPage
{
    public TutorialPage()
    {
        InitializeComponent();
    }

    private void ShowItem(string text)
    {
        ItemDescriptionLabel.Text = text;
        ItemDescriptionFrame.IsVisible = true;
    }

    
    private void OnHandcuffsClicked(object sender, EventArgs e)
    {
        ShowItem("Handcuffs : The Dealer skips their next turn. This allows you to play two turns in a row.");
    }

    
    private void OnKnifeClicked(object sender, EventArgs e)
    {
        ShowItem("Hand Saw : Cuts the barrel. The next shot will deal 2 damage instead of 1.");
    }

    
    private void OnAppleClicked(object sender, EventArgs e)
    {
        ShowItem("Cigarettes : Relaxes your nerves. Restores 1 Charge (Health).");
    }

    
    private void OnMagnifyingGlassClicked(object sender, EventArgs e)
    {
        ShowItem("Magnifying Glass: Lets you peek into the chamber to see if the next shell is Live or Blank.");
    }


    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}