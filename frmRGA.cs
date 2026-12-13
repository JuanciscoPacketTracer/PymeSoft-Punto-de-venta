using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using PymeSoft.UI;

namespace PymeSoft
{
    public partial class frmRGA : UiPage
    {
        public string ingreso;

        private bool _cargando;
        private DataTable _tabla;

        public frmRGA(string login)
        {
            InitializeComponent();
            ingreso = login;
            SetHeader("Reporte de artículos", "Consulta el catálogo completo y expórtalo para analizarlo.");
        }

        private void frmRGA_Load(object sender, EventArgs e)
        {
            CargarProveedores();
            CargarDatos();
        }

        private void CargarProveedores()
        {
            _cargando = true;
            cbProveedor.Items.Clear();
            cbProveedor.Items.Add("Todos los proveedores");

            DataTable proveedores = new miclase().Desplegar(
                "SELECT nombre FROM proveedores WHERE activo=1 ORDER BY nombre");
            if (proveedores != null)
            {
                foreach (DataRow fila in proveedores.Rows)
                    cbProveedor.Items.Add(fila["nombre"].ToString());
            }
            cbProveedor.SelectedIndex = 0;
            _cargando = false;
        }

        private void CargarDatos()
        {
            _cargando = true;
            _tabla = new miclase().Desplegar(
                "SELECT sku AS Código, CONCAT(producto, ' · ', presentacion) AS Descripción, " +
                "precio_compra AS Compra, precio_venta AS Venta, stock AS Existencia, " +
                "stock_min AS Mínimo, stock_max AS Máximo, proveedor AS Proveedor, " +
                "categoria AS Categoría, unidad AS Unidad " +
                "FROM v_inventario WHERE activo=1 ORDER BY producto, presentacion");
            dgReporte.DataSource = _tabla;
            Ui.EstilizarGrid(dgReporte);

            if (dgReporte.Columns.Contains("Código"))
                dgReporte.Columns["Código"].FillWeight = 55;
            if (dgReporte.Columns.Contains("Descripción"))
                dgReporte.Columns["Descripción"].FillWeight = 150;
            if (dgReporte.Columns.Contains("Compra"))
            {
                dgReporte.Columns["Compra"].FillWeight = 65;
                dgReporte.Columns["Compra"].DefaultCellStyle.Format = "C2";
            }
            if (dgReporte.Columns.Contains("Venta"))
            {
                dgReporte.Columns["Venta"].FillWeight = 65;
                dgReporte.Columns["Venta"].DefaultCellStyle.Format = "C2";
            }
            if (dgReporte.Columns.Contains("Existencia"))
                dgReporte.Columns["Existencia"].FillWeight = 65;
            if (dgReporte.Columns.Contains("Mínimo"))
                dgReporte.Columns["Mínimo"].FillWeight = 55;
            if (dgReporte.Columns.Contains("Máximo"))
                dgReporte.Columns["Máximo"].FillWeight = 55;
            if (dgReporte.Columns.Contains("Proveedor"))
                dgReporte.Columns["Proveedor"].FillWeight = 105;
            if (dgReporte.Columns.Contains("Categoría"))
                dgReporte.Columns["Categoría"].FillWeight = 90;
            if (dgReporte.Columns.Contains("Unidad"))
                dgReporte.Columns["Unidad"].FillWeight = 55;

            dgReporte.ClearSelection();
            _cargando = false;
            AplicarFiltro();
        }

        private void AplicarFiltro()
        {
            if (_tabla == null) return;

            string filtro = string.Empty;
            if (cbProveedor.SelectedIndex > 0)
                filtro = "Proveedor = '" + cbProveedor.Text.Replace("'", "''") + "'";

            string texto = (txtBuscar.Text ?? string.Empty).Trim().Replace("'", "''");
            if (texto.Length > 0)
            {
                string busqueda = "(Convert([Código], 'System.String') LIKE '%" + texto + "%' OR " +
                                  "Convert([Descripción], 'System.String') LIKE '%" + texto + "%' OR " +
                                  "Convert([Proveedor], 'System.String') LIKE '%" + texto + "%' OR " +
                                  "Convert([Categoría], 'System.String') LIKE '%" + texto + "%')";
                filtro = filtro.Length > 0 ? filtro + " AND " + busqueda : busqueda;
            }

            _tabla.DefaultView.RowFilter = filtro;
            lblResumen.Text = _tabla.DefaultView.Count + " artículos";
            btnExportar.Enabled = _tabla.DefaultView.Count > 0;
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltro();
        }

        private void cbProveedor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cargando) return;
            AplicarFiltro();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (_tabla == null || _tabla.DefaultView.Count == 0) return;

            using (SaveFileDialog dialogo = new SaveFileDialog())
            {
                dialogo.Filter = "Archivo CSV (*.csv)|*.csv";
                dialogo.FileName = "reporte_articulos_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
                if (dialogo.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    using (StreamWriter escritor = new StreamWriter(dialogo.FileName, false, new UTF8Encoding(true)))
                    {
                        for (int i = 0; i < _tabla.Columns.Count; i++)
                        {
                            if (i > 0) escritor.Write(',');
                            escritor.Write(EscaparCsv(_tabla.Columns[i].ColumnName));
                        }
                        escritor.WriteLine();

                        foreach (DataRowView fila in _tabla.DefaultView)
                        {
                            for (int i = 0; i < _tabla.Columns.Count; i++)
                            {
                                if (i > 0) escritor.Write(',');
                                object valor = fila[i];
                                if (valor is decimal || valor is double || valor is float)
                                    escritor.Write(Convert.ToDecimal(valor).ToString("0.00", CultureInfo.InvariantCulture));
                                else
                                    escritor.Write(EscaparCsv(Convert.ToString(valor)));
                            }
                            escritor.WriteLine();
                        }
                    }
                    MessageBox.Show(this, "Reporte exportado correctamente.", "Reporte de artículos",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "No se pudo exportar el reporte.\n" + ex.Message,
                        "Reporte de artículos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string EscaparCsv(string valor)
        {
            string texto = valor ?? string.Empty;
            if (texto.IndexOf(',') >= 0 || texto.IndexOf('"') >= 0 || texto.IndexOf('\n') >= 0)
                return "\"" + texto.Replace("\"", "\"\"") + "\"";
            return texto;
        }

        private void frmRGA_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.ApplicationExitCall)
                return;

            frmMenu menu = new frmMenu(ingreso);
            menu.Show();
        }
    }
}
