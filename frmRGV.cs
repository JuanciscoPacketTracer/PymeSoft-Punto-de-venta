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
    public partial class frmRGV : UiPage
    {
        public string ingreso;

        private DataTable _tabla;

        public frmRGV(string login)
        {
            InitializeComponent();
            ingreso = login;
            SetHeader("Reporte de ventas", "Consulta las ventas registradas y expórtalas para analizarlas.");
        }

        private void frmRGV_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            _tabla = new miclase().Desplegar(
                "SELECT v.folio AS Folio, DATE_FORMAT(v.fecha_hora, '%d/%m/%Y %H:%i') AS Fecha, " +
                "c.nombre AS Cliente, u.nombre_completo AS Usuario, v.total AS Total, e.nombre AS Estado " +
                "FROM ventas v JOIN clientes c ON c.id=v.cliente_id " +
                "JOIN usuarios u ON u.id=v.usuario_id JOIN estados_venta e ON e.id=v.estado_id " +
                "ORDER BY v.fecha_hora DESC");
            dgReporte.DataSource = _tabla;
            Ui.EstilizarGrid(dgReporte);

            if (dgReporte.Columns.Contains("Folio"))
                dgReporte.Columns["Folio"].FillWeight = 70;
            if (dgReporte.Columns.Contains("Fecha"))
                dgReporte.Columns["Fecha"].FillWeight = 100;
            if (dgReporte.Columns.Contains("Cliente"))
                dgReporte.Columns["Cliente"].FillWeight = 150;
            if (dgReporte.Columns.Contains("Usuario"))
                dgReporte.Columns["Usuario"].FillWeight = 110;
            if (dgReporte.Columns.Contains("Total"))
            {
                dgReporte.Columns["Total"].FillWeight = 75;
                dgReporte.Columns["Total"].DefaultCellStyle.Format = "C2";
            }
            if (dgReporte.Columns.Contains("Estado"))
                dgReporte.Columns["Estado"].FillWeight = 80;

            dgReporte.ClearSelection();
            AplicarFiltro();
        }

        private void AplicarFiltro()
        {
            if (_tabla == null) return;

            string texto = (txtBuscar.Text ?? string.Empty).Trim().Replace("'", "''");
            if (texto.Length == 0)
            {
                _tabla.DefaultView.RowFilter = string.Empty;
            }
            else
            {
                _tabla.DefaultView.RowFilter =
                    "Convert([Folio], 'System.String') LIKE '%" + texto + "%' OR " +
                    "Convert([Cliente], 'System.String') LIKE '%" + texto + "%' OR " +
                    "Convert([Usuario], 'System.String') LIKE '%" + texto + "%' OR " +
                    "Convert([Estado], 'System.String') LIKE '%" + texto + "%'";
            }

            lblResumen.Text = _tabla.DefaultView.Count + " ventas";
            btnExportar.Enabled = _tabla.DefaultView.Count > 0;
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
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
                dialogo.FileName = "reporte_ventas_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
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
                                escritor.Write(EscaparCsv(Convert.ToString(fila[i])));
                            }
                            escritor.WriteLine();
                        }
                    }
                    MessageBox.Show(this, "Reporte exportado correctamente.", "Reporte de ventas",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "No se pudo exportar el reporte.\n" + ex.Message,
                        "Reporte de ventas", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show(this, "No hay datos para exportar.", "Reporte de ventas",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialogo = new SaveFileDialog())
            {
                dialogo.Filter = "Archivo PDF (*.pdf)|*.pdf";
                dialogo.FileName = "reporte_ventas_" + DateTime.Now.ToString("yyyyMMdd") + ".pdf";
                if (dialogo.ShowDialog(this) != DialogResult.OK)
                    return;

                Cursor anterior = Cursor;
                Cursor = Cursors.WaitCursor;
                try
                {
                    DataTable filtrada = _tabla.DefaultView.ToTable();
                    string[] columnas = new string[] { "Folio", "Fecha", "Cliente", "Usuario", "Total", "Estado" };
                    float[] pesos = new float[] { 12F, 16F, 29F, 20F, 11F, 12F };
                    string[] formatos = new string[] { null, null, null, null, "C", null };
                    ReportePdf.Generar(dialogo.FileName, "Reporte de ventas",
                        "Ventas registradas", filtrada, columnas, pesos, formatos,
                        filtrada.Rows.Count + " ventas");
                    Navegador.AbrirPdf(dialogo.FileName);
                    MessageBox.Show(this, "Reporte PDF generado correctamente.", "Reporte de ventas",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "No se pudo generar el PDF.\n" + ex.Message,
                        "Reporte de ventas", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    Cursor = anterior;
                }
            }
        }

        private void frmRGV_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.ApplicationExitCall)
                return;

            frmMenu menu = new frmMenu(ingreso);
            menu.Show();
        }
    }
}
