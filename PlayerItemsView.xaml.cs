using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;

namespace BuckshotRoullet
{
    public partial class PlayerItemsView : ContentView
    {
        
        public event EventHandler GlassClicked;
        public event EventHandler SawClicked;
        public event EventHandler CuffsClicked;
        public event EventHandler CigsClicked;

        public PlayerItemsView()
        {
            InitializeComponent();
        }

        
        public void UpdateItems(Dictionary<string, int> inventory)
        {
            BtnGlass.Text = $"GLASS: {inventory["Glass"]}";
            BtnGlass.IsEnabled = inventory["Glass"] > 0;

            BtnSaw.Text = $"SAW: {inventory["Saw"]}";
            BtnSaw.IsEnabled = inventory["Saw"] > 0;

            BtnCuffs.Text = $"CUFFS: {inventory["Handcuffs"]}";
            BtnCuffs.IsEnabled = inventory["Handcuffs"] > 0;

            BtnCigs.Text = $"CIGS: {inventory["Cigs"]}";
            BtnCigs.IsEnabled = inventory["Cigs"] > 0;
        }

        
        private void OnGlassClicked(object sender, EventArgs e) => GlassClicked?.Invoke(this, EventArgs.Empty);
        private void OnSawClicked(object sender, EventArgs e) => SawClicked?.Invoke(this, EventArgs.Empty);
        private void OnHandcuffsClicked(object sender, EventArgs e) => CuffsClicked?.Invoke(this, EventArgs.Empty);
        private void OnCigsClicked(object sender, EventArgs e) => CigsClicked?.Invoke(this, EventArgs.Empty);
    }
}