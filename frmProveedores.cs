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
    public partial class frmProveedores : Form
    {
        public string ingreso;
        public frmProveedores(string login)
        {
            InitializeComponent();
            ingreso = login;
        }
        
        public void ActualizarDG()
        {
            miclase n = new miclase();
            dgproveedores.DataSource = n.Desplegar("SELECT IdProv as Id, RFCProv as RFC, NombProv as Nombre, DireProv as Dirección, TeleProv as Teléfono, EmaiProv as Email from proveedores");
        }
        private void frmProveedores_Load(object sender, EventArgs e)
        {
            ActualizarDG();
            txtcodigo.Text = miclase.FolioSiguiente("IdProv", "proveedores").ToString();
        }

        private void frmProveedores_FormClosing(object sender, FormClosingEventArgs e)
        {
            frmMenu fm = new frmMenu(ingreso);
            fm.Show();
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            this.Close();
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
            txtrfc.Enabled = false;
            txtnombre.Enabled = false;
            txtdireccion.Enabled = false;
            txttelefono.Enabled = false;
            txtemail.Enabled = false;
        }
        private void dgproveedores_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            txtcodigo.Text = dgproveedores.CurrentRow.Cells[0].Value.ToString();
            txtrfc.Text = dgproveedores.CurrentRow.Cells[1].Value.ToString();
            txtnombre.Text = dgproveedores.CurrentRow.Cells[2].Value.ToString();
            txtdireccion.Text = dgproveedores.CurrentRow.Cells[3].Value.ToString();
            txttelefono.Text = dgproveedores.CurrentRow.Cells[4].Value.ToString();
            txtemail.Text = dgproveedores.CurrentRow.Cells[5].Value.ToString();
            btnguardar.Enabled = true;
            btneliminar.Enabled = true;
            Habilita();
            txtcodigo.Enabled = false;
            txtrfc.Focus();
        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            miclase c = new miclase();
            DataTable ci = c.Desplegar("Select NombProv from proveedores where IdProv='" + txtcodigo.Text + "'");
            DialogResult result = MessageBox.Show("Esta seguro de eliminar permanentemente el proveedor " + ci.Rows[0]["NombProv"].ToString() + "", "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                c.Ejecutar("DELETE FROM proveedores WHERE `IdProv`='" + txtcodigo.Text + "'");
                MessageBox.Show("Se eliminó correctamente el proveedor " + ci.Rows[0]["NombProv"].ToString());
            }
            else
                MessageBox.Show("No se eliminó el proveedor " + ci.Rows[0]["NombProv"].ToString());
            finalizar();   
        }
        private void finalizar()
        {
            ActualizarDG();
            btnguardar.Enabled = false;
            btneliminar.Enabled = false;
            btnguardar.Enabled = false;
            Limpia();
            Deshabilita();
            txtcodigo.Enabled = true;
            txtcodigo.Focus();
        }

   

        private void txtrfc_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13) txtnombre.Focus();
        }

        private void txtcodigo_KeyPress(object sender, KeyPressEventArgs e)
        {
            miclase p = new miclase();
            miclase.SoloNumeros(e);
            if (e.KeyChar == 27)
                this.Close();
            if (e.KeyChar == 13 && txtcodigo.Text != "")
            {
                DataTable datos = p.Desplegar("Select * from proveedores where IdProv='" + txtcodigo.Text + "'");
                Habilita();
                if (datos.Rows.Count > 0)
                {
                    txtrfc.Text = datos.Rows[0]["RFCProv"].ToString();
                    txtnombre.Text = datos.Rows[0]["NombProv"].ToString();
                    txtdireccion.Text = datos.Rows[0]["DireProv"].ToString();
                    txttelefono.Text = datos.Rows[0]["TeleProv"].ToString();
                    txtemail.Text = datos.Rows[0]["EmaiProv"].ToString();
                    btneliminar.Enabled = true;
                }
                    btnguardar.Enabled = true;
                txtrfc.Focus();
                txtcodigo.Enabled = false;
            }
        }

        private void btnmodificar_Click(object sender, EventArgs e)
        {
            miclase c = new miclase();
            if (string.IsNullOrWhiteSpace(txtnombre.Text) ||
               string.IsNullOrWhiteSpace(txtrfc.Text) ||
               string.IsNullOrWhiteSpace(txttelefono.Text) ||
               string.IsNullOrWhiteSpace(txtemail.Text) ||
               string.IsNullOrWhiteSpace(txtdireccion.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos antes de guardar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtrfc.Focus();
                return;
            }
            else
            {
                c.Ejecutar("UPDATE proveedores SET RFCProv='" + txtrfc.Text + "', NombProv='" + txtnombre.Text + "', DireProv='" + txtdireccion.Text + "', TeleProv='" + txttelefono.Text + "',	EmaiProv='" + txtemail.Text + "' WHERE `IdProv`='" + txtcodigo.Text + "'");
                MessageBox.Show("Se modificó correctamente el proveedor" + txtnombre.Text, "AVISO", MessageBoxButtons.OK);
                finalizar();
            }
        }

        private void txtnombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13) txtdireccion.Focus();
        }

        private void txtdireccion_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13) txttelefono.Focus();
        }

        private void txtemail_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtemail_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
                    btnguardar.Focus();
        }

        private void btnguardar_Click(object sender, EventArgs e)
        {
            miclase c = new miclase();
            if (string.IsNullOrWhiteSpace(txtnombre.Text) ||
               string.IsNullOrWhiteSpace(txtrfc.Text) ||
               string.IsNullOrWhiteSpace(txttelefono.Text) ||
               string.IsNullOrWhiteSpace(txtemail.Text) ||
               string.IsNullOrWhiteSpace(txtdireccion.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos antes de guardar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtrfc.Focus();
                return;
            }
            else
            {
                List<string> campos = new List<string> { "IdProv", "RFCProv", "NombProv", "DireProv", "TeleProv", "EmaiProv" };
                List<string> valores = new List<string> { txtcodigo.Text, txtrfc.Text, txtnombre.Text, txtdireccion.Text, txttelefono.Text, txtemail.Text };
                txtcodigo.Text = c.ListaListaGuardar("proveedores", campos, valores).ToString();
                MessageBox.Show("Se guardó correctamente el proveedor " + txtnombre.Text);
                ActualizarDG();
                btneliminar.Enabled = true;
            }

        }

        private void txttelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            miclase.SoloNumeros(e);
            if (e.KeyChar == 13) txtemail.Focus();
        }

    }
}
