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
    public partial class frmArticulos : Form{
    
        public string ingreso;
        public bool check;
        public frmArticulos(string login)
        {
            InitializeComponent();
            ingreso=login;
        }
        public void ActualizarDG()
        {
            miclase m = new miclase();
            dgarticulos.DataSource = m.Desplegar("SELECT CodiArti as Código, DescArti as Descrípción, PrecCompArti as 'Compra',	PrecVentArti as 'Venta',	ExisArti as Existencia,	StocMinArti as 'Stock Min',	StocMaxArti as 'Stock Max',	NombProv as Proveedor from articulos, proveedores where proveedores_IdProv=IdProv");
        }
        public void Limpia()
        {
            txtcodigo.Clear();
            txtdescripcion.Clear();
            txtpcompra.Clear();
            txtpventa.Clear();
            txtexistencia.Clear();
            txtminimo.Clear();
            txtmaximo.Clear();
            cbproveedor.DataSource=null;
            cbproveedor.Items.Clear();
        }
        public void Habilita()
        {
            txtdescripcion.Enabled = true;
            txtpcompra.Enabled = true;
            txtpventa.Enabled = true;
            txtexistencia.Enabled = true;
            txtminimo.Enabled = true;
            txtmaximo.Enabled = true;
           cbproveedor.Enabled=true;
        }
        public void Deshabilita()
        {
            txtdescripcion.Enabled = false;
            txtpcompra.Enabled = false;
            txtpventa.Enabled = false;
            txtexistencia.Enabled = false;
            txtminimo.Enabled = false;
            txtmaximo.Enabled = false;
           cbproveedor.Enabled=true;
        }

        private void frmArticulos_Load(object sender, EventArgs e)
        {
            ActualizarDG();
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmArticulos_FormClosing(object sender, FormClosingEventArgs e)
        {
            frmMenu fm = new frmMenu(ingreso);
            fm.Show();
        }

        private void dgarticulos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            miclase m = new miclase();
            LlenarCB();
            txtcodigo.Text = dgarticulos.CurrentRow.Cells[0].Value.ToString();
            txtdescripcion.Text = dgarticulos.CurrentRow.Cells[1].Value.ToString();
            txtpcompra.Text = dgarticulos.CurrentRow.Cells[2].Value.ToString();
            txtpventa.Text = dgarticulos.CurrentRow.Cells[3].Value.ToString();
            txtexistencia.Text = dgarticulos.CurrentRow.Cells[4].Value.ToString();
            txtminimo.Text = dgarticulos.CurrentRow.Cells[5].Value.ToString();
            txtmaximo.Text = dgarticulos.CurrentRow.Cells[6].Value.ToString();
            cbproveedor.Text=dgarticulos.CurrentRow.Cells[7].Value.ToString();
            btnmodificar.Enabled = true;
            btneliminar.Enabled = true;
            Habilita();
            txtcodigo.Enabled = false;
            txtdescripcion.Focus();
        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            miclase c = new miclase();
            DataTable ci = c.Desplegar("Select DescArti from articulos where CodiArti='" + txtcodigo.Text + "'");
            DialogResult result = MessageBox.Show("Esta seguro de eliminar permanentemente el articulo " + ci.Rows[0]["DescArti"].ToString() + "", "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                c.Ejecutar("DELETE FROM `articulos` WHERE `CodiArti`='" + txtcodigo.Text + "'");
                MessageBox.Show("Se eliminó correctamente el articulo " + ci.Rows[0]["DescArti"].ToString());
            }
            else
                MessageBox.Show("No se eliminó el articulo " + ci.Rows[0]["DescArti"].ToString());
        }

        private void txtcodigo_KeyPress(object sender, KeyPressEventArgs e)
        {
            miclase m = new miclase();
            if (e.KeyChar == 27)
                this.Close();
            if (e.KeyChar == 13 && txtcodigo.Text != "")
            {
                DataTable datos = m.Desplegar("SELECT DescArti as Descripción, PrecCompArti	as 'Compra', PrecVentArti as 'Venta', ExisArti as Existencia,	StocMinArti as 'Stock Min',	StocMaxArti as 'Stock Max',	NombProv as 'Proveedor' from articulos, proveedores where proveedores_IdProv=IdProv AND CodiArti='" + txtcodigo.Text + "'");
                Habilita();
                LlenarCB();
                if (datos.Rows.Count > 0)
                {
                    cbproveedor.Text = datos.Rows[0]["Proveedor"].ToString();
                    txtdescripcion.Text = datos.Rows[0]["Descripción"].ToString();
                    txtpcompra.Text = datos.Rows[0]["Precio de compra"].ToString();
                    txtpventa.Text = datos.Rows[0]["Precio de venta"].ToString();
                    txtexistencia.Text = datos.Rows[0]["Existencia"].ToString();
                    txtminimo.Text = datos.Rows[0]["Stock Min"].ToString();
                    txtmaximo.Text = datos.Rows[0]["Stock Max"].ToString();
                    btneliminar.Enabled = true;
                    btnmodificar.Enabled = true;
                }
                else
                    btnguardar.Enabled = true;
                txtdescripcion.Focus();
                txtcodigo.Enabled = false;
            }
        }

        private void btnmodificar_Click(object sender, EventArgs e)
        {
            miclase c = new miclase();
            {
                if (string.IsNullOrWhiteSpace(txtcodigo.Text) ||
                string.IsNullOrWhiteSpace(txtdescripcion.Text) ||
                string.IsNullOrWhiteSpace(txtexistencia.Text) ||
                string.IsNullOrWhiteSpace(txtmaximo.Text) ||
                string.IsNullOrWhiteSpace(txtminimo.Text) ||
                string.IsNullOrWhiteSpace(txtpventa.Text) ||
                    string.IsNullOrWhiteSpace(txtpcompra.Text))
                {
                    MessageBox.Show("Por favor, complete todos los campos antes de guardar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtdescripcion.Focus();
                    return;
                }
                else
                {
                    if (int.Parse(txtminimo.Text) > int.Parse(txtmaximo.Text))
                    {
                        MessageBox.Show("El Stock Minimo no puede ser mayor al Stock Maximo!");
                        txtminimo.Focus();
                        return;
                    }
                    else
                    {
                        if (int.Parse(txtminimo.Text) == int.Parse(txtmaximo.Text))
                        {
                            MessageBox.Show("El Stock Minimo y el Stock Maximo no pueden ser iguales!");
                            txtminimo.Focus();
                            return;
                        }
                        else
                        {
                            DataTable dt = c.Desplegar("SELECT IdProv from proveedores where NombProv='" + cbproveedor.Text + "'");
                            c.Ejecutar("UPDATE articulos set DescArti='" + txtdescripcion.Text + "',	PrecCompArti='" + txtpcompra.Text + "',	PrecVentArti='" + txtpventa.Text + "',	ExisArti='" + txtexistencia.Text + "',	StocMinArti='" + txtminimo.Text + "',	StocMaxArti='" + txtmaximo.Text + "', proveedores_IdProv='" + dt.Rows[0]["IdProv"].ToString() + "' WHERE `CodiArti`='" + txtcodigo.Text + "'");
                            MessageBox.Show("Se modificó correctamente el articulo " + txtdescripcion.Text, "AVISO", MessageBoxButtons.OK);
                        }
                    }
                }
                finalizar();
            }
        }
        private void finalizar()
        {
            ActualizarDG();
            Limpia();
            Deshabilita();
            btneliminar.Enabled = false;
            btnguardar.Enabled = false;
            btnmodificar.Enabled = false;
            txtcodigo.Enabled = true;
            txtcodigo.Focus();
        }

        private void btnguardar_Click(object sender, EventArgs e)
        {
            miclase c = new miclase();
            if (string.IsNullOrWhiteSpace(txtcodigo.Text) ||
            string.IsNullOrWhiteSpace(txtdescripcion.Text) ||
            string.IsNullOrWhiteSpace(txtexistencia.Text) ||
            string.IsNullOrWhiteSpace(txtmaximo.Text) ||
            string.IsNullOrWhiteSpace(txtminimo.Text) ||
            string.IsNullOrWhiteSpace(txtpventa.Text) ||
                string.IsNullOrWhiteSpace(txtpcompra.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos antes de guardar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtdescripcion.Focus();
                return;
            }
            else
            {
                if (int.Parse(txtminimo.Text) > int.Parse(txtmaximo.Text))
                {
                    MessageBox.Show("El Stock Minimo no puede ser mayor al Stock Maximo!");
                }
                else
                {
                    if (int.Parse(txtminimo.Text) == int.Parse(txtmaximo.Text))
                    {
                        MessageBox.Show("El Stock Minimo y el Stock Maximo no pueden ser iguales!");
                    }
                    else
                    {
                        DataTable dt = c.Desplegar("SELECT IdProv from proveedores where NombProv='" + cbproveedor.Text + "'");
                        c.Ejecutar("INSERT INTO articulos values('" + txtcodigo.Text + "','" + txtdescripcion.Text + "','" + txtpcompra.Text + "','" + txtpventa.Text + "','" + txtexistencia.Text + "','" + txtminimo.Text + "','" + txtmaximo.Text + "','" + dt.Rows[0]["IdProv"].ToString() + "')");
                        MessageBox.Show("Se guardó correctamente el cliente " + txtdescripcion.Text);
                    }
                }
            }
            finalizar();
        }

        private void txtcodproveedor_KeyPress(object sender, KeyPressEventArgs e)
        {
            miclase.SoloNumeros(e);
            if (e.KeyChar == 13&& txtcodigo.Text != "")
            txtpventa.Focus();
        }

        private void txtexistencia_KeyPress(object sender, KeyPressEventArgs e)
        {
            miclase.SoloNumeros(e);
            if (e.KeyChar == 13 && txtcodigo.Text != "")
                txtminimo.Focus();
        }

        private void txtminimo_KeyPress(object sender, KeyPressEventArgs e)
        {
            miclase.SoloNumeros(e);
            if (e.KeyChar == 13 && txtcodigo.Text != "")
                txtmaximo.Focus();
        }

        private void txtmaximo_KeyPress(object sender, KeyPressEventArgs e)
        {
            miclase.SoloNumeros(e);
            if (e.KeyChar == 13 && txtcodigo.Text != "")
            {
                if (int.Parse(txtminimo.Text) > int.Parse(txtmaximo.Text))
                {
                    MessageBox.Show("El Stock Minimo no puede ser mayor al Stock Maximo!");
                }
                else 
                {
                    if (int.Parse(txtminimo.Text) == int.Parse(txtmaximo.Text))
                    {
                        MessageBox.Show("El Stock Minimo y el Stock Maximo no pueden ser iguales!");
                    }
                    else
                    {
                    if (btnmodificar.Enabled == true)
                        btnmodificar.Focus();
                    else
                        btnguardar.Focus();
                    }
                }
            }
        }

        private void txtpventa_KeyPress(object sender, KeyPressEventArgs e)
        {
            miclase.SoloNumerosPD(e);
            if (e.KeyChar == 13)
                txtpcompra.Focus();
        }

        private void txtpcompra_KeyPress(object sender, KeyPressEventArgs e)
        {
            miclase.SoloNumerosPD(e);
            if (e.KeyChar == 13)
                txtexistencia.Focus();
        }

        private void txtdescripcion_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
                cbproveedor.Focus();
        }
        private void LlenarCB()
        {
            miclase con = new miclase();
            DataTable dt3 = con.Desplegar("SELECT IdProv, NombProv FROM proveedores");
            cbproveedor.ValueMember = "IdProv";
            cbproveedor.DisplayMember = "NombProv";
            cbproveedor.DataSource = dt3;
        }
        private void txtdescripcion_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbproveedor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13 && txtcodigo.Text != "")
                txtpventa.Focus();
        }

        private void cbsort_Click(object sender, EventArgs e)
        {
            if (cbsort.Checked == true)
            {
                check = false;
                cbordenar.Enabled = true;
                cbordenar.Visible = true;
                llenarcbordenar();
                check = true;
                cbordenar.Focus();
            }
            else
            {
                ActualizarDG();
                cbordenar.Visible = false;
                cbordenar.Enabled = false;
                check = false;
            }
        }
        private void llenarcbordenar()
        {
            miclase con = new miclase();
            DataTable dt7 = con.Desplegar("SELECT IdProv, NombProv FROM proveedores");
            cbordenar.ValueMember = "IdProv";
            cbordenar.DisplayMember = "NombProv";
            cbordenar.DataSource = dt7;
        }

        private void cbordenar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (check == true)
            {
                miclase llenar = new miclase();
                miclase c = new miclase();
                DataTable d1 = c.Desplegar("Select IdProv from proveedores where NombProv='" + cbordenar.Text + "'");
                dgarticulos.DataSource = llenar.Desplegar("SELECT CodiArti as Código, DescArti as Descrípción, PrecCompArti as 'Compra',	PrecVentArti as 'Venta',	ExisArti as Existencia,	StocMinArti as 'Stock Min',	StocMaxArti as 'Stock Max',	NombProv as Proveedor from articulos, proveedores where proveedores_IdProv=IdProv AND IdProv='" + d1.Rows[0][0].ToString() + "'");
            }
        }

    }
}