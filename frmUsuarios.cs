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
    public partial class frmUsuarios : Form
    {
        public string ingreso;
        public frmUsuarios(string login)
        {
            InitializeComponent();
            ingreso = login;
        }

        private void lblusuario_Click(object sender, EventArgs e)
        {

        }

        private void frmUsuarios_FormClosing(object sender, FormClosingEventArgs e)
        {
            frmMenu fm = new frmMenu(ingreso);
            fm.Show();
        }

        private void frmUsuarios_Load(object sender, EventArgs e)
        {
            ActualizarDG();
            txtId.Text = miclase.FolioSiguiente("IdUsu", "usuarios").ToString();
        }
        public void ActualizarDG()
        {
            miclase m = new miclase();
            dgusuarios.DataSource = m.Desplegar("SELECT IdUsu as ID, NombUsua as Nombre, RolUsua as Rol from usuarios");
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public void Limpia()
        {
            txtusuario.Clear();
            cbrol.Text = " ";
            txtclave.Clear();
        }
        public void Habilita()
        {
            cbrol.Enabled = true;
            txtusuario.Enabled = true;
            txtclave.Enabled = true;
        }
        public void Deshabilita()
        {
            txtclave.Enabled = false;
            cbrol.Enabled = false;
            txtusuario.Enabled = false;
        }

        private void dgusuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtId.Text = dgusuarios.CurrentRow.Cells[0].Value.ToString();
            txtusuario.Text = dgusuarios.CurrentRow.Cells[1].Value.ToString();
            txtclave.Text = dgusuarios.CurrentRow.Cells[2].Value.ToString();
            cbrol.Text = dgusuarios.CurrentRow.Cells[3].Value.ToString();
            btneliminar.Enabled = true;
            Habilita();
            txtId.Enabled = false;
            txtusuario.Focus();
        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            miclase c = new miclase();
            DataTable ci = c.Desplegar("Select NombUsua from usuarios where IdUsu='" + txtId.Text + "'");
            DialogResult result = MessageBox.Show("Esta seguro de eliminar permanentemente el usuario " + ci.Rows[0]["NombUsua"].ToString() + "", "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                c.Ejecutar("DELETE FROM `usuarios` WHERE `IdUsu`='" + txtId.Text + "'");
                MessageBox.Show("Se eliminó correctamente el usuario " + ci.Rows[0]["NombUsua"].ToString());
            }
            else
                MessageBox.Show("No se eliminó el usuario " + ci.Rows[0]["NombUsua"].ToString());
            finalizar();
        }

        private void txtusuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            miclase.SoloCaracteres(e);
             if (e.KeyChar == 13 && txtusuario.Text != "")
            txtclave.Focus();

        }

        private void btnguardar_Click(object sender, EventArgs e)
        {
            miclase n = new miclase();
            if (string.IsNullOrWhiteSpace(txtusuario.Text) ||
            string.IsNullOrWhiteSpace(txtclave.Text) ||
            string.IsNullOrWhiteSpace(cbrol.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos antes de guardar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtusuario.Focus();
                return;
            }
            else
            {
                DataTable dt = n.Desplegar("SELECT IdUsu from usuarios WHERE `NombUsua`='" + txtusuario.Text + "'");
                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Ya existe un usuario con el nombre " + txtusuario);
                }
                else
                {
                    n.Ejecutar("INSERT INTO usuarios values('" + txtId.Text + "','" + txtusuario.Text + "','" + txtclave.Text + "','" + cbrol.Text + "')");
                    MessageBox.Show("Se guardó correctamente el usuario " + txtusuario.Text);
                }
                finalizar();
            }
        }
   private void finalizar()
{
   ActualizarDG();
    Limpia();
    Deshabilita();
    btnguardar.Enabled = false;
    txtId.Enabled = true;
    cbrol.Text = "OPERADOR";
    txtId.Text = miclase.FolioSiguiente("IdUsu", "usuarios").ToString();
    txtId.Focus();
}
        private void txtclave_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13) cbrol.Focus();
        }

        private void cbrol_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
                if (btnguardar.Enabled == true)
                    btnguardar.Focus();
                else
                    btneliminar.Focus();
        }

        private void txtId_KeyPress(object sender, KeyPressEventArgs e)
        {
            miclase u = new miclase();
            miclase.SoloNumeros(e);
            if (e.KeyChar == 27)
                this.Close();
            if (e.KeyChar == 13 && txtusuario.Text != " ")
            {
                DataTable datos;
                datos = u.Desplegar("Select * from usuarios where IdUsu='" + txtId.Text + "'");
                Habilita();
                if (datos.Rows.Count > 0)
                {
                    txtusuario.Text = datos.Rows[0]["NombUsua"].ToString();
                    txtclave.Text = datos.Rows[0]["ClavUsua"].ToString();
                    cbrol.Text = datos.Rows[0]["RolUsua"].ToString();
                    btneliminar.Enabled = true;
                }
                else
                    btnguardar.Enabled = true;
                txtId.Enabled = false;
                txtusuario.Focus();
            }
        }

        private void cbrol_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblclave_Click(object sender, EventArgs e)
        {

        }

        private void txtclave_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

