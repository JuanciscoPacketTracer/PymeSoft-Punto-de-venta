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
    public partial class frmRGP : UiPage
    {
        public string ingreso;

        private DataTable _tabla;

        public frmRGP(string login)
        {
            InitializeComponent();
            ingreso = login;
            SetHeader("Reporte de proveedores", "Consulta el catálogo de proveedores y expórtalo para dar seguimiento.");
        }

        private void frmRGP_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            _tabla = new miclase().Desplegar(
                "SELECT id AS ID, rfc AS RFC, nombre AS Nombre, contacto AS Contacto, " +
                "telefono AS Teléfono, email AS Email FROM proveedores WHERE activo=1 ORDER BY nombre");
            dgReporte.DataSource = _tabla;
            Ui.EstilizarGrid(dgReporte);

            if (dgReporte.Columns.Contains("ID"))
                dgReporte.Columns["ID"].FillWeight = 35;
            if (dgReporte.Columns.Contains("RFC"))
                dgReporte.Columns["RFC"].FillWeight = 80;
            if (dgReporte.Columns.Contains("Nombre"))
                dgReporte.Columns["Nombre"].FillWeight = 140;
            if (dgReporte.Columns.Contains("Contacto"))
                dgReporte.Columns["Contacto"].FillWeight = 130;
            if (dgReporte.Columns.Contains("Teléfono"))
                dgReporte.Columns["Teléfono"].FillWeight = 80;
            if (dgReporte.Columns.Contains("Email"))
                dgReporte.Columns["Email"].FillWeight = 140;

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
                    "Convert([RFC], 'System.String') LIKE '%" + texto + "%' OR " +
                    "Convert([Nombre], 'System.String') LIKE '%" + texto + "%' OR " +
                    "Convert([Contacto], 'System.String') LIKE '%" + texto + "%' OR " +
                    "Convert([Email], 'System.String') LIKE '%" + texto + "%'";
            }

            lblResumen.Text = _tabla.DefaultView.Count + " proveedores";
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
                dialogo.FileName = "reporte_proveedores_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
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
                    MessageBox.Show(this, "Reporte exportado correctamente.", "Reporte de proveedores",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "No se pudo exportar el reporte.\n" + ex.Message,
                        "Reporte de proveedores", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show(this, "No hay datos para exportar.", "Reporte de proveedores",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialogo = new SaveFileDialog())
            {
                dialogo.Filter = "Archivo PDF (*.pdf)|*.pdf";
                dialogo.FileName = "reporte_proveedores_" + DateTime.Now.ToString("yyyyMMdd") + ".pdf";
                if (dialogo.ShowDialog(this) != DialogResult.OK)
                    return;

                Cursor anterior = Cursor;
                Cursor = Cursors.WaitCursor;
                try
                {
                    DataTable filtrada = _tabla.DefaultView.ToTable();
                    string[] columnas = new string[] { "RFC", "Nombre", "Contacto", "Teléfono", "Email" };
                    float[] pesos = new float[] { 16F, 28F, 24F, 14F, 18F };
                    string[] formatos = new string[] { null, null, null, null, null };
                    ReportePdf.Generar(dialogo.FileName, "Reporte de proveedores",
                        "Proveedores activos", filtrada, columnas, pesos, formatos,
                        filtrada.Rows.Count + " proveedores");
                    Navegador.AbrirPdf(dialogo.FileName);
                    MessageBox.Show(this, "Reporte PDF generado correctamente.", "Reporte de proveedores",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "No se pudo generar el PDF.\n" + ex.Message,
                        "Reporte de proveedores", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    Cursor = anterior;
                }
            }
        }

        private void frmRGP_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.ApplicationExitCall)
                return;

            frmMenu menu = new frmMenu(ingreso);
            menu.Show();
        }
    }
}
