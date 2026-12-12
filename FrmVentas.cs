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
    public partial class frmVentas : Form
    {
        public string ingreso;
        public frmVentas(string login)
        {
            InitializeComponent();
            ingreso = login;
        }
        miclase v = new miclase();
        public DataTable r;
        public bool check = false;
        public int cant;
        public int min;
        public double total;
        
        private void frmVentas_Load(object sender, EventArgs e)
        {
            pbfachada.Height = 373;
            pbfachada.Width = 211;
            miclase c = new miclase();
            check = false;
            cbCliente.DataSource = c.Desplegar("SELECT NombClie, IdClie FROM clientes");
            cbCliente.ValueMember = "IdClie";
            cbCliente.DisplayMember = "NombClie";
            check = true;
            actualizarclientes();
            tbpago.Enabled = false;
            checkbIVA.Enabled = false;
            lblfolio.Text = miclase.FolioSiguiente("IdEncaTick", "encabezadoticket").ToString();
            lblFecha.Text = DateTime.Now.ToString("dd/MM/yy");
            lblHora.Text = DateTime.Now.ToString("HH:mm");
        }
        private void actualizarclientes()
        {
            r = v.Desplegar("SELECT IdClie FROM clientes WHERE NombClie='" + cbCliente.Text + "'");
            tbcodigo.Text = r.Rows[0]["IdClie"].ToString();
            r.Reset();
            r = v.Desplegar("SELECT TeleClie FROM clientes WHERE IdClie='" + tbcodigo.Text + "'");
            tbtelefono.Text = r.Rows[0]["TeleClie"].ToString();
            r.Reset();
        }
        private void limpiaarticulos()
        {
            tbprecio.Clear();
            tbcantidad.Clear();
            tbdescripcion.Clear();
            tbcodproducto.Clear();
            tbcodproducto.Focus();
        }
        private void llenarlbs()
        {
            lbcodigo.Items.Add(tbcodproducto.Text);
            lbdescripcion.Items.Add(tbdescripcion.Text);
            lbcantidad.Items.Add(tbcantidad.Text);
            lbprecio.Items.Add("$"+tbprecio.Text+".00");
            lbtotal.Items.Add(double.Parse(tbcantidad.Text) * double.Parse(tbprecio.Text));
        }
        private void cbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (check == true)
                actualizarclientes();
        }
        
        private void tbcodigo_KeyPress(object sender, KeyPressEventArgs e)
        {
            miclase.SoloNumeros(e);
            bool exist = false;
            r = v.Desplegar("SELECT IdClie FROM clientes");
            foreach (DataRow row in r.Rows)
                if (row["IdClie"].ToString() == tbcodigo.Text)
                    exist = true;
            r.Reset();
            if (exist == true)
            if (e.KeyChar == 13 && tbcodigo.Text != "")
            {
                check = false;
                r = v.Desplegar("SELECT NombClie FROM clientes WHERE IdClie='" + tbcodigo.Text + "'");
                cbCliente.Text = r.Rows[0]["NombCLie"].ToString();
                r.Reset();
                r = v.Desplegar("SELECT TeleClie FROM clientes WHERE IdClie='" + tbcodigo.Text + "'");
                tbtelefono.Text = r.Rows[0]["TeleClie"].ToString();
                r.Reset();
                check = true;
                tbcodproducto.Focus();
            }
            if (e.KeyChar == 27)
                this.Close();
        }
        

        private void tbcodproducto_KeyPress(object sender, KeyPressEventArgs e)
        {
            miclase.SoloNumeros(e);
            r = v.Desplegar("SELECT DescArti, PrecVentArti, ExisArti  FROM articulos where CodiArti='" + tbcodproducto.Text + "'");
            if (e.KeyChar == 13 && tbcodproducto.Text != "")
            {
                if (r.Rows.Count > 0)
                {
                    if (int.Parse(r.Rows[0]["ExisArti"].ToString()) > 0)
                    {

                        tbdescripcion.Text = r.Rows[0]["DescArti"].ToString();
                        tbprecio.Text = r.Rows[0]["PrecVentArti"].ToString();
                        tbcantidad.Enabled = true;
                        tbcantidad.Text = "1";
                        if (cbmenudeo.Checked == false)
                            tbcantidad.Focus();
                        else
                        {
                            min = int.Parse(r.Rows[0]["StocMinArti"].ToString());
                            r.Reset();
                            r = v.Desplegar("SELECT ExisArti FROM articulos WHERE CodiArti='" + tbcodproducto.Text + "'");
                            float exist = float.Parse(r.Rows[0]["ExisArti"].ToString());
                            r.Reset();
                            v.Ejecutar("Update articulos set ExisArti= '" + (exist - float.Parse(tbcantidad.Text)) + "'where CodiArti='" + tbcodproducto.Text + "'");
                            if (exist - float.Parse(tbcantidad.Text) <= min)
                                MessageBox.Show("El articulo " + tbdescripcion + " se encuentra en Minimo de Stock", "ADVERTENCIA!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            llenarlbs();
                            limpiaarticulos();
                            tbcantidad.Enabled = false;
                            r.Reset();
                            tbcodproducto.Focus();
                        }
                    }
                    else
                    {
                        MessageBox.Show("El producto " + tbdescripcion.Text + " No tiene ninguna existencia en la BD");
                        limpiaarticulos();
                        tbcantidad.Enabled = false;
                        r.Reset();
                        tbcodproducto.Focus();
                    }
                }
                else 
                {
                    MessageBox.Show("Ingrese un Codigo de articulo válido");
                    limpiaarticulos();
                    tbcodproducto.Focus();
                }
            }
            if (e.KeyChar == 27 && lbcodigo.Items.Count!=0)
            {
                limpiaarticulos();
                tbpago.Enabled = true;
                checkbIVA.Enabled = true;
                for (int n = 0; n < lbtotal.Items.Count; n++)
                    total = total + double.Parse((lbtotal.Items[n]).ToString());
                lblSubTotal.Text = total.ToString();
                if (checkbIVA.Checked == true)
                {
                    lblIVA.Text = (total * 0.16).ToString(); ;
                    total = total + double.Parse(lblIVA.Text);
                }
                lblNeto.Text = total.ToString();
                tbpago.Focus();
                pbfachada.Visible = false;
            }
        }
        private void tbcantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
                miclase.SoloNumeros(e);
                r.Reset();
                if (e.KeyChar == 13 && tbcodproducto.Text != "")
                {
                    r = v.Desplegar("SELECT ExisArti, StocMinArti FROM articulos WHERE CodiArti='" + tbcodproducto.Text + "'");
                    if (int.Parse(tbcantidad.Text) <= int.Parse(r.Rows[0]["ExisArti"].ToString()))
                    {
                        cant = int.Parse(r.Rows[0]["ExisArti"].ToString());
                        min= int.Parse(r.Rows[0]["StocMinArti"].ToString());
                        r.Reset();
                        r = v.Desplegar("SELECT ExisArti FROM articulos WHERE CodiArti='" + tbcodproducto.Text + "'");
                        float exist = float.Parse(r.Rows[0]["ExisArti"].ToString());
                        r.Reset();
                        v.Ejecutar("Update articulos set ExisArti= '" + (exist - float.Parse(tbcantidad.Text)) + "'where CodiArti='" + tbcodproducto.Text + "'");
                        if (exist - float.Parse(tbcantidad.Text) <= min)
                            MessageBox.Show("El articulo " + tbdescripcion + " se encuentra en Minimo de Stock", "ADVERTENCIA!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        llenarlbs();
                        limpiaarticulos();
                        tbcantidad.Text = "1";
                        tbcodproducto.Focus();
                        r.Reset();
                        tbcantidad.Enabled = false;
                    }
                    else
                        if (int.Parse(r.Rows[0]["ExisArti"].ToString()) == 0)
                        {
                            MessageBox.Show("El producto " + tbdescripcion.Text + " No tiene ninguna existencia en la BD");
                            limpiaarticulos();
                            tbcantidad.Enabled = false;
                            tbcodproducto.Focus();
                        }
                        else
                        {
                            cant = int.Parse(r.Rows[0]["ExisArti"].ToString());
                            min = int.Parse(r.Rows[0]["StocMinArti"].ToString());
                            DialogResult result = MessageBox.Show("Solo hay " + cant + " en existencia, ¿Las quiere?", "AVISO",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                            if (result == DialogResult.Yes)
                            {
                                tbcantidad.Text = r.Rows[0]["ExisArti"].ToString();
                                r = v.Desplegar("SELECT ExisArti FROM articulos WHERE CodiArti='" + tbcodproducto.Text + "'");
                                float exist = float.Parse(r.Rows[0]["ExisArti"].ToString());
                                r.Reset();
                                v.Ejecutar("Update articulos set ExisArti='" + (exist - float.Parse(tbcantidad.Text)) + "' WHERE CodiArti='" + tbcodproducto.Text + "'");
                                    if (exist - float.Parse(tbcantidad.Text) <= min)
                            MessageBox.Show("El articulo " + tbdescripcion + " se encuentra en Minimo de Stock", "ADVERTENCIA!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                llenarlbs();
                                limpiaarticulos();
                                tbcantidad.Text = "1";
                                r.Reset();
                            }
                            else
                                limpiaarticulos();

                            tbcodproducto.Focus();
                            r.Reset();
                            tbcantidad.Enabled = false;
                        }
                }
        }

        private void btnañadir_Click(object sender, EventArgs e)
        {
            
        }

        private void frmVentas_Leave(object sender, EventArgs e)
        {

        }

        private void frmVentas_FormClosing(object sender, FormClosingEventArgs e)
        {
            frmMenu fm = new frmMenu(ingreso);
            miclase m1 = new miclase();
            miclase m2 = new miclase();
            for (int n = 0; n < lbcodigo.Items.Count; n++)
            {
                DataTable m = m2.Desplegar("SELECT ExisArti FROM articulos WHERE CodiArti='" + lbcodigo.Items[n].ToString() + "'");
                float exist = float.Parse(m.Rows[0]["ExisArti"].ToString());
                m1.Ejecutar("UPDATE articulos set ExisArti='" + (exist + float.Parse(lbcantidad.Items[n].ToString())) + "' WHERE CodiArti='" + lbcodigo.Items[n].ToString() + "'");
                m.Reset();
            }
            fm.Show();
        }

        private void btnventa_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void tbpago_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13 && tbpago.Text != "")
            {
                
                    if (tbcodigo.Text=="1")
                    {
                        if (double.Parse(lblNeto.Text) > double.Parse(tbpago.Text))
                        {
                    MessageBox.Show("Porfavor ingrese una cantidad mayor a $ " +lblNeto.Text);
                    tbpago.Clear();
                    }
                    else
                    {
                        lblcambio1.Visible = true;
                        lblcambio2.Visible = true;
                        btnventa.Visible = true;
                        lblcambio2.Text = (double.Parse(tbpago.Text) - double.Parse(lblNeto.Text)).ToString();
                        btnventa.Focus();
                        
                    }
                }
                else
                {
                    if (double.Parse(lblNeto.Text) > double.Parse(tbpago.Text))
                    {
                        btncredito.Visible = true;
                        btncredito.Text = "CARGAR A CREDITO";
                        btnNocredito.Visible = true;
                        btncredito.Enabled = true;
                        btnNocredito.Enabled = true;
                        btncredito.Focus();
                    }
                    else
                    {
                        lblcambio1.Visible = true;
                        lblcambio2.Visible = true;
                        btnventa.Visible = true;
                        lblcambio2.Text = (double.Parse(tbpago.Text) - double.Parse(lblNeto.Text)).ToString();
                        btnventa.Focus();
                    }
                }
            }
        }

        private void checkbIVA_Click(object sender, EventArgs e)
        {
            if (checkbIVA.Checked == true)
            {
                lblIVA.Text = (total * 0.16).ToString(); ;
                total = total + double.Parse(lblIVA.Text);
            }
            else if (checkbIVA.Checked == false)
            {
                total = total - double.Parse(lblIVA.Text);
                lblIVA.Text = "0.00";
            }

            lblNeto.Text = total.ToString();
        }

        private void cbmenudeo_MouseClick(object sender, MouseEventArgs e)
        {
            tbcodproducto.Focus();
        }
        private void btnventa_Click_1(object sender, EventArgs e)
        {
            
            v.Ejecutar("Insert into encabezadoticket values('" + lblfolio.Text + "','" + lblNeto.Text + "','" + tbpago.Text + "','" + lblcambio2.Text + "','" + lblFecha.Text + "','" + lblHora.Text + "','" + tbcodigo.Text + "','" + ingreso + "')");
            for (int n = 0; n < lbcodigo.Items.Count; n++)
                v.Ejecutar("Insert into contenidoticket values('" + miclase.FolioSiguiente("IdContTick", "contenidoticket").ToString() + "','" + lbcantidad.Items[n].ToString() + "','" + lbtotal.Items[n].ToString() + "','" + lbcodigo.Items[n].ToString() + "','" + lblfolio.Text + "')");
            ImprimirTicket();
            lbcodigo.Items.Clear();
            lbdescripcion.Items.Clear();
            lbprecio.Items.Clear();
            lbtotal.Items.Clear();
            lbcantidad.Items.Clear();
            lblSubTotal.Text = "0.00";
            lblIVA.Text = "0.00";
            lblNeto.Text = "0.00";
            lblcambio1.Visible = false;
            lblcambio2.Visible = false;
            btnventa.Visible = false;
            tbpago.Clear();
            lblfolio.Text = miclase.FolioSiguiente("IdEncaTick", "encabezadoticket").ToString();
            total = 0;
            tbcodigo.Focus();
            pbfachada.Visible = true;
        }

        private void gbventa_Enter(object sender, EventArgs e)
        {

        }

        private void btnNocredito_Click(object sender, EventArgs e)
        {
            tbpago.Clear();
            tbpago.Focus();
        } 
        private void btncredito_Click(object sender, EventArgs e)
        {
            miclase cn = new miclase();
            DataTable d = cn.Desplegar("Select CanDeu FROM deudas WHERE clientes_IdClie='"+tbcodigo.Text+"'");
            if (d.Rows.Count > 0)
            {
                cn.Ejecutar("UPDATE deudas set CanDeu='" + (double.Parse(d.Rows[0]["CanDeu"].ToString()) + (double.Parse(lblNeto.Text) - double.Parse(tbpago.Text))) + "' WHERE clientes_IdClie='" + tbcodigo.Text + "'");
            }
            else
            {
                cn.Ejecutar("INSERT INTO deudas VALUES('"+(double.Parse(lblNeto.Text) - double.Parse(tbpago.Text)).ToString()+"','"+tbcodigo.Text+"')");
            }
            v.Ejecutar("Insert into encabezadoticket values('" + lblfolio.Text + "','" + lblNeto.Text + "','" + tbpago.Text + "','" + lblcambio2.Text + "','" + lblFecha.Text + "','" + lblHora.Text + "','" + tbcodigo.Text + "','" + ingreso + "')");
            for (int n = 0; n < lbcodigo.Items.Count; n++)
                v.Ejecutar("Insert into contenidoticket values('" + miclase.FolioSiguiente("IdContTick", "contenidoticket").ToString() + "','" + lbcantidad.Items[n].ToString() + "','" + lbtotal.Items[n].ToString() + "','" + lbcodigo.Items[n].ToString() + "','" + lblfolio.Text + "')");
            ImprimirTicket();
            lbcodigo.Items.Clear();
            lbdescripcion.Items.Clear();
            lbprecio.Items.Clear();
            lbtotal.Items.Clear();
            lbcantidad.Items.Clear();
            lblSubTotal.Text = "0.00";
            lblIVA.Text = "0.00";
            lblNeto.Text = "0.00";
            lblcambio1.Visible = false;
            lblcambio2.Visible = false;
            btnventa.Visible = false;
            btncredito.Visible = false;
            btnNocredito.Visible = false;
            tbpago.Clear();
            lblfolio.Text = miclase.FolioSiguiente("IdEncaTick", "encabezadoticket").ToString();
            total = 0;
            tbcodigo.Focus();
            pbfachada.Visible = true;
        }
        private void ImprimirTicket()
    {
        miclase c = new miclase();
        DataTable t = c.Desplegar("SELECT NombUsua from usuarios where IdUsu='" +ingreso+ "'");
            ClsTicket ticket = new ClsTicket
            {
                HeaderImage = Image.FromFile("PyMeSoftJuan_Punto_de_Venta.png"), 
                FontName = "Lucida Console",
                FontSize = 10,
                MaxChar = 35,
                MaxCharDescription = 20
            };
            // Agregar líneas al encabezado
            ticket.AddHeaderLine("Punto de Venta Pequeñas y Medianas Empresas");
            ticket.AddHeaderLine("Miguel Aleman #123");
            ticket.AddHeaderLine("Tel: 6734532934");
            ticket.AddHeaderLine("Fecha: " + DateTime.Now.ToString("dd/MM/yyyy"));
            ticket.AddHeaderLine("Hora: " + DateTime.Now.ToString("HH:mm"));
            ticket.AddHeaderLine(new string('=', 35)); // Línea divisoria
            ticket.AddHeaderLine("Ticket: " + lblfolio.Text);
            ticket.AddHeaderLine("Atendido por: " + t.Rows[0]["NombUsua"].ToString());
            ticket.AddHeaderLine(new string('=', 35)); // Línea divisoria
            ticket.AddHeaderLine("Cliente: " + cbCliente.Text);
            ticket.AddHeaderLine(new string('=', 35)); // Línea divisoria
            // Agregar artículos
            for (int n = 0; n < lbcodigo.Items.Count; n++)
            ticket.AddItem(lbcantidad.Items[n].ToString(), lbdescripcion.Items[n].ToString(),"$"+lbtotal.Items[n].ToString());
            // Agregar totales
            if(checkbIVA.Checked==true)
            {
            ticket.AddTotal("Subtotal: ","$"+lblSubTotal.Text);
            ticket.AddTotal("IVA: ", "$"+lblIVA.Text);
            }
            ticket.AddTotal("Total: ", "$"+lblNeto.Text);
            if (btncredito.Visible == true)
            {
                ticket.AddTotal("Abono: ", "$" + tbpago.Text);
                ticket.AddTotal("Deuda: ", "$" + (double.Parse(lblNeto.Text) - double.Parse(tbpago.Text)));
            }
            else
            {
                ticket.AddTotal("Pago: ", "$" + tbpago.Text);
                ticket.AddTotal("Cambio: ", "$" + lblcambio2.Text);
            }
            ticket.AddFooterLine(new string('=', 35)); // Línea divisoria
            ticket.AddFooterLine("¡Gracias por su compra!");
            if(tbcodigo.Text=="1")
                ticket.AddFooterLine("Conviertase en cliente para pagar a credito");
            ticket.AddFooterLine("Visítanos nuevamente.");

            // Imprimir ticket
            string impresora = "Microsoft Print to PDF"; 
            if (ticket.PrinterExists(impresora))
            {
                ticket.PrintTicket(impresora);
                MessageBox.Show("Ticket enviado a la impresora.");
            }
            else
            {
                MessageBox.Show("Impresora no encontrada.");
            }
    }
        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void lblcambio2_Click(object sender, EventArgs e)
        {

        }

    }
}
