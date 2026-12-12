using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using PymeSoftJuan.UI;

namespace PymeSoftJuan
{
    public partial class FrmConfig : UiPage
    {
        public string ingreso;

        public FrmConfig(string login)
        {
            InitializeComponent();
            ingreso = login;
            SetHeader("Configuración", "Revisa la conexión a la base de datos y la identidad visual del sistema.");
        }

        private void FrmConfig_Load(object sender, EventArgs e)
        {
            txtServidor.Text = ClsServidor.servidor;
            txtBaseDatos.Text = ClsServidor.nombrebd;
            txtUsuario.Text = ClsServidor.usuarioid;
            txtClave.PasswordChar = '●';
            txtClave.Text = ClsServidor.claveid;
            lblEstado.Text = "Sin comprobar.";
            lblEstado.ForeColor = Theme.TextoSecundario;
        }

        private void btnProbar_Click(object sender, EventArgs e)
        {
            lblEstado.Text = "Comprobando conexión...";
            lblEstado.ForeColor = Theme.AzulTexto;
            Application.DoEvents();

            string cadena = "server=" + ClsServidor.servidor +
                            ";userid=" + ClsServidor.usuarioid +
                            ";password=" + ClsServidor.claveid +
                            ";database=" + ClsServidor.nombrebd;

            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();
                    lblEstado.Text = "Conexión correcta con " + ClsServidor.nombrebd + ".";
                    lblEstado.ForeColor = Theme.ExitoTexto;
                }
            }
            catch (Exception ex)
            {
                lblEstado.Text = "No se pudo conectar: " + ex.Message;
                lblEstado.ForeColor = Theme.PeligroTexto;
            }
        }

        private void FrmConfig_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.ApplicationExitCall)
                return;

            frmMenu menu = new frmMenu(ingreso);
            menu.Show();
        }
    }
}
