using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using PymeSoft.UI;

namespace PymeSoft
{
    public partial class FrmAcceso : Form
    {
        public FrmAcceso()
        {
            InitializeComponent();
            Text = AppConfig.NombreProducto + " · Acceso";
            lblMarca.Text = AppConfig.NombreProducto;
            lblPieMarca.Text = AppConfig.NombreProducto + " · 2026";
            Image logo = Ui.Logo();
            pbLogo.Image = logo == null ? null : new Bitmap(logo);
            Ui.AplicarIcono(this);
            ActualizarBoton();
        }

        private void credenciales_TextChanged(object sender, EventArgs e)
        {
            lblError.Visible = false;
            ActualizarBoton();
        }

        private void ActualizarBoton()
        {
            btnaccesar.Enabled = tbusuario.Text.Trim().Length > 0 && tbcontraseña.Text.Length > 0;
        }

        private void btnaccesar_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            string usuario = tbusuario.Text.Trim();
            if (usuario.Length == 0 || tbcontraseña.Text.Length == 0)
            {
                MostrarError("Escribe tu usuario y tu contraseña.");
                return;
            }

            miclase acceso = new miclase();
            DataTable tabla = acceso.Desplegar(
                "SELECT u.id, u.password_hash FROM usuarios u WHERE u.usuario='" +
                usuario.Replace("'", "''") + "' AND u.activo=1");

            if (tabla.Rows.Count > 0 &&
                Seguridad.Verify(tbcontraseña.Text, tabla.Rows[0]["password_hash"].ToString()))
            {
                string login = tabla.Rows[0]["id"].ToString();
                acceso.Ejecutar("UPDATE usuarios SET ultimo_acceso=NOW() WHERE id='" + login + "'");
                frmMenu menu = new frmMenu(login);
                menu.Show();
                Hide();
            }
            else
            {
                MostrarError("Usuario o contraseña incorrectos. Intenta de nuevo.");
                tbcontraseña.Clear();
                tbcontraseña.Focus();
            }
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = mensaje;
            lblError.Visible = true;
        }

        private void tbusuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                tbcontraseña.Focus();
                e.Handled = true;
            }
        }

        private void tbcontraseña_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13 && btnaccesar.Enabled)
            {
                btnaccesar.PerformClick();
                e.Handled = true;
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            BeginInvoke(new MethodInvoker(delegate
            {
                tbusuario.Inner.Focus();
            }));
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                Close();
            base.OnKeyDown(e);
        }
    }
}
