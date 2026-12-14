using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using PymeSoft.UI;

namespace PymeSoft
{
    public partial class frmRGA : UiPage
    {
        public string ingreso;
        /// <summary>Solo para pruebas automatizadas de reposición.</summary>
        public static bool ModoPrueba = false;

        private bool _cargando;
        private DataTable _tabla;
        private DataTable _reposicionTabla;
        private int _repoPresentacionId;
        private decimal _repoStock;
        private string _repoCodigo;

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
            CargarReposicion();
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

        private void btnPdf_Click(object sender, EventArgs e)
        {
            if (_tabla == null || _tabla.DefaultView.Count == 0)
            {
                MessageBox.Show(this, "No hay datos para exportar.", "Reporte de artículos",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialogo = new SaveFileDialog())
            {
                dialogo.Filter = "Archivo PDF (*.pdf)|*.pdf";
                dialogo.FileName = "reporte_articulos_" + DateTime.Now.ToString("yyyyMMdd") + ".pdf";
                if (dialogo.ShowDialog(this) != DialogResult.OK)
                    return;

                Cursor anterior = Cursor;
                Cursor = Cursors.WaitCursor;
                try
                {
                    DataTable filtrada = _tabla.DefaultView.ToTable();
                    string[] columnas = new string[] { "Código", "Descripción", "Compra", "Venta", "Existencia", "Unidad", "Proveedor" };
                    float[] pesos = new float[] { 10F, 30F, 10F, 10F, 10F, 8F, 16F };
                    string[] formatos = new string[] { null, null, "C", "C", "N", null, null };
                    ReportePdf.Generar(dialogo.FileName, "Reporte de artículos",
                        "Catálogo de productos y existencias", filtrada, columnas, pesos, formatos,
                        filtrada.Rows.Count + " artículos");
                    Navegador.AbrirPdf(dialogo.FileName);
                    MessageBox.Show(this, "Reporte PDF generado correctamente.", "Reporte de artículos",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "No se pudo generar el PDF.\n" + ex.Message,
                        "Reporte de artículos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    Cursor = anterior;
                }
            }
        }

        private void CargarReposicion()
        {
            _reposicionTabla = new miclase().Desplegar(
                "SELECT presentacion_id, sku AS Código, CONCAT(producto, ' · ', presentacion) AS Descripción, " +
                "stock AS Existencia, stock_min AS Mínimo, stock_max AS Máximo, unidad AS Unidad, " +
                "proveedor AS Proveedor, " +
                "CASE WHEN stock_min > 0 AND stock <= stock_min THEN 1 ELSE 0 END AS Bajo " +
                "FROM v_inventario WHERE activo=1 ORDER BY Bajo DESC, producto, presentacion");

            _repoPresentacionId = 0;
            _repoStock = 0m;
            _repoCodigo = string.Empty;
            dgReposicion.DataSource = _reposicionTabla;
            Ui.EstilizarGrid(dgReposicion);

            if (dgReposicion.Columns.Contains("presentacion_id"))
                dgReposicion.Columns["presentacion_id"].Visible = false;
            if (dgReposicion.Columns.Contains("Bajo"))
                dgReposicion.Columns["Bajo"].Visible = false;
            if (dgReposicion.Columns.Contains("Código"))
                dgReposicion.Columns["Código"].FillWeight = 55;
            if (dgReposicion.Columns.Contains("Descripción"))
                dgReposicion.Columns["Descripción"].FillWeight = 170;
            if (dgReposicion.Columns.Contains("Existencia"))
            {
                dgReposicion.Columns["Existencia"].FillWeight = 60;
                dgReposicion.Columns["Existencia"].DefaultCellStyle.Format = "N3";
            }
            if (dgReposicion.Columns.Contains("Mínimo"))
            {
                dgReposicion.Columns["Mínimo"].FillWeight = 55;
                dgReposicion.Columns["Mínimo"].DefaultCellStyle.Format = "N3";
            }
            if (dgReposicion.Columns.Contains("Máximo"))
            {
                dgReposicion.Columns["Máximo"].FillWeight = 55;
                dgReposicion.Columns["Máximo"].DefaultCellStyle.Format = "N3";
            }
            if (dgReposicion.Columns.Contains("Unidad"))
                dgReposicion.Columns["Unidad"].FillWeight = 50;
            if (dgReposicion.Columns.Contains("Proveedor"))
                dgReposicion.Columns["Proveedor"].FillWeight = 100;

            dgReposicion.ClearSelection();
            lblRepoSeleccion.Text = "Selecciona un producto de la lista.";
            btnReponer.Enabled = false;
            AplicarFiltroReposicion();
        }

        private void AplicarFiltroReposicion()
        {
            if (_reposicionTabla == null) return;
            _reposicionTabla.DefaultView.RowFilter = chkSoloBajo.Checked ? "Bajo = 1" : string.Empty;
            int total = _reposicionTabla.DefaultView.Count;
            string etiqueta = total == 1 ? "1 producto" : total + " productos";
            lblRepoInfo.Text = chkSoloBajo.Checked
                ? (total == 0 ? "No hay productos bajo mínimo. Desmarca la casilla para ver todo el catálogo."
                    : etiqueta + " bajo mínimo. Selecciona uno para reponer.")
                : etiqueta + " activos. Selecciona uno para reponer.";
            dgReposicion.ClearSelection();
            _repoPresentacionId = 0;
            _repoStock = 0m;
            lblRepoSeleccion.Text = "Selecciona un producto de la lista.";
            btnReponer.Enabled = false;
        }

        private void chkSoloBajo_CheckedChanged(object sender, EventArgs e)
        {
            AplicarFiltroReposicion();
        }

        private void dgReposicion_SelectionChanged(object sender, EventArgs e)
        {
            if (dgReposicion.CurrentRow == null)
            {
                _repoPresentacionId = 0;
                btnReponer.Enabled = false;
                return;
            }

            DataGridViewRow fila = dgReposicion.CurrentRow;
            object id = fila.Cells["presentacion_id"].Value;
            if (id == null || id == DBNull.Value)
                return;

            _repoPresentacionId = Convert.ToInt32(id);
            _repoStock = Convert.ToDecimal(fila.Cells["Existencia"].Value);
            _repoCodigo = Convert.ToString(fila.Cells["Código"].Value);
            lblRepoSeleccion.Text = Convert.ToString(fila.Cells["Descripción"].Value) +
                " · existencia actual: " + _repoStock.ToString("0.###");
            btnReponer.Enabled = true;
        }

        private void btnRecargarRepo_Click(object sender, EventArgs e)
        {
            CargarReposicion();
        }

        private void txtRepoCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            miclase.SoloNumerosPD(e);
            if (e.KeyChar == 13 && btnReponer.Enabled)
            {
                btnReponer.PerformClick();
                e.Handled = true;
            }
        }

        private void btnReponer_Click(object sender, EventArgs e)
        {
            if (_repoPresentacionId == 0)
            {
                MessageBox.Show(this, "Selecciona un producto de la lista.", "Reposición",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            decimal cantidad;
            if (!decimal.TryParse(txtRepoCantidad.Text, out cantidad) || cantidad <= 0)
            {
                MessageBox.Show(this, "Escribe una cantidad mayor a cero.", "Reposición",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRepoCantidad.Focus();
                return;
            }

            try
            {
                using (MySqlConnection conexion = new MySqlConnection(miclase.conexion))
                {
                    conexion.Open();
                    using (MySqlTransaction transaccion = conexion.BeginTransaction())
                    {
                        decimal anterior;
                        using (MySqlCommand comando = new MySqlCommand(
                            "SELECT stock FROM presentaciones WHERE id=@id FOR UPDATE", conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue("@id", _repoPresentacionId);
                            anterior = Convert.ToDecimal(comando.ExecuteScalar());
                        }

                        decimal nuevo = anterior + cantidad;
                        using (MySqlCommand comando = new MySqlCommand(
                            "UPDATE presentaciones SET stock=@stock WHERE id=@id", conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue("@stock", nuevo);
                            comando.Parameters.AddWithValue("@id", _repoPresentacionId);
                            comando.ExecuteNonQuery();
                        }

                        using (MySqlCommand comando = new MySqlCommand(
                            "INSERT INTO movimientos_inventario (presentacion_id, tipo_id, cantidad, stock_anterior, " +
                            "stock_nuevo, motivo, referencia, usuario_id) " +
                            "VALUES(@presentacion, 1, @cantidad, @anterior, @nuevo, 'Reposición desde reporte', @ref, @usuario)",
                            conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue("@presentacion", _repoPresentacionId);
                            comando.Parameters.AddWithValue("@cantidad", cantidad);
                            comando.Parameters.AddWithValue("@anterior", anterior);
                            comando.Parameters.AddWithValue("@nuevo", nuevo);
                            comando.Parameters.AddWithValue("@ref", _repoCodigo);
                            comando.Parameters.AddWithValue("@usuario", Convert.ToInt32(ingreso));
                            comando.ExecuteNonQuery();
                        }

                        transaccion.Commit();
                    }
                }

                txtRepoCantidad.Clear();
                CargarReposicion();
                CargarDatos();
                if (!ModoPrueba)
                {
                    MessageBox.Show(this, "Existencias agregadas correctamente.", "Reposición",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                if (!ModoPrueba)
                {
                    MessageBox.Show(this, "No se pudieron agregar las existencias.\n" + ex.Message,
                        "Reposición", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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
