using Microsoft.Maui.Graphics;

namespace BuckshotRoullet
{
    
    public abstract class Item
    {
        public string Name { get; protected set; }
        public abstract void Use(GamePage game);
    }

    
    public class Glass : Item
    {
        public Glass() { Name = "Glass"; }
        public override void Use(GamePage game)
        {
            bool? next = game.CurrentGun.PeekNextRound();
            if (next == true)
                game.SetStatus("IT IS LIVE (RED)", Colors.Red);
            else
                game.SetStatus("IT IS BLANK (GREEN)", Colors.Green);
        }
    }

    
    public class Saw : Item
    {
        public Saw() { Name = "Saw"; }
        public override void Use(GamePage game)
        {
            game.Damage = 2;
            game.SetStatus("SAWED OFF (2x DAMAGE)", Colors.Orange);
        }
    }

    
    public class Handcuffs : Item
    {
        public Handcuffs() { Name = "Handcuffs"; }
        public override void Use(GamePage game)
        {
            game.IsDealerHandcuffed = true;
            game.SetStatus("DEALER HANDCUFFED", Colors.White);
        }
    }

    
    public class Cigs : Item
    {
        public Cigs() { Name = "Cigs"; }
        public override void Use(GamePage game)
        {
            if (game.PlayerHealth >= 4)
            {
                game.SetStatus("MAX HEALTH", Colors.White);
                return;
            }

            game.PlayerHealth++;
            game.UpdateUI();
            game.SetStatus("SMOKED (+1 HP)", Colors.White);
        }
    }
}