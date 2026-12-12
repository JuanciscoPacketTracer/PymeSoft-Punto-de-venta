using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using PymeSoftJuan.UI;

namespace PymeSoftJuan
{
    public partial class frmMenu : Form
    {
        public string ingreso;
        private string _nombre = "Usuario";
        private string _rol = "OPERADOR";
        private bool _navegando;

        public frmMenu(string login)
        {
            InitializeComponent();
            ingreso = login;
            FormClosed += delegate { if (!_navegando) Application.Exit(); };
        }

        private void frmMenu_Load(object sender, EventArgs e)
        {
            CultureInfo cultura = CultureInfo.GetCultureInfo("es-MX");
            lblFecha.Text = DateTime.Now.ToString("dddd, d 'de' MMMM 'de' yyyy", cultura);
            CargarUsuario();
            AplicarPermisos();
            CargarResumen();
        }

        private void CargarUsuario()
        {
            DataTable tabla = new miclase().Desplegar(
                "SELECT NombUsua, RolUsua FROM usuarios WHERE IdUsu='" + ingreso.Replace("'", "''") + "'");

            if (tabla != null && tabla.Rows.Count > 0)
            {
                _nombre = tabla.Rows[0]["NombUsua"].ToString();
                _rol = tabla.Rows[0]["RolUsua"].ToString();
            }

            lblNombreUsuario.Text = _nombre;
            lblRolUsuario.Text = _rol;
            lblSaludo.Text = "Hola, " + PrimerNombre(_nombre);
            lblIniciales.Text = Iniciales(_nombre);
        }

        private static string PrimerNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return "bienvenido";
            string[] partes = nombre.Trim().Split(' ');
            return partes[0];
        }

        private static string Iniciales(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return "PS";
            string[] partes = nombre.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (partes.Length == 1)
                return partes[0].Substring(0, 1).ToUpperInvariant();
            return (partes[0].Substring(0, 1) + partes[partes.Length - 1].Substring(0, 1)).ToUpperInvariant();
        }

        private void AplicarPermisos()
        {
            bool administrador = string.Equals(_rol, "ADMINISTRADOR", StringComparison.OrdinalIgnoreCase);
            bool supervisor = string.Equals(_rol, "SUPERVISOR", StringComparison.OrdinalIgnoreCase);
            bool operador = string.Equals(_rol, "OPERADOR", StringComparison.OrdinalIgnoreCase);

            btnUsuarios.Visible = administrador;
            cardUsuarios.Visible = administrador;
            btnClientes.Visible = !operador;
            cardClientes.Visible = !operador;
            btnProveedores.Visible = !operador;
            btnArticulos.Visible = !operador;
            cardArticulos.Visible = !operador;
            btnConfig.Visible = administrador || supervisor;
            btnRespaldo.Visible = administrador || supervisor;
        }

        private void CargarResumen()
        {
            string hoy = DateTime.Now.ToString("dd/MM/yy");

            lblVentasHoy.Text = Ui.Moneda(ConsultarDecimal(
                "SELECT IFNULL(SUM(TotaTick),0) FROM encabezadoticket WHERE FechTick='" + hoy + "'"));
            lblTicketsHoy.Text = ConsultarEntero(
                "SELECT COUNT(*) FROM encabezadoticket WHERE FechTick='" + hoy + "'").ToString();
            lblPorCobrar.Text = Ui.Moneda(ConsultarDecimal(
                "SELECT IFNULL(SUM(CanDeu),0) FROM deudas"));
            lblStockBajo.Text = ConsultarEntero(
                "SELECT COUNT(*) FROM articulos WHERE ExisArti <= StocMinArti").ToString();
        }

        private decimal ConsultarDecimal(string sql)
        {
            DataTable tabla = new miclase().Desplegar(sql);
            if (tabla == null || tabla.Rows.Count == 0 || tabla.Rows[0][0] == DBNull.Value)
                return 0m;
            return Convert.ToDecimal(tabla.Rows[0][0], CultureInfo.InvariantCulture);
        }

