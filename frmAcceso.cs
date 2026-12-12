using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace PymeSoftJuan
{
    public partial class FrmAcceso : Form
    {
        public FrmAcceso()
        {
            InitializeComponent();
        }

        private void btnaccesar_Click(object sender, EventArgs e)
        {
            miclase c = new miclase();
            DataTable t = c.Desplegar("SELECT IdUsu, ClavUsua from usuarios where NombUsua='" + tbusuario.Text + "'");
            if (t.Rows.Count > 0 && (t.Rows[0]["ClavUsua"].ToString() == tbcontraseña.Text))
            {
                if (t.Rows.Count > 0)
                {
                    string login = t.Rows[0]["IdUsu"].ToString();
                    frmMenu a = new frmMenu(login);
                    a.Show();
                    this.Hide();
                }
            }
            else
            {
                MessageBox.Show("Ingrese un usuario y contraseña validos", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                tbcontraseña.Clear();
                tbcontraseña.Focus();
            }
        }

        private void tbusuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13 && tbusuario.Text != "")
                tbcontraseña.Focus();
        }

        private void tbcontraseña_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13 && tbcontraseña.Text != "")
                btnaccesar.Focus();
        }
        private void button1_Click(object sender, EventArgs e)
        {
           
        }
    }
}
