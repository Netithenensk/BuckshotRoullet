using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BuckshotRoullet;

public partial class GamePage : ContentPage
{
    private Gun _gun;
    private MediaService _mediaService;
    private Random _rnd = new Random();
    private FirebaseService _firebaseService = new FirebaseService();
    private IDispatcherTimer _turnTimer;
    private int _timeRemaining = 60;


    private int _playerHealth = 4;
    private int _dealerHealth = 4;
    private int _damage = 1;
    private bool _isDealerHandcuffed = false;
    private bool _isPlayerHandcuffed = false;

    
    private int _currentPrize = 0;

    
    private bool _dealerKnowsNextShell = false;
    private bool _dealerSawLive = false;

    
    private Dictionary<string, int> _playerInventory = new Dictionary<string, int>
    { { "Glass", 0 }, { "Saw", 0 }, { "Handcuffs", 0 }, { "Cigs", 0 } };

    private Dictionary<string, int> _dealerInventory = new Dictionary<string, int>
    { { "Glass", 0 }, { "Saw", 0 }, { "Handcuffs", 0 }, { "Cigs", 0 } };

    public GamePage(Gun loadedGun)
    {
        InitializeComponent();
        InitializeTimer();
        _gun = loadedGun;
        _mediaService = new MediaService();

        
        Dispatcher.Dispatch(async () => await StartNewRoundSequence());
        
    }

    
    public void SetStatus(string text, Color color)
    {
        StatusLabel.Text = text;
        StatusLabel.TextColor = color;
    }

    
    public Gun CurrentGun => _gun;

    public int Damage
    {
        get => _damage;
        set => _damage = value;
    }

    public bool IsDealerHandcuffed
    {
        get => _isDealerHandcuffed;
        set => _isDealerHandcuffed = value;
    }

    public int PlayerHealth
    {
        get => _playerHealth;
        set => _playerHealth = value;
    }
    private async Task StartNewRoundSequence()
    {
        SetButtonsEnabled(false);
        UpdateUI();

        int liveCount = _rnd.Next(1, 5);
        int blankCount = _rnd.Next(1, 5);

        StatusLabel.Text = "LOADING SHELLS...";
        StatusLabel.TextColor = Colors.White;
        await Task.Delay(1500);

        StatusLabel.Text = $"{liveCount} LIVE, {blankCount} BLANK";
        StatusLabel.TextColor = Colors.Red;

        await _mediaService.SpeakAsync($"{liveCount} live, {blankCount} blank.");
        await Task.Delay(3000);

        _gun.LoadMagazine(liveCount, blankCount);

        
        GrantItemsToBoth(2);

        StatusLabel.Text = "INSERTING MAGAZINE...";
        StatusLabel.TextColor = Colors.White;
        await Task.Delay(1500);

        UpdateUI();
        StatusLabel.Text = "YOUR TURN";
        SetButtonsEnabled(true);
        StartPlayerTimer();
    }
    private void StartPlayerTimer()
    {
        _timeRemaining = 60; 
        TimerLabel.Text = "01:00";
        TimerLabel.TextColor = Colors.White;
        _turnTimer.Start(); 
    }