        private int ConsultarEntero(string sql)
        {
            DataTable tabla = new miclase().Desplegar(sql);
            if (tabla == null || tabla.Rows.Count == 0 || tabla.Rows[0][0] == DBNull.Value)
                return 0;
            return Convert.ToInt32(tabla.Rows[0][0], CultureInfo.InvariantCulture);
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            // El menú ya es el inicio; se deja el botón activo para orientación.
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            AbrirVentas();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            AbrirClientes();
        }

        private void btnProveedores_Click(object sender, EventArgs e)
        {
            AbrirProveedores();
        }

        private void btnArticulos_Click(object sender, EventArgs e)
        {
            AbrirArticulos();
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            AbrirUsuarios();
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            AbrirReporteArticulos();
        }

        private void btnReporteClientes_Click(object sender, EventArgs e)
        {
            AbrirReporteClientes();
        }

        private void btnConfig_Click(object sender, EventArgs e)
        {
            FrmConfig configuracion = new FrmConfig(ingreso);
            AbrirModulo(configuracion);
        }

        private void btnNuevaVenta_Click(object sender, EventArgs e)
        {
            AbrirVentas();
        }

        private void btnVerReportes_Click(object sender, EventArgs e)
        {
            AbrirReporteArticulos();
        }

        private void btnCalculadora_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start("calc.exe");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "No se pudo abrir la calculadora",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRespaldo_Click(object sender, EventArgs e)
        {
            RespaldarBD();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void AbrirModulo(Form modulo)
        {
            _navegando = true;
            modulo.Show();
            Close();
        }

        private void AbrirVentas()
        {
            frmVentas ventas = new frmVentas(ingreso);
            AbrirModulo(ventas);
        }

        private void AbrirClientes()
        {
            frmClientes clientes = new frmClientes(ingreso);
            AbrirModulo(clientes);
        }

        private void AbrirProveedores()
        {
            frmProveedores proveedores = new frmProveedores(ingreso);
            AbrirModulo(proveedores);
        }

        private void AbrirArticulos()
        {
            frmArticulos articulos = new frmArticulos(ingreso);
            AbrirModulo(articulos);
        }

        private void AbrirUsuarios()
        {
            frmUsuarios usuarios = new frmUsuarios(ingreso);
            AbrirModulo(usuarios);
        }

        private void AbrirReporteArticulos()
        {
            frmRGA reporte = new frmRGA(ingreso);
            AbrirModulo(reporte);
        }

        private void AbrirReporteClientes()
        {
            frmRGC reporte = new frmRGC(ingreso);
            AbrirModulo(reporte);
        }

        public void RespaldarBD()
        {
            try
            {
                DateTime ahora = DateTime.Now;
                string marca = ahora.ToString("yyyy-MM-dd-HH-mm-ss-fff", CultureInfo.InvariantCulture);
                string carpeta = Path.Combine(Application.StartupPath, "Respaldos");
                if (!Directory.Exists(carpeta))
                    Directory.CreateDirectory(carpeta);
                string archivo = Path.Combine(carpeta, "Respaldo_" + marca + ".sql");

                ProcessStartInfo inicio = new ProcessStartInfo();
                inicio.FileName = "mysqldump";
                inicio.RedirectStandardInput = false;
                inicio.RedirectStandardOutput = true;
                inicio.UseShellExecute = false;
                inicio.CreateNoWindow = true;
                inicio.Arguments = string.Format(" --no-defaults -u{0} -p{1} -h{2} {3}",
                    ClsServidor.usuarioid, ClsServidor.claveid, ClsServidor.servidor, ClsServidor.nombrebd);

                using (Process proceso = Process.Start(inicio))
                using (StreamWriter salida = new StreamWriter(archivo))
                {
                    salida.WriteLine(proceso.StandardOutput.ReadToEnd());
                    proceso.WaitForExit();
                }

                MessageBox.Show(this, "Respaldo generado en:\n" + archivo,
                    "Respaldo realizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error al hacer el respaldo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                AbrirVentas();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F5)
            {
                CargarResumen();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                Application.Exit();
            }
            base.OnKeyDown(e);
        }
    }
}
