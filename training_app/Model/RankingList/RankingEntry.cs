using Aim_Trainer.Model.GameData;

namespace Aim_Trainer.Model.RankingList
{
    public class RankingEntry
    {
        public string Username {  get; set; } = string.Empty;
        public int Score { get; set; }
        public short HitScoreInPercent { get; set; }
        public DateTime CreationDate { get; set; }
        public string Extra { get; set; } = "";

        public GameSettings.Difficulty Difficulty { get; set; }
    }
}