    private void StopPlayerTimer()
    {
        _turnTimer.Stop();
    }
    private void InitializeTimer()
    {
        _turnTimer = Application.Current.Dispatcher.CreateTimer();
        _turnTimer.Interval = TimeSpan.FromSeconds(1); 
        _turnTimer.Tick += OnTimerTick;
    }


    
    private void OnTimerTick(object sender, EventArgs e)
    {
        _timeRemaining--;

        
        TimerLabel.Text = $"{_timeRemaining / 60:D2}:{_timeRemaining % 60:D2}";

        
        if (_timeRemaining <= 10)
            TimerLabel.TextColor = Colors.Red;

        
        if (_timeRemaining <= 0)
        {
            _turnTimer.Stop();
            HandleTimeOut();
        }
    }

    
    private async void HandleTimeOut()
    {
        SetStatus("TIME'S UP! SHOOTING SELF...", Colors.Red);
        SetButtonsEnabled(false);
        await GunImage.RotateTo(90, 200);

        
        await ProcessShot(_gun.Shoot(), "Self");
    }
    private void GrantItemsToBoth(int amount)
    {
        string[] types = { "Glass", "Saw", "Handcuffs", "Cigs" };
        for (int i = 0; i < amount; i++)
        {
            string pItem = types[_rnd.Next(types.Length)];
            if (_playerInventory[pItem] < 8) _playerInventory[pItem]++;

            string dItem = types[_rnd.Next(types.Length)];
            if (_dealerInventory[dItem] < 8) _dealerInventory[dItem]++;
        }
    }

    
    public void UpdateUI()
    {
        if (CashLabel != null)
            CashLabel.Text = $"CASH: ${_currentPrize:N0}";

        PlayerHeartsPanel.Children.Clear();
        DealerHeartsPanel.Children.Clear();

        for (int i = 0; i < _playerHealth; i++)
            PlayerHeartsPanel.Children.Add(new Label { Text = "|", TextColor = Colors.GreenYellow, FontSize = 24, FontAttributes = FontAttributes.Bold });

        for (int i = 0; i < _dealerHealth; i++)
            DealerHeartsPanel.Children.Add(new Label { Text = "|", TextColor = Colors.Red, FontSize = 24, FontAttributes = FontAttributes.Bold });

        AmmoLabel.Text = $"{_gun.RemainingRounds} rounds left";

        
        PlayerItems.UpdateItems(_playerInventory);

        UpdateDealerInventoryLabel();
    }

    private void UpdateDealerInventoryLabel()
    {
        List<string> items = new List<string>();
        if (_dealerInventory["Glass"] > 0) items.Add($"GLASS({_dealerInventory["Glass"]})");
        if (_dealerInventory["Saw"] > 0) items.Add($"SAW({_dealerInventory["Saw"]})");
        if (_dealerInventory["Handcuffs"] > 0) items.Add($"CUFFS({_dealerInventory["Handcuffs"]})");
        if (_dealerInventory["Cigs"] > 0) items.Add($"CIGS({_dealerInventory["Cigs"]})");

        DealerItemsLabel.Text = items.Count > 0 ? "DEALER: " + string.Join(", ", items) : "DEALER: EMPTY";
    }

    private void SetButtonsEnabled(bool isEnabled)
    {
        BtnShootDealer.IsEnabled = isEnabled;
        BtnShootSelf.IsEnabled = isEnabled;

        
        PlayerItems.IsEnabled = isEnabled;
    }

    
    private bool TryUseItem(string item)
    {
        if (_playerInventory[item] > 0)
        {
            _playerInventory[item]--;
            UpdateUI();
            return true;
        }
        return false;
    }

    private void OnGlassClicked(object sender, EventArgs e)
    {
        if (TryUseItem("Glass"))
        {
            Item item = new Glass();
            item.Use(this);
        }
    }

    private void OnSawClicked(object sender, EventArgs e)
    {
        if (TryUseItem("Saw"))
        {
            Item item = new Saw();
            item.Use(this);
        }
    }

    private void OnHandcuffsClicked(object sender, EventArgs e)
    {
        if (TryUseItem("Handcuffs"))
        {
            Item item = new Handcuffs();
            item.Use(this);
        }
    }

    private void OnCigsClicked(object sender, EventArgs e)
    {
        if (TryUseItem("Cigs"))
        {
            Item item = new Cigs();
            item.Use(this);
        }
    }


    private async void OnShootDealerClicked(object sender, EventArgs e)
    {
        StopPlayerTimer();
        SetButtonsEnabled(false);
        await GunImage.RotateTo(-90, 200); 
        await ProcessShot(_gun.Shoot(), "Dealer");
    }

    private async void OnShootSelfClicked(object sender, EventArgs e)
    {
        StopPlayerTimer();
        SetButtonsEnabled(false);
        await GunImage.RotateTo(90, 200); 
        await ProcessShot(_gun.Shoot(), "Self");
    }

