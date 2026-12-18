using Aim_Trainer.Model.GameData;

namespace Aim_Trainer.Model.RankingList
{
    public class RankingRepository
    {
        private readonly RankingDatabase database = new();
        public void Add(RankingEntry entry)
        {
            database.AddScoreToDatabase(entry);
            WholeList.Add(entry);
        }

        public List<RankingEntry> GetAll()
        {
            return database.GetAll();
        }

        public List<RankingEntry> GetByDifficulty(GameSettings.Difficulty difficulty)
        {
            return database.GetEntriesByDifficulty(difficulty);
        }

        public List<RankingEntry> WholeList { get; private set; } = [];
        private string _lastEnteredName = "";
        public string LastEnteredName
        {
            get
            {
                if (_lastEnteredName != "")
                {
                    return _lastEnteredName;
                }
                if (WholeList.Count == 0)
                {
                    return "";
                }
                return WholeList[WholeList.Count - 1].Username;
            }
            set
            {
                _lastEnteredName = value;
            }
        }
       
        public RankingRepository()
        {
            LoadOrCreateWholeList();
        }


        //liest daten wieder ein damit die Rangliste wieder angezeigt werden kann nach schließen
        public void LoadOrCreateWholeList()
        {
            WholeList = database.GetAll();
        }

        public List<RankingEntry> BestUsers() =>
             [.. WholeList.GroupBy(e => e.Username, StringComparer.OrdinalIgnoreCase)
                     .Select(gruppe => gruppe.OrderByDescending(e => e.Score).First())
                     .OrderByDescending(e => e.Score)];

        public List<RankingEntry> BestUserforDifficulties(GameSettings.Difficulty stufe) =>
            [.. WholeList.Where(e => e.Difficulty == stufe)
                     .GroupBy(e => e.Username, StringComparer.OrdinalIgnoreCase)
                     .Select(gruppe => gruppe.OrderByDescending(e => e.Score).First())
                     .OrderByDescending(e => e.Score)];


        public List<RankingEntry> HistorieFilter(string username) =>
            [.. WholeList.Where(entry => entry.Username.Equals(
                username, StringComparison.OrdinalIgnoreCase)).
                OrderByDescending(entry => entry.CreationDate)];

        public List<RankingEntry> PlayersToday() =>
        [..WholeList.Where(e => e.CreationDate >= DateTime.Today)
                           .OrderByDescending(e => e.Score)];

        public List<RankingEntry> PlayersThisWeek() =>
        [.. WholeList.Where(e => e.CreationDate >= DateTime.Today.AddDays(-7))
                            .OrderByDescending(e => e.Score)];

        public List<RankingEntry> SortedAfterHitScoreInPercentage() =>
        [.. WholeList.OrderByDescending(e => e.HitScoreInPercent)];

        public void RepositoryAddEntry(string userName, DateTime creationDate, Round Round, GameSettings.Difficulty difficulty)
        {
            Add(new RankingEntry
            {
                Username = userName,
                Score = Round.Points,
                HitScoreInPercent = (short)Round.Hitquote,
                Extra = Round.Extra,
                CreationDate = creationDate,
                Difficulty = difficulty
            });
        }

        public static string CleanName(string input)
        {
            string name = input.Trim();
            name = name.Replace("|", "ಠಿ_ಠ");
            return name;
        }
    }
}
