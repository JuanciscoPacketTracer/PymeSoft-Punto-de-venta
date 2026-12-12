using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using PymeSoftJuan.UI.Controls;

namespace PymeSoftJuan.UI
{
    /// <summary>
    /// Utilidades de composición visual. No guarda estado de la aplicación:
    /// solo construye controles y aplica los tokens de <see cref="Theme"/>.
    /// </summary>
    public static class Ui
    {
        private static Image _logo;

        public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            int diameter = radius * 2;
            if (diameter > bounds.Width) diameter = bounds.Width;
            if (diameter > bounds.Height) diameter = bounds.Height;

            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void DoubleBuffer(Control control)
        {
            PropertyInfo property = typeof(Control).GetProperty(
                "DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            if (property != null)
                property.SetValue(control, true, null);
        }

        public static Label Texto(string text, Font font, Color color)
        {
            Label label = new Label();
            label.AutoSize = true;
            label.Text = text;
            label.Font = font;
            label.ForeColor = color;
            label.BackColor = Color.Transparent;
            label.Margin = new Padding(0);
            return label;
        }

        public static Label Titulo(string text)
        {
            return Texto(text, Theme.Titulo, Theme.Texto);
        }

        public static Label Subtitulo(string text)
        {
            return Texto(text, Theme.Cuerpo, Theme.TextoSecundario);
        }

        public static Label Etiqueta(string text)
        {
            return Texto(text, Theme.Etiqueta, Theme.TextoSecundario);
        }

        public static Label Seccion(string text)
        {
            return Texto(text, Theme.Seccion, Theme.Texto);
        }

        public static UiButton Boton(string text, UiButtonKind kind, string icon)
        {
            UiButton button = new UiButton();
            button.Text = text;
            button.Kind = kind;
            button.IconGlyph = icon;
            return button;
        }

        public static UiCard Tarjeta()
        {
            return new UiCard();
        }

        public static void EstilizarGrid(DataGridView grid)
        {
            DoubleBuffer(grid);
            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = Theme.Superficie;
            grid.GridColor = Theme.Borde;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 42;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.SuperficieAzul;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextoSecundario;
            grid.ColumnHeadersDefaultCellStyle.Font = Theme.Etiqueta;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.SuperficieAzul;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.TextoSecundario;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            grid.DefaultCellStyle.BackColor = Theme.Superficie;
            grid.DefaultCellStyle.ForeColor = Theme.Texto;
            grid.DefaultCellStyle.Font = Theme.Cuerpo;
            grid.DefaultCellStyle.SelectionBackColor = Theme.SuperficieAzul;
            grid.DefaultCellStyle.SelectionForeColor = Theme.Texto;
            grid.DefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Theme.Fondo;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = Theme.Texto;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Theme.SuperficieAzul;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Theme.Texto;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 38;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.TabStop = true;
            grid.GridColor = Theme.Borde;
        }

        public static string Moneda(decimal valor)
        {
            return valor.ToString("$#,##0.00", CultureInfo.InvariantCulture);
        }

        public static string Moneda(double valor)
        {
            return Moneda((decimal)valor);
        }

        public static Image Logo()
        {
            if (_logo == null)
            {
                try
                {
                    string path = Path.Combine(Application.StartupPath, "PyMeSoftJuan_Punto_de_Venta.png");
                    using (FileStream stream = File.OpenRead(path))
                    using (Image image = Image.FromStream(stream))
                        _logo = new Bitmap(image);
                }
                catch
                {
                    _logo = null;
                }
            }
            return _logo;
        }

        public static void FiltrarGrid(DataGridView grid, string texto)
        {
            DataTableLike.Filtrar(grid, texto);
        }

        /// <summary>
        /// Filtra las filas visibles de un DataGridView enlazado a un DataTable.
        /// </summary>
        private static class DataTableLike
        {
            public static void Filtrar(DataGridView grid, string texto)
            {
                System.Data.DataTable table = grid.DataSource as System.Data.DataTable;
                if (table == null) return;

                string limpio = (texto ?? string.Empty).Trim().Replace("'", "''");
                if (limpio.Length == 0)
                {
                    table.DefaultView.RowFilter = string.Empty;
                    return;
                }

                List<string> partes = new List<string>();
                foreach (System.Data.DataColumn column in table.Columns)
                {
                    partes.Add("Convert([" + column.ColumnName + "], 'System.String') LIKE '%" + limpio + "%'");
                }
                table.DefaultView.RowFilter = string.Join(" OR ", partes.ToArray());
            }
        }

        public static void MostrarError(IWin32Window owner, string titulo, string mensaje)
        {
            MessageBox.Show(owner, mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
