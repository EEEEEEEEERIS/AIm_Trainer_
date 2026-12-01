using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Aim_Trainer
{
    public partial class Bottel : UserControl
    {
        public Bottel()
        {
            InitializeComponent();
            bottel_Timer.Tick += BottelTimer_Tick;
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            DoubleBuffered = true;
        }

        private readonly Image _bottelImage = Properties.Resources.bootel;
        private readonly Random _random = new();
        private int _xLocation = 0;
        private int _yLocation = 0;
        private int BottelHeight = 80;
        private int BottelWidth => BottelHeight * _bottelImage.Width / _bottelImage.Height;
        public event EventHandler? BottelHit;

        private Rectangle BottelArea => new(_xLocation, _yLocation, BottelWidth, BottelHeight);

        private System.Windows.Forms.Timer bottel_Timer = new() { Interval = 1000 };
        private int timerCounter = 0;
        public event EventHandler<MouseEventArgs>? MissedClick;

        public void BottelAppearance()
        {
            if (bottel_Timer.Enabled) return;
            BottelHeight = _random.Next(10, 100);

            _xLocation = _random.Next(0, ClientSize.Width - BottelWidth);
            _yLocation = _random.Next(0, ClientSize.Height - BottelHeight);
            Show();
            BringToFront();
            bottel_Timer.Start();
        }

        public void BottelTimer_Tick(object? sender, EventArgs e)
        {
            timerCounter++;
            if (timerCounter >= _random.Next(0, 5))
            {
                bottel_Timer.Stop();
                timerCounter = 0;
                Invalidate();
                Hide();
            }
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.DrawImage(_bottelImage, _xLocation, _yLocation, BottelHeight, BottelHeight);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (!BottelArea.Contains(e.Location))
            {
                MissedClick?.Invoke(this, e);
                return;
            }

            bottel_Timer.Stop();
            Hide();
            BottelHit?.Invoke(this, EventArgs.Empty);
        }

    }
}
