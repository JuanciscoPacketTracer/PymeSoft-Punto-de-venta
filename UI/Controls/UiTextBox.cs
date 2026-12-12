using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PymeSoftJuan.UI.Controls
{
    /// <summary>
    /// Campo de texto con borde redondeado, icono opcional y placeholder.
    /// Mantiene la API de TextBox (Text, Clear, Focus, PasswordChar, ReadOnly, KeyPress).
    /// </summary>
    public class UiTextBox : Control
    {
        private const int EmSetCueBanner = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private readonly TextBox _inner;
        private bool _focused;
        private string _placeholder = string.Empty;
        private string _iconGlyph = string.Empty;

        public UiTextBox()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            BackColor = Color.Transparent;
            Height = 42;
            Padding = new Padding(14, 0, 14, 0);
            TabStop = false;

            _inner = new TextBox();
            _inner.BorderStyle = BorderStyle.None;
            _inner.Font = Theme.Cuerpo;
            _inner.ForeColor = Theme.Texto;
            _inner.BackColor = Theme.Superficie;
            _inner.TabStop = true;
            _inner.GotFocus += delegate
            {
                _focused = true;
                Invalidate();
            };
            _inner.LostFocus += delegate
            {
                _focused = false;
                Invalidate();
            };
            _inner.TextChanged += delegate
            {
                OnTextChanged(EventArgs.Empty);
                Invalidate();
            };
            _inner.KeyPress += delegate(object sender, KeyPressEventArgs e)
            {
                OnKeyPress(e);
            };
            _inner.KeyDown += delegate(object sender, KeyEventArgs e)
            {
                OnKeyDown(e);
            };
            _inner.KeyUp += delegate(object sender, KeyEventArgs e)
            {
                OnKeyUp(e);
            };
            _inner.HandleCreated += delegate
            {
                AplicarPlaceholder();
            };

            Controls.Add(_inner);
            LayoutInner();
        }

        public TextBox Inner
        {
            get { return _inner; }
        }

        public string PlaceholderText
        {
            get { return _placeholder; }
            set
            {
                _placeholder = value ?? string.Empty;
                AplicarPlaceholder();
            }
        }

        public string IconGlyph
        {
            get { return _iconGlyph; }
            set { _iconGlyph = value ?? string.Empty; LayoutInner(); Invalidate(); }
        }

        public override string Text
        {
            get { return _inner.Text; }
            set { _inner.Text = value; }
        }

        public char PasswordChar
        {
            get { return _inner.PasswordChar; }
            set { _inner.PasswordChar = value; }
        }

        public bool UseSystemPasswordChar
        {
            get { return _inner.UseSystemPasswordChar; }
            set { _inner.UseSystemPasswordChar = value; }
        }

        public bool ReadOnly
        {
            get { return _inner.ReadOnly; }
            set { _inner.ReadOnly = value; UpdateInnerColors(); Invalidate(); }
        }

        public int MaxLength
        {
            get { return _inner.MaxLength; }
            set { _inner.MaxLength = value; }
        }

        public void Clear()
        {
            _inner.Clear();
        }

        public void SelectAll()
        {
            _inner.SelectAll();
        }

        public new bool Focus()
        {
            return _inner.Focus();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            if (_inner != null)
            {
                _inner.Font = Font;
                LayoutInner();
            }
        }

        protected override void OnForeColorChanged(EventArgs e)
        {
            base.OnForeColorChanged(e);
            if (_inner != null)
                _inner.ForeColor = ForeColor;
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            if (_inner != null)
                _inner.Enabled = Enabled;
            UpdateInnerColors();
            Invalidate();
        }

        protected override void OnBackColorChanged(EventArgs e)
        {
            base.OnBackColorChanged(e);
            UpdateInnerColors();
        }

        private void UpdateInnerColors()
        {
            if (_inner == null) return;
            if (!Enabled || ReadOnly)
            {
                _inner.BackColor = Theme.FondoAlterno;
                _inner.ForeColor = Theme.TextoSecundario;
            }
            else
            {
                _inner.BackColor = Theme.Superficie;
                _inner.ForeColor = Theme.Texto;
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutInner();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            AplicarPlaceholder();
        }

        private void AplicarPlaceholder()
        {
            if (_inner != null && _inner.IsHandleCreated)
                SendMessage(_inner.Handle, EmSetCueBanner, new IntPtr(1), _placeholder);
        }

        private void LayoutInner()
        {
            if (_inner == null) return;
            int left = Padding.Left;
            if (!string.IsNullOrEmpty(_iconGlyph)) left += 26;
            int width = Width - left - Padding.Right;
            if (width < 10) width = 10;
            int height = _inner.PreferredHeight;
            int top = (Height - height) / 2;
            _inner.SetBounds(left, top, width, height);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaintBackground(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            Color fill = Enabled && !ReadOnly ? Theme.Superficie : Theme.FondoAlterno;
            Color border = _focused ? Theme.Azul : Theme.Borde;
            if (!Enabled) border = Theme.Borde;

            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Ui.RoundedRect(bounds, Theme.RadioCampo))
            {
                using (SolidBrush brush = new SolidBrush(fill))
                    e.Graphics.FillPath(brush, path);
                using (Pen pen = new Pen(border, _focused ? 1.6f : 1f))
                    e.Graphics.DrawPath(pen, path);
            }

            if (!string.IsNullOrEmpty(_iconGlyph))
            {
                TextRenderer.DrawText(e.Graphics, _iconGlyph, Theme.Icono,
                    new Rectangle(12, 0, 20, Height),
                    _focused ? Theme.AzulTexto : Theme.TextoTenue,
                    TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
            }

        }
    }
}
