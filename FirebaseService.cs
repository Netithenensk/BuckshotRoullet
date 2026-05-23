using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase.Database;
using Firebase.Database.Query;
using Firebase.Auth;
using Firebase.Auth.Providers;

namespace BuckshotRoullet
{
    public class FirebaseService
    {

        private const string ApiKey = "AIzaSyCbTbzPSIbmZSuVNsXK7o2lmy_P9NsBKQg";
        private const string BaseUrl = "https://buckshotroullet-99d27-default-rtdb.firebaseio.com/";
        private const string AuthDomain = "buckshotroullet-99d27.firebaseapp.com";

        private readonly FirebaseAuthClient _authClient;
        private readonly FirebaseClient _firebaseClient;

        public static string CurrentUserId { get; private set; }
        public static string CurrentUserName { get; private set; }

        public FirebaseService()
        {
            var config = new FirebaseAuthConfig
            {
                ApiKey = ApiKey,
                AuthDomain = AuthDomain,
                Providers = new FirebaseAuthProvider[]
                {
                    new EmailProvider()
                }
            };

            _authClient = new FirebaseAuthClient(config);
            _firebaseClient = new FirebaseClient(BaseUrl);
        }

        public async Task<bool> Login(string email, string password)
        {
            try
            {

                var userCredential = await _authClient.SignInWithEmailAndPasswordAsync(email, password);
                CurrentUserId = userCredential.User.Uid;
                CurrentUserName = email.Split('@')[0];
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> Register(string email, string password)
        {
            try
            {
                await _authClient.CreateUserWithEmailAndPasswordAsync(email, password);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> SaveHighScore(int newScore)
        {
            if (string.IsNullOrEmpty(CurrentUserId)) return false;

            try
            {

                int currentScore = await GetUserHighScore();


                if (newScore > currentScore)
                {
                    await _firebaseClient
                        .Child("users")
                        .Child(CurrentUserId)
                        .PutAsync(new { HighScore = newScore, Name = CurrentUserName });

                    return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<int> GetUserHighScore()
        {
            if (string.IsNullOrEmpty(CurrentUserId)) return 0;

            try
            {

                var userSnapshot = await _firebaseClient
                    .Child("users")
                    .Child(CurrentUserId)
                    .OnceSingleAsync<UserDataType>();

                return userSnapshot != null ? userSnapshot.HighScore : 0;
            }
            catch
            {
                return 0;
            }
        }

        
        public async Task SaveGameToHistory(bool won, int prize, int rounds)
        {
            if (string.IsNullOrEmpty(CurrentUserId)) return;

            var historyEntry = new GameHistoryEntry
            {
                Date = DateTime.Now.ToString("g"),
                Won = won,
                Prize = prize,
                Rounds = rounds
            };

            await _firebaseClient.Child("gameHistory").Child(CurrentUserId).PostAsync(historyEntry);
        }

        
        public async Task UpdateUserStats(bool won, int prize)
        {
            var currentData = await _firebaseClient.Child("users").Child(CurrentUserId).OnceSingleAsync<UserDataType>();
            if (currentData == null) return;

            currentData.TotalGames++;
            currentData.TotalPrizeWon += prize;
            if (won) currentData.TotalWins++;

            await _firebaseClient.Child("users").Child(CurrentUserId).PutAsync(currentData);
        }

        
        public async Task<List<UserDataType>> GetGlobalLeaderboard()
        {
            
            var allUsers = await _firebaseClient.Child("users").OnceAsync<UserDataType>();

            
            return allUsers
                .Select(u => u.Object)
                .OrderByDescending(u => u.HighScore)
                .Take(10)
                .ToList();
        }

        public class UserDataType
        {
            public string Name { get; set; }
            public int HighScore { get; set; }
            public int TotalGames { get; set; }
            public int TotalWins { get; set; }
            public int TotalPrizeWon { get; set; }
        }

        public class GameHistoryEntry
        {
            public string Date { get; set; }
            public bool Won { get; set; }
            public int Prize { get; set; }
            public int Rounds { get; set; }
        }
    }
}