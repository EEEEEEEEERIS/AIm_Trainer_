using System.Runtime;

namespace Aim_Trainer.Model.GameData
{
    public class Round
    {
        public int Points { get; set; }
        public int Clicks { get; set; }
        public int Hits { get; set; }
        private const string NoHitSymbol = "(꒪▿꒪)";
        private const string AwardSymbol = "♛";
        public string Award => CrownEvent ? " " + AwardSymbol : "";
        public string NoHitEmoticon => NoHitEvent ? " " + NoHitSymbol : "";
        public bool NoHitEvent { get; set; }
        public bool CrownEvent { get; set; }
        public int RemainingPlaytime { get; set; }
        public int Hitquote
        {
            get
            {
                if (Clicks <= 0)
                {
                    return 0;
                }

                return Hits * 100 / Clicks;
            }
        }
        public string Extra => (Award + NoHitEmoticon).Trim();

        public void Reset(int playTime)
        {
            Points = 0;
            Clicks = 0;
            Hits = 0;
            NoHitEvent = false;
            CrownEvent = false;
            RemainingPlaytime = playTime;
        }

        public void RegisterHit(int gainedPoints)
        {
            Points += gainedPoints;
            if (gainedPoints > 0) Hits++;
        }
        public void RegisterClick()
        {
            Clicks++;
        }
        public void PlaytimeCounter()
        {
            RemainingPlaytime = RemainingPlaytime - 1;
        }


        public bool HasSecretEnding(GameSettings settings)
         => settings.PlayTime == 30
         && Hits <= 0
         && settings.CurrentDifficulty != GameSettings.Difficulty.Easy;
    }
}