    private async Task ProcessShot(bool? isLive, string target)
    {
        _dealerKnowsNextShell = false;

        
        int shotDamage = _damage;
        _damage = 1;

        if (target == "Dealer")
        {
            if (isLive == true)
            {
                _dealerHealth -= shotDamage; 
                StatusLabel.Text = $"BANG! HIT DEALER (-{shotDamage})";
                StatusLabel.TextColor = Colors.Red;
                await _mediaService.SpeakAsync("Bang.");
            }
            else
            {
                StatusLabel.Text = "CLICK. BLANK.";
                StatusLabel.TextColor = Colors.Gray;
                await _mediaService.SpeakAsync("Click.");
            }
            await Task.Delay(1500);
            await EndPlayerTurn(false);
        }
        else 
        {
            if (isLive == true)
            {
                _playerHealth -= shotDamage; 
                StatusLabel.Text = $"BANG! SHOT YOURSELF (-{shotDamage})";
                StatusLabel.TextColor = Colors.Red;
                await _mediaService.SpeakAsync("Bang.");
                await Task.Delay(1500);
                await EndPlayerTurn(false);
            }
            else
            {
                StatusLabel.Text = "CLICK. EXTRA TURN.";
                StatusLabel.TextColor = Colors.Green;
                await _mediaService.SpeakAsync("Click.");
                await Task.Delay(1500);
                await EndPlayerTurn(true);
            }
        }
    }

    private async Task EndPlayerTurn(bool keepTurn)
    {
        _damage = 1; 
        UpdateUI();

        if (CheckGameOver())
        {
            await HandleRoundEnd();
            return;
        }

        if (_gun.RemainingRounds == 0)
        {
            await StartNewRoundSequence();
            return;
        }

        if (keepTurn)
        {
            StatusLabel.Text = "YOUR TURN AGAIN";
            SetButtonsEnabled(true);
            StartPlayerTimer();
        }
        else if (_isDealerHandcuffed)
        {
            StatusLabel.Text = "DEALER CUFFED! YOUR TURN";
            _isDealerHandcuffed = false;
            SetButtonsEnabled(true);
            StartPlayerTimer();
        }
        else
        {
            StatusLabel.Text = "DEALER'S TURN";
            await ExecuteDealerAI();
        }
    }

    
    private async Task ExecuteDealerAI()
    {
        SetButtonsEnabled(false);
        _damage = 1;

        bool turnOver = false;
        while (!turnOver)
        {
            await Task.Delay(1500);

            
            if (CheckGameOver())
            {
                await HandleRoundEnd();
                return;
            }

            if (_gun.RemainingRounds == 0)
            {
                await StartNewRoundSequence();
                return;
            }

            
            if (await TryUseDealerItems())
            {
                UpdateUI();
                continue;
            }

            
            int live = _gun.LiveCount;
            int blank = _gun.BlankCount;
            bool shootPlayer;

            
            if (_dealerKnowsNextShell) shootPlayer = _dealerSawLive;
            else shootPlayer = (live >= blank);

            if (shootPlayer)
            {
                StatusLabel.Text = "DEALER AIMS AT YOU...";
                await GunImage.RotateTo(90, 200);
                await Task.Delay(1000);

                bool? res = _gun.Shoot();
                _dealerKnowsNextShell = false;

                
                int shotDamage = _damage;
                _damage = 1;
                UpdateUI();

                if (res == true)
                {
                    _playerHealth -= shotDamage;
                    StatusLabel.Text = $"BANG! DEALER HIT YOU (-{shotDamage})";
                    StatusLabel.TextColor = Colors.Red;
                    await _mediaService.SpeakAsync("Bang.");
                    turnOver = true;
                }
                else
                {
                    StatusLabel.Text = "CLICK. DEALER MISSED.";
                    StatusLabel.TextColor = Colors.Gray;
                    await _mediaService.SpeakAsync("Click.");
                    turnOver = true;
                }
            }
            else 
            {
                StatusLabel.Text = "DEALER AIMS AT HIMSELF...";
                await GunImage.RotateTo(-90, 200);
                await Task.Delay(1000);

                bool? res = _gun.Shoot();
                _dealerKnowsNextShell = false;

                
                int shotDamage = _damage;
                _damage = 1;
                UpdateUI();

                if (res == true)
                {
                    _dealerHealth -= shotDamage;
                    StatusLabel.Text = $"BANG! DEALER SHOT HIMSELF (-{shotDamage})";
                    StatusLabel.TextColor = Colors.Red;
                    await _mediaService.SpeakAsync("Bang.");
                    turnOver = true;
                }
                else
                {
                    StatusLabel.Text = "CLICK. DEALER EXTRA TURN.";
                    StatusLabel.TextColor = Colors.Green;
                    await _mediaService.SpeakAsync("Click.");
                    
                }
            }
        }

        await Task.Delay(1000);
        UpdateUI();

        if (CheckGameOver())
        {
            await HandleRoundEnd();
            return;
        }

        
        if (_isPlayerHandcuffed)
        {
            _isPlayerHandcuffed = false;
            StatusLabel.Text = "YOU ARE CUFFED! DEALER AGAIN.";
            StatusLabel.TextColor = Colors.Orange;
            await ExecuteDealerAI();
        }
        else
        {
            StatusLabel.Text = "YOUR TURN";
            StatusLabel.TextColor = Colors.White;
            SetButtonsEnabled(true);
            StartPlayerTimer();
        }
    }

    
    private async Task<bool> TryUseDealerItems()
    {
        
        if (_dealerHealth < 4 && _dealerInventory["Cigs"] > 0)
        {
            _dealerInventory["Cigs"]--;
            _dealerHealth++;
            StatusLabel.Text = "DEALER SMOKED (+1 CHARGE)";
            await Task.Delay(1500);
            return true;
        }

        
        if (!_dealerKnowsNextShell && _gun.RemainingRounds > 1 && _dealerInventory["Glass"] > 0)
        {
            _dealerInventory["Glass"]--;
            bool? next = _gun.PeekNextRound();
            _dealerKnowsNextShell = true;
            _dealerSawLive = (next == true);
            StatusLabel.Text = "DEALER USED GLASS";
            StatusLabel.TextColor = Colors.Purple;
            await Task.Delay(1500);
            return true;
        }

        
        bool likelyLive = (_gun.LiveCount > _gun.BlankCount) || (_dealerKnowsNextShell && _dealerSawLive);
        if (likelyLive && _damage == 1 && _dealerInventory["Saw"] > 0)
        {
            _dealerInventory["Saw"]--;
            _damage = 2;
            StatusLabel.Text = "DEALER USED SAW (2x DAMAGE)";
            StatusLabel.TextColor = Colors.Red;
            await Task.Delay(1500);
            return true;
        }

        
        if (!_isPlayerHandcuffed && _dealerInventory["Handcuffs"] > 0 && _gun.RemainingRounds > 1)
        {
            _dealerInventory["Handcuffs"]--;
            _isPlayerHandcuffed = true;
            StatusLabel.Text = "DEALER CUFFED YOU";
            StatusLabel.TextColor = Colors.Orange;
            await Task.Delay(1500);
            return true;
        }

        return false;
    }

