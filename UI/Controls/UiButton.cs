using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PymeSoftJuan.UI.Controls
{
    public enum UiButtonKind
    {
        Primary,
        Accent,
        Outline,
        Ghost,
        Danger,
        Nav,
        Icon
    }

    /// <summary>
    /// Botón dibujado por la app: esquinas redondeadas, icono MDL2 y estados
    /// normal / hover / presionado / deshabilitado.
    /// </summary>
    public class UiButton : Button
    {
        private bool _hover;
        private bool _pressed;
        private int _radius = Theme.RadioBoton;
        private UiButtonKind _kind = UiButtonKind.Primary;
        private string _iconGlyph = string.Empty;
        private bool _active;
        private bool _alinearIzquierda;
        private bool _iconoGrande;

        public UiButton()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            BackColor = Color.Transparent;
            ForeColor = Theme.Texto;
            Font = Theme.CuerpoBold;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            UseMnemonic = false;
            Cursor = Cursors.Hand;
            Height = 40;
            TabStop = true;
        }

        public UiButtonKind Kind
        {
            get { return _kind; }
            set { _kind = value; Invalidate(); }
        }

        public string IconGlyph
        {
            get { return _iconGlyph; }
            set { _iconGlyph = value ?? string.Empty; Invalidate(); }
        }

        public bool Active
        {
            get { return _active; }
            set { _active = value; Invalidate(); }
        }

        public bool AlinearIzquierda
        {
            get { return _alinearIzquierda; }
            set { _alinearIzquierda = value; Invalidate(); }
        }

        public bool IconoGrande
        {
            get { return _iconoGrande; }
            set { _iconoGrande = value; Invalidate(); }
        }

        public int CornerRadius
        {
            get { return _radius; }
            set { _radius = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaintBackground(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            Color relleno;
            Color texto;
            Color borde;
            ResolverColores(out relleno, out texto, out borde);

            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Ui.RoundedRect(bounds, _radius))
            {
                using (SolidBrush brush = new SolidBrush(relleno))
                    e.Graphics.FillPath(brush, path);

                if (borde != Color.Transparent)
                {
                    using (Pen pen = new Pen(borde, 1f))
                        e.Graphics.DrawPath(pen, path);
                }

                if (Kind == UiButtonKind.Nav && Active)
                {
                    Rectangle barra = new Rectangle(0, 10, 4, Height - 21);
                    using (GraphicsPath barraPath = Ui.RoundedRect(barra, 2))
                    using (SolidBrush brush = new SolidBrush(Theme.Azul))
                        e.Graphics.FillPath(brush, barraPath);
                }
            }

            Font iconFont = _iconoGrande ? Theme.IconoGrande : Theme.Icono;
            bool tieneIcono = !string.IsNullOrEmpty(_iconGlyph);
            bool tieneTexto = !string.IsNullOrEmpty(Text);
            int gap = tieneIcono && tieneTexto ? 9 : 0;
            Size iconSize = tieneIcono
                ? TextRenderer.MeasureText(_iconGlyph, iconFont, new Size(int.MaxValue, int.MaxValue),
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine)
                : Size.Empty;
            Size textSize = tieneTexto
                ? TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, int.MaxValue),
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine)
                : Size.Empty;

            int anchoContenido = iconSize.Width + gap + textSize.Width;
            int x = AlinearIzquierda ? Padding.Left : (Width - anchoContenido) / 2;

            if (tieneIcono)
            {
                int iconY = (Height - iconSize.Height) / 2;
                TextRenderer.DrawText(e.Graphics, _iconGlyph, iconFont,
                    new Point(x, iconY), texto,
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
                x += iconSize.Width + gap;
            }

            if (tieneTexto)
            {
                int textY = (Height - textSize.Height) / 2;
                TextRenderer.DrawText(e.Graphics, Text, Font,
                    new Point(x, textY), texto,
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            }

            if (Focused && ShowFocusCues)
            {
                Rectangle foco = new Rectangle(4, 4, Width - 9, Height - 9);
                using (GraphicsPath path = Ui.RoundedRect(foco, Math.Max(4, _radius - 4)))
                using (Pen pen = new Pen(Color.FromArgb(150, Theme.AzulProfundo), 1f))
                {
                    pen.DashStyle = DashStyle.Dot;
                    e.Graphics.DrawPath(pen, path);
                }
            }
        }

        private void ResolverColores(out Color relleno, out Color texto, out Color borde)
        {
            borde = Color.Transparent;

            switch (_kind)
            {
                case UiButtonKind.Accent:
                    relleno = _pressed ? Theme.AmarilloPresionado : (_hover ? Theme.AmarilloHover : Theme.AmarilloPastel);
                    texto = Theme.AmarilloTexto;
                    break;
                case UiButtonKind.Outline:
                    relleno = _pressed ? Theme.SuperficieAzul : (_hover ? Theme.SuperficieAzul : Theme.Superficie);
                    texto = Theme.AzulTexto;
                    borde = _hover ? Theme.Azul : Theme.AzulBorde;
                    break;
                case UiButtonKind.Ghost:
                    relleno = _hover ? Theme.SuperficieAzul : Color.Transparent;
                    texto = _hover ? Theme.AzulTexto : Theme.TextoSecundario;
                    break;
                case UiButtonKind.Danger:
                    relleno = _pressed ? Theme.PeligroHover : (_hover ? Theme.PeligroHover : Theme.Peligro);
                    texto = Theme.PeligroTexto;
                    break;
                case UiButtonKind.Nav:
                    relleno = _active ? Theme.SuperficieAzul : (_hover ? Theme.SuperficieAzul : Color.Transparent);
                    texto = _active ? Theme.AzulProfundo : Theme.TextoSecundario;
                    break;
                case UiButtonKind.Icon:
                    relleno = _hover ? Theme.SuperficieAzul : Color.Transparent;
                    texto = _hover ? Theme.AzulTexto : Theme.TextoSecundario;
                    break;
                default:
                    relleno = _pressed ? Theme.AzulPresionado : (_hover ? Theme.AzulHover : Theme.AzulPastel);
                    texto = Theme.AzulProfundo;
                    break;
            }

            if (!Enabled)
            {
                relleno = _kind == UiButtonKind.Ghost || _kind == UiButtonKind.Nav || _kind == UiButtonKind.Icon
                    ? Color.Transparent
                    : Theme.FondoAlterno;
                texto = Theme.TextoTenue;
                borde = _kind == UiButtonKind.Outline ? Theme.Borde : Color.Transparent;
            }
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
            _pressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            _pressed = true;
            Invalidate();
            base.OnMouseDown(mevent);
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            _pressed = false;
            Invalidate();
            base.OnMouseUp(mevent);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            Invalidate();
            base.OnGotFocus(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            Invalidate();
            base.OnLostFocus(e);
        }
    }
}
