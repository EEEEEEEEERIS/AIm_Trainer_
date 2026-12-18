using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Aim_Trainer
{
    public partial class Moorhuhn : UserControl
    {
        public Moorhuhn()
        {
            InitializeComponent();
            _moorhunhAnimationTimer.Tick += moorhunhAnimationTimer_Tick;
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            DoubleBuffered = true;
        }

        private float GeschwindigkeitX { get; set; } = 15;
        public readonly System.Windows.Forms.Timer _moorhunhAnimationTimer = new() { Interval = 16 };

        private readonly Image _moorhunhImage = Properties.Resources.moorhunh;
        public int chickenSize = 80;
        private const int SMALLCHICKEN = 50;
        private const int BIGCHICKEN = 120;
        private int _xLocation;
        public event EventHandler? moorhunhHit;
        public event EventHandler<MouseEventArgs>? MissedClick;
        public Rectangle ChickenArea => new(_xLocation, 50, chickenSize, chickenSize );
        private readonly Random _random = new();

        public void Animatemoorhunh()
        {

            if (_moorhunhAnimationTimer.Enabled)
                return;
            _xLocation = -chickenSize;

            if (_random.Next(2) == 0)
            {
                chickenSize = SMALLCHICKEN;
            }
            else
            {
                chickenSize = BIGCHICKEN;
            }
            _moorhunhAnimationTimer.Start();
            Show();
            BringToFront();
        }

        public void moorhunhBewegen(Size feld)
        {
            int neuX = _xLocation + (int)GeschwindigkeitX;

            if (neuX > feld.Width)
            {
               _moorhunhAnimationTimer.Stop();
                Hide();
                return;
            }
            _xLocation = neuX;
        }

        private void moorhunhAnimationTimer_Tick(object? sender, EventArgs e)
        {
            moorhunhBewegen(ClientSize);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.DrawImage(_moorhunhImage, _xLocation, 50, chickenSize, chickenSize);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (!ChickenArea.Contains(e.Location))
            {
                MissedClick?.Invoke(this, e);
                return;
            }
            _moorhunhAnimationTimer.Stop();
            Hide();
            moorhunhHit?.Invoke(this, EventArgs.Empty);
        }
    }
}

