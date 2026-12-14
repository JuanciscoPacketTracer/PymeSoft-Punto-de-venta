using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PymeSoft.UI.Controls
{
    /// <summary>
    /// Combo dibujado por la app. Usa un ComboBox interno (oculto) como almacén
    /// de Items/DataSource y muestra una lista desplegable propia con el tema.
    /// </summary>
    public class UiComboBox : Control
    {
        private readonly ComboBox _inner;
        private readonly ToolStripDropDown _dropDown;
        private readonly ListBox _lista;
        private bool _focused;
        private bool _hover;
        private bool _abierto;
        private string _placeholder = string.Empty;
        private string _prefijo = string.Empty;
        private DateTime _ultimaTecla = DateTime.MinValue;

        public UiComboBox()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.Selectable, true);

            BackColor = Color.Transparent;
            Height = 42;
            TabStop = true;

            _inner = new ComboBox();
            _inner.FlatStyle = FlatStyle.Flat;
            _inner.DropDownStyle = ComboBoxStyle.DropDownList;
            _inner.Visible = false;
            _inner.TabStop = false;
            _inner.SelectedIndexChanged += delegate
            {
                OnSelectedIndexChanged(EventArgs.Empty);
                Invalidate();
            };
            _inner.TextChanged += delegate
            {
                OnTextChanged(EventArgs.Empty);
                Invalidate();
            };
            Controls.Add(_inner);

            _lista = new ListBox();
            _lista.BorderStyle = BorderStyle.None;
            _lista.DrawMode = DrawMode.OwnerDrawFixed;
            _lista.ItemHeight = 28;
            _lista.IntegralHeight = false;
            _lista.BackColor = Theme.Superficie;
            _lista.ForeColor = Theme.Texto;
            _lista.Font = Theme.Cuerpo;
            _lista.DrawItem += ListaDrawItem;
            _lista.MouseClick += ListaMouseClick;
            _lista.KeyDown += ListaKeyDown;

            ToolStripControlHost host = new ToolStripControlHost(_lista);
            host.AutoSize = false;
            host.Margin = Padding.Empty;
            host.Padding = Padding.Empty;

            _dropDown = new ToolStripDropDown();
            _dropDown.AutoSize = false;
            _dropDown.Padding = Padding.Empty;
            _dropDown.Margin = Padding.Empty;
            _dropDown.BackColor = Theme.Superficie;
            _dropDown.DropShadowEnabled = true;
            _dropDown.Items.Add(host);
            _dropDown.Closed += delegate
            {
                _abierto = false;
                Invalidate();
            };
        }

        public ComboBox Inner
        {
            get { return _inner; }
        }

        public ComboBox.ObjectCollection Items
        {
            get { return _inner.Items; }
        }

        public object DataSource
        {
            get { return _inner.DataSource; }
            set { _inner.DataSource = value; Invalidate(); }
        }

        public string DisplayMember
        {
            get { return _inner.DisplayMember; }
            set { _inner.DisplayMember = value; Invalidate(); }
        }

        public string ValueMember
        {
            get { return _inner.ValueMember; }
            set { _inner.ValueMember = value; }
        }

        public object SelectedItem
        {
            get { return _inner.SelectedItem; }
            set { _inner.SelectedItem = value; Invalidate(); }
        }

        public object SelectedValue
        {
            get { return _inner.SelectedValue; }
            set { _inner.SelectedValue = value; Invalidate(); }
        }

        public int SelectedIndex
        {
            get { return _inner.SelectedIndex; }
            set { _inner.SelectedIndex = value; Invalidate(); }
        }

        public override string Text
        {
            get { return _inner.Text; }
            set { _inner.Text = value; Invalidate(); }
        }

        public string PlaceholderText
        {
            get { return _placeholder; }
            set { _placeholder = value ?? string.Empty; Invalidate(); }
        }

        public ComboBoxStyle DropDownStyle
        {
            get { return _inner.DropDownStyle; }
            set { _inner.DropDownStyle = value; }
        }

        public event EventHandler SelectedIndexChanged;

        protected virtual void OnSelectedIndexChanged(EventArgs e)
        {
            if (SelectedIndexChanged != null)
                SelectedIndexChanged(this, e);
        }

        public new bool Focus()
        {
            return base.Focus();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            if (!Enabled) CerrarLista();
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            _focused = true;
            Invalidate();
            base.OnGotFocus(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            _focused = false;
            Invalidate();
            base.OnLostFocus(e);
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

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (!Enabled) return;
            Focus();
            if (_abierto) CerrarLista();
            else AbrirLista();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (!Enabled) return;

            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                if (!_abierto) AbrirLista();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape && _abierto)
            {
                CerrarLista();
                e.Handled = true;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            Color fill = Enabled ? Theme.Superficie : Theme.FondoAlterno;
            Color border = _focused || _abierto ? Theme.Azul : (_hover ? Theme.AzulBorde : Theme.Borde);

            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Ui.RoundedRect(bounds, Theme.RadioCampo))
            {
                using (SolidBrush brush = new SolidBrush(fill))
                    e.Graphics.FillPath(brush, path);
                using (Pen pen = new Pen(border, _focused || _abierto ? 1.6f : 1f))
                    e.Graphics.DrawPath(pen, path);
            }

            string texto = _inner.Text;
            Color textoColor = Enabled ? Theme.Texto : Theme.TextoTenue;
            if (string.IsNullOrEmpty(texto))
            {
                texto = _placeholder;
                textoColor = Theme.TextoTenue;
            }

            TextRenderer.DrawText(e.Graphics, texto, Font,
                new Rectangle(14, 0, Width - 46, Height), textoColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            TextRenderer.DrawText(e.Graphics, Icons.Abajo, Theme.IconoPequeno,
                new Rectangle(Width - 32, 0, 20, Height),
                Enabled ? Theme.TextoSecundario : Theme.TextoTenue,
                TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
        }

        private void AbrirLista()
        {
            if (!Enabled || _inner.Items.Count == 0) return;

            _lista.BeginUpdate();
            _lista.Items.Clear();
            for (int i = 0; i < _inner.Items.Count; i++)
                _lista.Items.Add(_inner.GetItemText(_inner.Items[i]));
            _lista.EndUpdate();

            int alto = Math.Min(280, Math.Max(1, _lista.Items.Count) * 28 + 4);
            _lista.Width = Math.Max(80, Width - 2);
            _lista.Height = alto;
            _dropDown.Width = Width;
            _dropDown.Height = alto;

            _lista.SelectedIndex = _inner.SelectedIndex;
            _prefijo = string.Empty;
            _abierto = true;
            _dropDown.Show(this, new Point(0, Height + 2));
            _lista.Focus();
            Invalidate();
        }

        private void CerrarLista()
        {
            if (_dropDown.Visible)
                _dropDown.Close();
            _abierto = false;
            Invalidate();
        }

        private void ListaDrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            bool seleccionado = (e.State & DrawItemState.Selected) != 0;
            Color fondo = seleccionado ? Theme.SuperficieAzul : Theme.Superficie;
            using (SolidBrush brush = new SolidBrush(fondo))
                e.Graphics.FillRectangle(brush, e.Bounds);
            TextRenderer.DrawText(e.Graphics, Convert.ToString(_lista.Items[e.Index]), Theme.Cuerpo,
                new Rectangle(e.Bounds.X + 10, e.Bounds.Y, e.Bounds.Width - 20, e.Bounds.Height),
                Theme.Texto,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void ListaMouseClick(object sender, MouseEventArgs e)
        {
            int indice = _lista.IndexFromPoint(e.Location);
            if (indice < 0) return;
            _inner.SelectedIndex = indice;
            CerrarLista();
        }

        private void ListaKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (_lista.SelectedIndex >= 0)
                    _inner.SelectedIndex = _lista.SelectedIndex;
                CerrarLista();
                e.Handled = true;
                return;
            }
            if (e.KeyCode == Keys.Escape)
            {
                CerrarLista();
                e.Handled = true;
                return;
            }

            // Búsqueda incremental por prefijo para listas largas (artículos).
            char caracter = (char)e.KeyValue;
            if (char.IsLetterOrDigit(caracter) || caracter == ' ')
            {
                if ((DateTime.Now - _ultimaTecla).TotalMilliseconds > 600)
                    _prefijo = string.Empty;
                _prefijo += char.ToLowerInvariant(caracter);
                _ultimaTecla = DateTime.Now;

                for (int i = 0; i < _lista.Items.Count; i++)
                {
                    string texto = Convert.ToString(_lista.Items[i]);
                    if (texto != null && texto.ToLowerInvariant().IndexOf(_prefijo) >= 0)
                    {
                        _lista.SelectedIndex = i;
                        break;
                    }
                }
                e.Handled = true;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_dropDown != null) _dropDown.Dispose();
                if (_inner != null) _inner.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
