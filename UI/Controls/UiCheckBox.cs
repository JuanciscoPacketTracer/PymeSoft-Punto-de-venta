using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PymeSoftJuan.UI.Controls
{
    /// <summary>
    /// CheckBox dibujado con caja redondeada y marca MDL2.
    /// </summary>
    public class UiCheckBox : CheckBox
    {
        private bool _hover;

        public UiCheckBox()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            BackColor = Color.Transparent;
            ForeColor = Theme.Texto;
            Font = Theme.Cuerpo;
            AutoSize = false;
            Height = 26;
            Cursor = Cursors.Hand;
            TabStop = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int box = 18;
            int y = (Height - box) / 2;
            Rectangle boxRect = new Rectangle(0, y, box, box);

            Color fill = Checked ? Theme.Azul : Theme.Superficie;
            if (_hover && !Checked) fill = Theme.SuperficieAzul;
            Color border = Checked ? Theme.Azul : Theme.BordeFuerte;

            using (GraphicsPath path = Ui.RoundedRect(boxRect, 5))
            {
                using (SolidBrush brush = new SolidBrush(fill))
                    e.Graphics.FillPath(brush, path);
                using (Pen pen = new Pen(border, 1.2f))
                    e.Graphics.DrawPath(pen, path);
            }

            if (Checked)
            {
                TextRenderer.DrawText(e.Graphics, Icons.Aceptar, Theme.IconoPequeno,
                    boxRect, Theme.AzulProfundo,
                    TextFormatFlags.NoPadding | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            Rectangle textRect = new Rectangle(box + 8, 0, Width - box - 8, Height);
            TextRenderer.DrawText(e.Graphics, Text, Font, textRect,
                Enabled ? ForeColor : Theme.TextoTenue,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        protected override void OnCheckedChanged(EventArgs e)
        {
            Invalidate();
            base.OnCheckedChanged(e);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            Invalidate();
            base.OnMouseLeave(e);
        }
    }
}
