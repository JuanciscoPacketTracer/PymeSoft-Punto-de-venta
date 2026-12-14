using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using PymeSoft.UI;
using PymeSoft.UI.Controls;

namespace PymeSoft
{
    public partial class frmMenu : Form
    {
        public string ingreso;
        private string _nombre = "Usuario";
        private string _rol = "OPERADOR";
        private string _rolNombre = "Operador";
        private readonly HashSet<string> _permisos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private bool _navegando;
        private UiButton btnReporteProveedores;
        private UiButton btnReporteVentas;

        public frmMenu(string login)
        {
            InitializeComponent();
            ingreso = login;
            Text = AppConfig.NombreProducto + " · Inicio";
            lblMarca.Text = AppConfig.NombreProducto;
            Image logo = Ui.Logo();
            pbLogo.Image = logo == null ? null : new Bitmap(logo);
            Ui.AplicarIcono(this);
            AgregarReportesExtendidos();
            FormClosed += delegate { if (!_navegando) Application.Exit(); };
        }

        private void frmMenu_Load(object sender, EventArgs e)
        {
            CultureInfo cultura = CultureInfo.GetCultureInfo("es-MX");
            lblFecha.Text = DateTime.Now.ToString("dddd, d 'de' MMMM 'de' yyyy", cultura);
            CargarUsuario();
            CargarPermisos();
            AplicarPermisos();
            CargarResumen();
        }

        private void CargarUsuario()
        {
            DataTable tabla = new miclase().Desplegar(
                "SELECT u.nombre_completo, r.codigo AS rol_codigo, r.nombre AS rol_nombre " +
                "FROM usuarios u JOIN roles r ON r.id = u.rol_id " +
                "WHERE u.id='" + ingreso.Replace("'", "''") + "' AND u.activo=1");

            if (tabla != null && tabla.Rows.Count > 0)
            {
                _nombre = tabla.Rows[0]["nombre_completo"].ToString();
                _rol = tabla.Rows[0]["rol_codigo"].ToString();
                _rolNombre = tabla.Rows[0]["rol_nombre"].ToString();
            }

            lblNombreUsuario.Text = _nombre;
            lblRolUsuario.Text = _rolNombre;
            lblSaludo.Text = "Hola, " + PrimerNombre(_nombre);
            lblIniciales.Text = Iniciales(_nombre);
        }

        private void CargarPermisos()
        {
            _permisos.Clear();
            DataTable tabla = new miclase().Desplegar(
                "SELECT p.codigo FROM permisos p " +
                "JOIN rol_permisos rp ON rp.permiso_id = p.id " +
                "JOIN usuarios u ON u.rol_id = rp.rol_id " +
                "WHERE u.id='" + ingreso.Replace("'", "''") + "'");

            if (tabla != null)
            {
                foreach (DataRow fila in tabla.Rows)
                    _permisos.Add(fila["codigo"].ToString());
            }
        }

        private bool TienePermiso(string codigo)
        {
            return _permisos.Contains(codigo);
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
            bool puedeVentas = TienePermiso("ventas.crear");
            bool puedeClientes = TienePermiso("clientes.gestionar");
            bool puedeProveedores = TienePermiso("proveedores.gestionar");
            bool puedeInventario = TienePermiso("inventario.gestionar");
            bool puedeUsuarios = TienePermiso("usuarios.gestionar");
            bool puedeReportes = TienePermiso("reportes.ver");
            bool puedeConfiguracion = TienePermiso("configuracion.gestionar");
            bool puedeRespaldos = TienePermiso("respaldos.gestionar");

            btnVentas.Visible = puedeVentas;
            cardVentas.Visible = puedeVentas;
            btnClientes.Visible = puedeClientes;
            cardClientes.Visible = puedeClientes;
            btnProveedores.Visible = puedeProveedores;
            btnArticulos.Visible = puedeInventario;
            cardArticulos.Visible = puedeInventario;
            btnUsuarios.Visible = puedeUsuarios;
            cardUsuarios.Visible = puedeUsuarios;
            btnReportes.Visible = puedeReportes;
            btnReporteClientes.Visible = puedeReportes;
            btnReporteProveedores.Visible = puedeReportes;
            btnReporteVentas.Visible = puedeReportes;
            btnConfig.Visible = puedeConfiguracion;
            btnRespaldo.Visible = puedeRespaldos;
        }

        private void CargarResumen()
        {
            lblVentasHoy.Text = Ui.Moneda(ConsultarDecimal(
                "SELECT COALESCE(SUM(v.total),0) FROM ventas v " +
                "JOIN estados_venta e ON e.id = v.estado_id " +
                "WHERE DATE(v.fecha_hora) = CURDATE() AND e.codigo <> 'CANCELADA'"));
            lblTicketsHoy.Text = ConsultarEntero(
                "SELECT COUNT(*) FROM ventas v " +
                "JOIN estados_venta e ON e.id = v.estado_id " +
                "WHERE DATE(v.fecha_hora) = CURDATE() AND e.codigo <> 'CANCELADA'").ToString();
            lblPorCobrar.Text = Ui.Moneda(ConsultarDecimal(
                "SELECT COALESCE(SUM(cc.saldo),0) FROM cuentas_por_cobrar cc " +
                "JOIN estados_cuenta ec ON ec.id = cc.estado_id " +
                "WHERE ec.codigo = 'PENDIENTE'"));
            lblStockBajo.Text = ConsultarEntero(
                "SELECT COUNT(*) FROM presentaciones WHERE activo=1 AND stock_min > 0 AND stock <= stock_min").ToString();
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

        private void AgregarReportesExtendidos()
        {
            btnReporteProveedores = CrearBotonReporte("Reporte proveedores", Icons.Proveedores,
                this.btnReporteProveedores_Click);
            btnReporteVentas = CrearBotonReporte("Reporte ventas", Icons.Dinero,
                this.btnReporteVentas_Click);

            int indice = navPanel.Controls.IndexOf(btnReporteClientes);
            navPanel.Controls.Add(btnReporteProveedores);
            navPanel.Controls.Add(btnReporteVentas);
            if (indice >= 0)
            {
                navPanel.Controls.SetChildIndex(btnReporteProveedores, indice + 1);
                navPanel.Controls.SetChildIndex(btnReporteVentas, indice + 2);
            }
        }

        private UiButton CrearBotonReporte(string texto, string icono, EventHandler click)
        {
            UiButton boton = new UiButton();
            boton.Kind = UiButtonKind.Nav;
            boton.Text = texto;
            boton.IconGlyph = icono;
            boton.AlinearIzquierda = true;
            boton.Padding = new Padding(44, 0, 0, 0);
            boton.Size = new Size(216, 40);
            boton.Margin = new Padding(0, 0, 0, 2);
            boton.TabIndex = 1;
            boton.Click += click;
            return boton;
        }

        private void btnReporteProveedores_Click(object sender, EventArgs e)
        {
            AbrirModulo(new frmRGP(ingreso));
        }

        private void btnReporteVentas_Click(object sender, EventArgs e)
        {
            AbrirModulo(new frmRGV(ingreso));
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
