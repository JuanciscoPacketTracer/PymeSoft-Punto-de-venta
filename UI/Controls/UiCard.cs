using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PymeSoftJuan.UI.Controls
{
    /// <summary>
    /// Panel con esquinas redondeadas y borde suave. Se usa como tarjeta contenedora.
    /// </summary>
    public class UiCard : Panel
    {
        private int _radius = Theme.RadioTarjeta;
        private Color _fill = Theme.Superficie;
        private Color _borderColor = Theme.Borde;
        private bool _drawBorder = true;

        public UiCard()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            BackColor = Theme.Fondo;
            Padding = new Padding(20);
        }

        public int CornerRadius
        {
            get { return _radius; }
            set { _radius = value; Invalidate(); }
        }

        public Color FillColor
        {
            get { return _fill; }
            set { _fill = value; Invalidate(); }
        }

        public Color BorderColor
        {
            get { return _borderColor; }
            set { _borderColor = value; Invalidate(); }
        }

        public bool DrawBorder
        {
            get { return _drawBorder; }
            set { _drawBorder = value; Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(BackColor);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Ui.RoundedRect(bounds, _radius))
            {
                using (SolidBrush brush = new SolidBrush(_fill))
                    e.Graphics.FillPath(brush, path);

                if (_drawBorder)
                {
                    using (Pen pen = new Pen(_borderColor, 1f))
                        e.Graphics.DrawPath(pen, path);
                }
            }
        }
    }
}
