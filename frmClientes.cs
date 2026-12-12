using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace PymeSoftJuan
{
    public partial class frmClientes : Form
    {
        public string ingreso;
        public frmClientes(string login)
        {
            InitializeComponent();
            ingreso=login;
        }
        private void frmClientes_Load(object sender, EventArgs e)
        {
            ActualizarDG();
        }
        public void ActualizarDG()
        {
            miclase m = new miclase();
            dgclientes.DataSource = m.Desplegar("SELECT IdClie as ID, RFCClie as RFC, NombClie as Nombre, DireClie as Dirección, TeleClie as Teléfono, EmaiClie as Email From clientes");
        }
        private void btnsalir_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }
        private void frmClientes_FormClosing(object sender, FormClosingEventArgs e)
        {
            frmMenu fm = new frmMenu(ingreso);
            fm.Show();
        }
        public void Limpia()
        {
            txtcodigo.Clear();
            txtrfc.Clear();
            txtnombre.Clear();
            txtdireccion.Clear();
            txttelefono.Clear();
            txtemail.Clear();
        }
        public void Habilita()
        {
            txtrfc.Enabled = true;
            txtnombre.Enabled = true;
            txtdireccion.Enabled = true;
            txttelefono.Enabled = true;
            txtemail.Enabled = true;
        }
        public void Deshabilita()
        {
            txtcodigo.Enabled = false;
            txtrfc.Enabled = false;
            txtnombre.Enabled = false;
            txtdireccion.Enabled = false;
            txttelefono.Enabled = false;
            txtemail.Enabled = false;
        }
        private void dgclientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtcodigo.Text = dgclientes.CurrentRow.Cells[0].Value.ToString();
            txtrfc.Text = dgclientes.CurrentRow.Cells[1].Value.ToString();
            txtnombre.Text = dgclientes.CurrentRow.Cells[2].Value.ToString();
            txtdireccion.Text = dgclientes.CurrentRow.Cells[3].Value.ToString();
            txttelefono.Text = dgclientes.CurrentRow.Cells[4].Value.ToString();
            txtemail.Text = dgclientes.CurrentRow.Cells[5].Value.ToString();
            btnguardar.Enabled = true;
            btneliminar.Enabled = true;
            Habilita();
            txtcodigo.Enabled = false;
            txtrfc.Focus();
        }
        private void btneliminar_Click(object sender, EventArgs e)
        {
            miclase  c = new miclase();
            DataTable ci = c.Desplegar("Select NombClie from clientes where IdClie='" + txtcodigo.Text + "'");
            DialogResult result = MessageBox.Show("Esta seguro de eliminar permanentemente el cliente " + ci.Rows[0]["NombClie"].ToString() + "", "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                c.Ejecutar("DELETE FROM `clientes` WHERE `IdClie`='" + txtcodigo.Text + "'");
                MessageBox.Show("Se eliminó correctamente el cliente " + ci.Rows[0]["NombClie"].ToString());
            }
            else
                MessageBox.Show("No se eliminó el cliente " + ci.Rows[0]["NombClie"].ToString());
            finalizar();
        }
       private void finalizar()
    {
        ActualizarDG();
        Limpia();
        Deshabilita();
        btnguardar.Enabled = false;
        btneliminar.Enabled = false;
        btnNuevo.Enabled = true;

    }

        private void txtrfc_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13) txtnombre.Focus();
        }

        private void txtcodigo_KeyPress(object sender, KeyPressEventArgs e)
        {
            miclase m = new miclase();
            miclase.SoloNumeros(e);
            if (e.KeyChar == 27)
                this.Close();
            if (e.KeyChar == 13 && txtcodigo.Text != "")
            {
                DataTable datos = m.Desplegar("Select * from clientes where IdClie='" + txtcodigo.Text + "'");
                Habilita();
                if (datos.Rows.Count > 0)
                {
                    txtrfc.Text = datos.Rows[0]["RFCClie"].ToString();
                    txtnombre.Text = datos.Rows[0]["NombClie"].ToString();
                    txtdireccion.Text = datos.Rows[0]["DireClie"].ToString();
                    txttelefono.Text = datos.Rows[0]["TeleClie"].ToString();
                    txtemail.Text = datos.Rows[0]["EmaiClie"].ToString();
                    btneliminar.Enabled = true;
                    btnguardar.Enabled = true;
                }
                else
                    btnguardar.Enabled = true;
                txtrfc.Focus();
                txtcodigo.Enabled = false;
            }
        }

        private void btnmodificar_Click(object sender, EventArgs e)
        {
            miclase c = new miclase();
            if (string.IsNullOrWhiteSpace(txtnombre.Text) || string.IsNullOrWhiteSpace(txtrfc.Text)
                || string.IsNullOrWhiteSpace(txttelefono.Text)
                || string.IsNullOrWhiteSpace(txtdireccion.Text) || string.IsNullOrWhiteSpace(txtemail.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos antes de guardar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtnombre.Focus();
                return;
            }
            else
            {
                c.Ejecutar("UPDATE clientes set RFCClie='" + txtrfc.Text + "',	NombClie='" + txtnombre.Text + "',	DireClie='" + txtdireccion.Text + "', TeleClie='" + txttelefono.Text + "', EmaiClie='" + txtemail.Text + "' WHERE `IdClie`='" + txtcodigo.Text + "'");
                MessageBox.Show("Se modificó correctamente el cliente" + txtnombre.Text, "AVISO",MessageBoxButtons.OK);
            }
            finalizar();
        }

        private void txtdireccion_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13) txttelefono.Focus();
        }

        private void txtnombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13) txtdireccion.Focus();
        }

        private void txttelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            miclase.SoloNumeros(e);
            if (e.KeyChar == 13) txtemail.Focus();
        }

        private void txtemail_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
                    btnguardar.Focus();
        }

        private void btnguardar_Click(object sender, EventArgs e)
        {
            miclase c = new miclase();
            if (string.IsNullOrWhiteSpace(txtnombre.Text)||string.IsNullOrWhiteSpace(txtrfc.Text)||string.IsNullOrWhiteSpace(txttelefono.Text)||string.IsNullOrWhiteSpace(txtemail.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos antes de guardar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtnombre.Focus();
                return;
            }
            else
            {
                List<string> campos = new List<string> { "IdClie", "RFCClie", "NombClie", "DireClie", "TeleClie","EmaiClie" };
                List<string> valores = new List<string> { txtcodigo.Text, txtrfc.Text,txtnombre.Text,txtdireccion.Text,txttelefono.Text,txtemail.Text};
                txtcodigo.Text=c.ListaListaGuardar("clientes", campos, valores).ToString();
                MessageBox.Show("Se guardó correctamente el cliente " + txtnombre.Text);
                ActualizarDG();
                btneliminar.Enabled = true;
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            finalizar();
            Habilita();
            txtrfc.Focus();
            btnguardar.Enabled = true;
        }
    }
}
