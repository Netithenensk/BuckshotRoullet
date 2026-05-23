using System;
using System.Collections.Generic;
using System.Linq; 

namespace BuckshotRoullet
{
    public class Gun
    {
        private List<bool> _magazine;
        private Random _random;

        public Gun()
        {
            _magazine = new List<bool>();
            _random = new Random();
        }

        public void LoadMagazine(int liveRounds, int blankRounds)
        {
            _magazine.Clear();
            for (int i = 0; i < liveRounds; i++) _magazine.Add(true);
            for (int i = 0; i < blankRounds; i++) _magazine.Add(false);
            ShuffleMagazine();
        }

        private void ShuffleMagazine()
        {
            int n = _magazine.Count;
            while (n > 1)
            {
                n--;
                int k = _random.Next(n + 1);
                bool value = _magazine[k];
                _magazine[k] = _magazine[n];
                _magazine[n] = value;
            }
        }

        public bool? Shoot()
        {
            if (_magazine.Count == 0) return null;
            bool isLive = _magazine[0];
            _magazine.RemoveAt(0);
            return isLive;
        }

        public bool? PeekNextRound()
        {
            if (_magazine.Count == 0) return null;
            return _magazine[0];
        }

        public int RemainingRounds => _magazine.Count;

        
        public int LiveCount => _magazine.Count(x => x == true);
        public int BlankCount => _magazine.Count(x => x == false);
    }
}