using System;
using System.Collections.Generic;
using System.Text;

namespace Aim_Trainer.View
{
    public class Countdown
    {
        private readonly PlayingField _playingField;
        private string _countdownText = "";

        public Countdown(PlayingField playingField)
        {
            _playingField = playingField;
        }
        public async Task ShowCountdown()
        {
            _playingField.backToStartButton.Enabled = false;
            for (int i = 3; i > 0; i--)
            {
                _countdownText = i.ToString();
                _playingField.backgroundImagePlayingField.Invalidate();
                await Task.Delay(700);
            }
            _countdownText = "LOS!";
            _playingField.backgroundImagePlayingField.Invalidate();
            await Task.Delay(300);

            _countdownText = "";
            _playingField.backgroundImagePlayingField.Invalidate();

            _playingField.backToStartButton.Enabled = true;
        }

        private readonly Font _countdownFont = new("Segoe UI", 72, FontStyle.Bold);
        public void DrawCountdown(Graphics g)
        {
            if (_countdownText == "") return;

            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            SizeF size = g.MeasureString(_countdownText, _countdownFont);

            float x = (_playingField.backgroundImagePlayingField.ClientSize.Width - size.Width) / 2;
            float y = (_playingField.backgroundImagePlayingField.ClientSize.Height - size.Height) / 2;

            using var backgroundShade = new SolidBrush(Color.FromArgb(160, Color.Black));
            g.DrawString(_countdownText, _countdownFont, backgroundShade, x + 4, y + 4);

            g.DrawString(_countdownText, _countdownFont, Brushes.White, x, y);
        }
    }
}