    private bool CheckGameOver()
    {
        return (_playerHealth <= 0 || _dealerHealth <= 0);
    }


    private async Task HandleRoundEnd()
    {
        if (_playerHealth <= 0)
        {
            _currentPrize = 0;
            UpdateUI();

            // --- תוספת למסד הנתונים: רישום הפסד ---
            // שולח (ניצחון: שקר, פרס: 0, כמות סבבים: 1)
            await _firebaseService.SaveGameToHistory(false, 0, 1);
            await _firebaseService.UpdateUserStats(false, 0);

            await DisplayAlert("YOU DIED", "You lost everything.", "Main Menu");
            await Navigation.PopModalAsync();
        }
        else if (_dealerHealth <= 0)
        {
            if (_currentPrize == 0) _currentPrize = 1000;
            else _currentPrize *= 2;

            UpdateUI();

            bool doubleOrNothing = await DisplayAlert(
                "VICTORY!",
                $"You won ${_currentPrize:N0}.\nDouble or Nothing?",
                "YES (Risk it)",
                "NO (Cash out)");

            if (doubleOrNothing)
            {
                _playerHealth = 4;
                _dealerHealth = 4;
                _damage = 1;
                await StartNewRoundSequence();
            }
            else
            {
                // --- תוספת למסד הנתונים: רישום ניצחון ופרישה ---
                // שולח (ניצחון: אמת, פרס: הנוכחי, כמות סבבים: 1)
                await _firebaseService.SaveGameToHistory(true, _currentPrize, 1);
                await _firebaseService.UpdateUserStats(true, _currentPrize);

                await _firebaseService.SaveHighScore(_currentPrize);
                await DisplayAlert("CASH OUT", $"Saved ${_currentPrize:N0} to High Score!", "OK");
                await Navigation.PopModalAsync();
            }
        }
    }
}