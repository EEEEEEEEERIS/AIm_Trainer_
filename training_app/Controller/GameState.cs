using Aim_Trainer.Model;
using Aim_Trainer.Model.GameData;
using Aim_Trainer.Model.RankingList;
using Aim_Trainer.Model.Targets;
using Aim_Trainer.Targets;
using Aim_Trainer.View;

namespace Aim_Trainer.Controller
{
    public class GameState
    {
        private readonly GameSettings _settings;
        private readonly StartScreen _startScreen;
        public readonly Countdown countdown;
        public PointsAnimation PointsAnimation { get; } = new();
        private PlayingField _playingField;
        public readonly TargetFactory targetFactory;
        private readonly RankingRepository _repository;
        public System.Windows.Forms.Timer AnimationTimer { get; private set; }
        public Round Round { get; private set; }
        public event EventHandler? RoundStarted;


        public GameState(GameSettings settings, StartScreen startScreen, PlayingField playingField, RankingRepository repository)
        {
            this._settings = settings;
            this._startScreen = startScreen;
            this._playingField = playingField;
            this._repository = repository;

            AnimationTimer = new System.Windows.Forms.Timer();
            AnimationTimer.Interval = 16;
            Round = new Round();
            targetFactory = new TargetFactory(settings);

            _repository.LoadOrCreateWholeList();

            this.countdown=new Countdown(playingField);
            
        }

        private bool _gameIsStarting;
        public async Task GameStart()
        {
            if (_gameIsStarting)
                return;
            _gameIsStarting = true;

            _playingField.playtimeTimer.Stop();
            Round.Reset(_settings.PlayTime);
            _startScreen.Hide();
            PointsAnimation.Clear();
            AnimationTimer.Stop();
            targetFactory.targets.Clear();
            RoundStarted?.Invoke(this, EventArgs.Empty);
            await countdown.ShowCountdown();

            if (_settings.CurrentModi == GameSettings.Modi.Tracking)
                AnimationTimer.Start();

            targetFactory.AddCircles();
            _playingField.playtimeTimer.Start();
            _gameIsStarting = false;
        }

        public async Task PlayTimeTimer_Event()
        {
            Round.PlaytimeCounter();

            if (Round.RemainingPlaytime <= 0)
            {
                if (Round.HasSecretEnding(_settings))
                {
                    _playingField.heartAnimation.ResetEnding();

                    _playingField.HeartEndingShow();

                    _playingField.playtimeTimer.Stop();
                    return;
                }
                await GameOver();
                return;
            }
            if (_settings.CurrentModi == GameSettings.Modi.Tracking)
            {
                return;
            }
            targetFactory.LifeTimeManager();
        }

        public void PlayingField_MouseClick_Event(MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            Round.RegisterClick();

            foreach (AimTarget target in targetFactory.targets)
            {
                int points = ScoreCalculator.CheckingForPoints(e, target);
                if (points == 0) continue;

                Round.RegisterHit(points);

                PointsAnimation.Add(points, e.X, e.Y);

                targetFactory.RenewPositionOfTargets(target);
            }
        }

        public void AnimationTimer_Event()
        {
            PointsAnimation.Renew(AnimationTimer.Interval);

            if (_playingField.playtimeTimer.Enabled)
            {
                targetFactory.TrackingAnimation(_playingField.backgroundImagePlayingField.ClientSize);
            }

        }

        public async Task GameOver()
        {
            _playingField.contextMenuSettings.Enabled = true;
            _playingField.playtimeTimer.Stop();
            AnimationTimer.Stop();
            _playingField.ShowMessage("Spiel vorbei");
            var difficultyLevel = _settings.CurrentDifficulty;

            await _playingField.NoHitEvent();
            await _playingField.CrownEvent();

            string username = AskUsername();
            _repository.RepositoryAddEntry(username, DateTime.Now, Round, _settings.CurrentDifficulty);
            var list = _repository.GetByDifficulty(difficultyLevel);
            _playingField.ShowList(list, $"Rangliste von {difficultyLevel}", medals: true);
        }

        private string AskUsername()
        {
            string username;

            do
            {
                string input = _playingField.AskForUsername(_repository.LastEnteredName);
                username = RankingRepository.CleanName(input);

                if (string.IsNullOrWhiteSpace(username))
                {
                    _playingField.ShowMessage("Bitte einen Nutzernamen eingeben.");
                }
                if (username.Length > 20)
                {
                    _playingField.ShowMessage("Maximal 20 Zeichen erlaubt.");
                }
            }
            while (string.IsNullOrWhiteSpace(username) || username.Length > 20);

            _repository.LastEnteredName = username;
            return username;
        }

        public void PrepareUserHistoryEntry()
        {
            string username = AskUsername();
            var historieFilter = _repository.HistorieFilter(username);

            if (historieFilter.Count == 0)
            {
                _playingField.ShowMessage($"Keine Einträge für {username} gefunden.");
                return;
            }
            _playingField.ShowList(historieFilter, $"Historie von {username}");
        }

        public void Return_to_Startscreen()
        {
            AnimationTimer.Stop();
            _startScreen.Show();
            _playingField.playtimeTimer.Stop();
        }
    }
}


