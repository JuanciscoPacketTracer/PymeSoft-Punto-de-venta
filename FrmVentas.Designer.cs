namespace PymeSoftJuan
{
    partial class frmVentas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gbcliente = new System.Windows.Forms.GroupBox();
            this.cbCliente = new System.Windows.Forms.ComboBox();
            this.lblHora = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblfolio = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.tbtelefono = new System.Windows.Forms.TextBox();
            this.tbcodigo = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.gbventa = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbtotal = new System.Windows.Forms.ListBox();
            this.lbprecio = new System.Windows.Forms.ListBox();
            this.lbdescripcion = new System.Windows.Forms.ListBox();
            this.lbcantidad = new System.Windows.Forms.ListBox();
            this.lbcodigo = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbcodproducto = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.tbcantidad = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.tbprecio = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.tbdescripcion = new System.Windows.Forms.TextBox();
            this.btnsalir = new System.Windows.Forms.Button();
            this.gbresultado = new System.Windows.Forms.GroupBox();
            this.btnNocredito = new System.Windows.Forms.Button();
            this.btncredito = new System.Windows.Forms.Button();
            this.lblcambio2 = new System.Windows.Forms.Label();
            this.lblcambio1 = new System.Windows.Forms.Label();
            this.btnventa = new System.Windows.Forms.Button();
            this.checkbIVA = new System.Windows.Forms.CheckBox();
            this.tbpago = new System.Windows.Forms.TextBox();
            this.lblNeto = new System.Windows.Forms.Label();
            this.lblIVA = new System.Windows.Forms.Label();
            this.lblSubTotal = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.Subtotal = new System.Windows.Forms.Label();
            this.pbfachada = new System.Windows.Forms.PictureBox();
            this.label18 = new System.Windows.Forms.Label();
            this.cbmenudeo = new System.Windows.Forms.CheckBox();
            this.gbcliente.SuspendLayout();
            this.gbventa.SuspendLayout();
            this.gbresultado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbfachada)).BeginInit();
            this.SuspendLayout();
            // 
            // gbcliente
            // 
            this.gbcliente.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.gbcliente.Controls.Add(this.cbCliente);
            this.gbcliente.Controls.Add(this.lblHora);
            this.gbcliente.Controls.Add(this.lblFecha);
            this.gbcliente.Controls.Add(this.lblfolio);
            this.gbcliente.Controls.Add(this.label17);
            this.gbcliente.Controls.Add(this.label16);
            this.gbcliente.Controls.Add(this.label15);
            this.gbcliente.Controls.Add(this.tbtelefono);
            this.gbcliente.Controls.Add(this.tbcodigo);
            this.gbcliente.Controls.Add(this.label3);
            this.gbcliente.Controls.Add(this.label1);
            this.gbcliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbcliente.Location = new System.Drawing.Point(1, 2);
            this.gbcliente.Name = "gbcliente";
            this.gbcliente.Size = new System.Drawing.Size(770, 79);
            this.gbcliente.TabIndex = 0;
            this.gbcliente.TabStop = false;
            this.gbcliente.Text = "Cliente";
            // 
            // cbCliente
            // 
            this.cbCliente.FormattingEnabled = true;
            this.cbCliente.Location = new System.Drawing.Point(6, 25);
            this.cbCliente.Name = "cbCliente";
            this.cbCliente.Size = new System.Drawing.Size(357, 32);
            this.cbCliente.TabIndex = 12;
            this.cbCliente.SelectedIndexChanged += new System.EventHandler(this.cbCliente_SelectedIndexChanged);
            // 
            // lblHora
            // 
            this.lblHora.AutoSize = true;
            this.lblHora.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblHora.Location = new System.Drawing.Point(640, 52);
            this.lblHora.Name = "lblHora";
            this.lblHora.Size = new System.Drawing.Size(21, 24);
            this.lblHora.TabIndex = 11;
            this.lblHora.Text = "0";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblFecha.Location = new System.Drawing.Point(640, 28);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(21, 24);
            this.lblFecha.TabIndex = 10;
            this.lblFecha.Text = "0";
            // 
            // lblfolio
            // 
            this.lblfolio.AutoSize = true;
            this.lblfolio.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblfolio.Location = new System.Drawing.Point(640, 1);
            this.lblfolio.Name = "lblfolio";
            this.lblfolio.Size = new System.Drawing.Size(21, 24);
            this.lblfolio.TabIndex = 9;
            this.lblfolio.Text = "0";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(578, 51);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(56, 20);
            this.label17.TabIndex = 8;
            this.label17.Text = "Hora:";
            this.label17.Click += new System.EventHandler(this.label17_Click);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(572, 31);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(66, 20);
            this.label16.TabIndex = 7;
            this.label16.Text = "Fecha:";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(578, 3);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(56, 20);
            this.label15.TabIndex = 6;
            this.label15.Text = "Folio:";
            // 
            // tbtelefono
            // 
            this.tbtelefono.Enabled = false;
            this.tbtelefono.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbtelefono.Location = new System.Drawing.Point(417, 27);
            this.tbtelefono.Name = "tbtelefono";
            this.tbtelefono.Size = new System.Drawing.Size(155, 31);
            this.tbtelefono.TabIndex = 5;
            // 
            // tbcodigo
            // 
            this.tbcodigo.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbcodigo.Location = new System.Drawing.Point(369, 26);
            this.tbcodigo.Name = "tbcodigo";
            this.tbcodigo.Size = new System.Drawing.Size(42, 31);
            this.tbcodigo.TabIndex = 3;
            this.tbcodigo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbcodigo_KeyPress);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(413, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(93, 24);
            this.label3.TabIndex = 2;
            this.label3.Text = "Teléfono";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(369, 1);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(27, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "Id";
            // 
            // gbventa
            // 
            this.gbventa.Controls.Add(this.label8);
            this.gbventa.Controls.Add(this.label7);
            this.gbventa.Controls.Add(this.label6);
            this.gbventa.Controls.Add(this.label5);
            this.gbventa.Controls.Add(this.label4);
            this.gbventa.Controls.Add(this.lbtotal);
            this.gbventa.Controls.Add(this.lbprecio);
            this.gbventa.Controls.Add(this.lbdescripcion);
            this.gbventa.Controls.Add(this.lbcantidad);
            this.gbventa.Controls.Add(this.lbcodigo);
            this.gbventa.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbventa.Location = new System.Drawing.Point(1, 87);
            this.gbventa.Name = "gbventa";
            this.gbventa.Size = new System.Drawing.Size(759, 288);
            this.gbventa.TabIndex = 1;
            this.gbventa.TabStop = false;
            this.gbventa.Text = "Venta";
            this.gbventa.Enter += new System.EventHandler(this.gbventa_Enter);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(640, 25);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(56, 24);
            this.label8.TabIndex = 10;
            this.label8.Text = "Total";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(538, 25);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(70, 24);
            this.label7.TabIndex = 9;
            this.label7.Text = "Precio";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(109, 25);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(121, 24);
            this.label6.TabIndex = 8;
            this.label6.Text = "Descripción";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(440, 25);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(92, 24);
            this.label5.TabIndex = 7;
            this.label5.Text = "Cantidad";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(8, 25);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 24);
            this.label4.TabIndex = 6;
            this.label4.Text = "Código";
            // 
            // lbtotal
            // 
            this.lbtotal.FormatString = "C2";
            this.lbtotal.FormattingEnabled = true;
            this.lbtotal.ItemHeight = 24;
            this.lbtotal.Location = new System.Drawing.Point(644, 56);
            this.lbtotal.Name = "lbtotal";
            this.lbtotal.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbtotal.Size = new System.Drawing.Size(109, 220);
            this.lbtotal.TabIndex = 4;
            // 
            // lbprecio
            // 
            this.lbprecio.FormatString = "C2";
            this.lbprecio.FormattingEnabled = true;
            this.lbprecio.ItemHeight = 24;
            this.lbprecio.Location = new System.Drawing.Point(539, 56);
            this.lbprecio.Name = "lbprecio";
            this.lbprecio.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbprecio.Size = new System.Drawing.Size(99, 220);
            this.lbprecio.TabIndex = 3;
            // 
            // lbdescripcion
            // 
            this.lbdescripcion.FormattingEnabled = true;
            this.lbdescripcion.ItemHeight = 24;
            this.lbdescripcion.Location = new System.Drawing.Point(113, 56);
            this.lbdescripcion.Name = "lbdescripcion";
            this.lbdescripcion.Size = new System.Drawing.Size(325, 220);
            this.lbdescripcion.TabIndex = 2;
            // 
            // lbcantidad
            // 
            this.lbcantidad.FormatString = "N0";
            this.lbcantidad.FormattingEnabled = true;
            this.lbcantidad.ItemHeight = 24;
            this.lbcantidad.Location = new System.Drawing.Point(444, 56);
            this.lbcantidad.Name = "lbcantidad";
            this.lbcantidad.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbcantidad.Size = new System.Drawing.Size(87, 220);
            this.lbcantidad.TabIndex = 1;
            // 
            // lbcodigo
            // 
            this.lbcodigo.FormattingEnabled = true;
            this.lbcodigo.ItemHeight = 24;
            this.lbcodigo.Location = new System.Drawing.Point(6, 56);
            this.lbcodigo.Name = "lbcodigo";
            this.lbcodigo.Size = new System.Drawing.Size(101, 220);
            this.lbcodigo.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 378);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 24);
            this.label2.TabIndex = 6;
            this.label2.Text = "Código";
            // 
            // tbcodproducto
            // 
            this.tbcodproducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbcodproducto.Location = new System.Drawing.Point(7, 405);
            this.tbcodproducto.Name = "tbcodproducto";
            this.tbcodproducto.Size = new System.Drawing.Size(101, 29);
            this.tbcodproducto.TabIndex = 6;
            this.tbcodproducto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbcodproducto_KeyPress);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(110, 378);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(121, 24);
            this.label9.TabIndex = 7;
            this.label9.Text = "Descripción";
            // 
            // tbcantidad
            // 
            this.tbcantidad.Enabled = false;
            this.tbcantidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbcantidad.Location = new System.Drawing.Point(445, 405);
            this.tbcantidad.Name = "tbcantidad";
            this.tbcantidad.Size = new System.Drawing.Size(86, 29);
            this.tbcantidad.TabIndex = 9;
            this.tbcantidad.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbcantidad_KeyPress);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(539, 378);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(70, 24);
            this.label10.TabIndex = 10;
            this.label10.Text = "Precio";
            // 
            // tbprecio
            // 
            this.tbprecio.Enabled = false;
            this.tbprecio.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbprecio.Location = new System.Drawing.Point(540, 405);
            this.tbprecio.Name = "tbprecio";
            this.tbprecio.Size = new System.Drawing.Size(86, 29);
            this.tbprecio.TabIndex = 11;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(441, 378);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(92, 24);
            this.label11.TabIndex = 12;
            this.label11.Text = "Cantidad";
            // 
            // tbdescripcion
            // 
            this.tbdescripcion.Enabled = false;
            this.tbdescripcion.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbdescripcion.Location = new System.Drawing.Point(114, 405);
            this.tbdescripcion.Name = "tbdescripcion";
            this.tbdescripcion.Size = new System.Drawing.Size(325, 29);
            this.tbdescripcion.TabIndex = 13;
            // 
            // btnsalir
            // 
            this.btnsalir.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsalir.Location = new System.Drawing.Point(851, 387);
            this.btnsalir.Name = "btnsalir";
            this.btnsalir.Size = new System.Drawing.Size(114, 67);
            this.btnsalir.TabIndex = 15;
            this.btnsalir.Text = "SALIR";
            this.btnsalir.UseVisualStyleBackColor = true;
            this.btnsalir.Click += new System.EventHandler(this.btnventa_Click);
            // 
            // gbresultado
            // 
            this.gbresultado.BackColor = System.Drawing.SystemColors.Info;
            this.gbresultado.Controls.Add(this.pbfachada);
            this.gbresultado.Controls.Add(this.btnNocredito);
            this.gbresultado.Controls.Add(this.btncredito);
            this.gbresultado.Controls.Add(this.lblcambio2);
            this.gbresultado.Controls.Add(this.lblcambio1);
            this.gbresultado.Controls.Add(this.btnventa);
            this.gbresultado.Controls.Add(this.checkbIVA);
            this.gbresultado.Controls.Add(this.tbpago);
            this.gbresultado.Controls.Add(this.lblNeto);
            this.gbresultado.Controls.Add(this.lblIVA);
            this.gbresultado.Controls.Add(this.lblSubTotal);
            this.gbresultado.Controls.Add(this.label21);
            this.gbresultado.Controls.Add(this.label20);
            this.gbresultado.Controls.Add(this.Subtotal);
            this.gbresultado.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbresultado.ForeColor = System.Drawing.SystemColors.GrayText;
            this.gbresultado.Location = new System.Drawing.Point(766, 2);
            this.gbresultado.Name = "gbresultado";
            this.gbresultado.Size = new System.Drawing.Size(211, 373);
            this.gbresultado.TabIndex = 16;
            this.gbresultado.TabStop = false;
            this.gbresultado.Text = "Resultado";
            // 
            // btnNocredito
            // 
            this.btnNocredito.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNocredito.Location = new System.Drawing.Point(112, 230);
            this.btnNocredito.Name = "btnNocredito";
            this.btnNocredito.Size = new System.Drawing.Size(93, 42);
            this.btnNocredito.TabIndex = 22;
            this.btnNocredito.Text = "No Credito";
            this.btnNocredito.UseVisualStyleBackColor = true;
            this.btnNocredito.Visible = false;
            this.btnNocredito.Click += new System.EventHandler(this.btnNocredito_Click);
            // 
            // btncredito
            // 
            this.btncredito.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncredito.Location = new System.Drawing.Point(7, 230);
            this.btncredito.Name = "btncredito";
            this.btncredito.Size = new System.Drawing.Size(93, 42);
            this.btncredito.TabIndex = 21;
            this.btncredito.Text = "-";
            this.btncredito.UseVisualStyleBackColor = true;
            this.btncredito.Visible = false;
            this.btncredito.Click += new System.EventHandler(this.btncredito_Click);
            // 
            // lblcambio2
            // 
            this.lblcambio2.AutoSize = true;
            this.lblcambio2.BackColor = System.Drawing.Color.Transparent;
            this.lblcambio2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcambio2.Location = new System.Drawing.Point(127, 141);
            this.lblcambio2.Name = "lblcambio2";
            this.lblcambio2.Size = new System.Drawing.Size(35, 15);
            this.lblcambio2.TabIndex = 20;
            this.lblcambio2.Text = "0.00";
            this.lblcambio2.Visible = false;
            this.lblcambio2.Click += new System.EventHandler(this.lblcambio2_Click);
            // 
            // lblcambio1
            // 
            this.lblcambio1.AutoSize = true;
            this.lblcambio1.BackColor = System.Drawing.Color.Transparent;
            this.lblcambio1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcambio1.Location = new System.Drawing.Point(24, 141);
            this.lblcambio1.Name = "lblcambio1";
            this.lblcambio1.Size = new System.Drawing.Size(87, 15);
            this.lblcambio1.TabIndex = 19;
            this.lblcambio1.Text = "Su cambio $";
            this.lblcambio1.Visible = false;
            // 
            // btnventa
            // 
            this.btnventa.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnventa.Location = new System.Drawing.Point(7, 182);
            this.btnventa.Name = "btnventa";
            this.btnventa.Size = new System.Drawing.Size(198, 33);
            this.btnventa.TabIndex = 18;
            this.btnventa.Text = "REALIZAR VENTA";
            this.btnventa.UseVisualStyleBackColor = true;
            this.btnventa.Visible = false;
            this.btnventa.Click += new System.EventHandler(this.btnventa_Click_1);
            // 
            // checkbIVA
            // 
            this.checkbIVA.AutoSize = true;
            this.checkbIVA.BackColor = System.Drawing.Color.Transparent;
            this.checkbIVA.Location = new System.Drawing.Point(6, 62);
            this.checkbIVA.Name = "checkbIVA";
            this.checkbIVA.Size = new System.Drawing.Size(108, 20);
            this.checkbIVA.TabIndex = 14;
            this.checkbIVA.Text = "Incluir IVA $";
            this.checkbIVA.UseVisualStyleBackColor = false;
            this.checkbIVA.Click += new System.EventHandler(this.checkbIVA_Click);
            // 
            // tbpago
            // 
            this.tbpago.Enabled = false;
            this.tbpago.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbpago.Location = new System.Drawing.Point(130, 107);
            this.tbpago.Name = "tbpago";
            this.tbpago.Size = new System.Drawing.Size(69, 21);
            this.tbpago.TabIndex = 13;
            this.tbpago.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbpago_KeyPress);
            // 
            // lblNeto
            // 
            this.lblNeto.AutoSize = true;
            this.lblNeto.BackColor = System.Drawing.Color.Transparent;
            this.lblNeto.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNeto.Location = new System.Drawing.Point(127, 85);
            this.lblNeto.Name = "lblNeto";
            this.lblNeto.Size = new System.Drawing.Size(35, 15);
            this.lblNeto.TabIndex = 6;
            this.lblNeto.Text = "0.00";
            // 
            // lblIVA
            // 
            this.lblIVA.AutoSize = true;
            this.lblIVA.BackColor = System.Drawing.Color.Transparent;
            this.lblIVA.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIVA.Location = new System.Drawing.Point(127, 64);
            this.lblIVA.Name = "lblIVA";
            this.lblIVA.Size = new System.Drawing.Size(35, 15);
            this.lblIVA.TabIndex = 5;
            this.lblIVA.Text = "0.00";
            // 
            // lblSubTotal
            // 
            this.lblSubTotal.AutoSize = true;
            this.lblSubTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblSubTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubTotal.Location = new System.Drawing.Point(127, 34);
            this.lblSubTotal.Name = "lblSubTotal";
            this.lblSubTotal.Size = new System.Drawing.Size(35, 15);
            this.lblSubTotal.TabIndex = 4;
            this.lblSubTotal.Text = "0.00";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.BackColor = System.Drawing.Color.Transparent;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(39, 110);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(72, 15);
            this.label21.TabIndex = 3;
            this.label21.Text = "Su pago $";
            this.label21.Click += new System.EventHandler(this.label21_Click);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.BackColor = System.Drawing.Color.Transparent;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(10, 85);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(102, 15);
            this.label20.TabIndex = 2;
            this.label20.Text = "Neto a pagar $";
            // 
            // Subtotal
            // 
            this.Subtotal.AutoSize = true;
            this.Subtotal.BackColor = System.Drawing.Color.Transparent;
            this.Subtotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Subtotal.Location = new System.Drawing.Point(40, 32);
            this.Subtotal.Name = "Subtotal";
            this.Subtotal.Size = new System.Drawing.Size(72, 15);
            this.Subtotal.TabIndex = 0;
            this.Subtotal.Text = "Subtotal $";
            // 
            // pbfachada
            // 
            this.pbfachada.BackColor = System.Drawing.Color.Transparent;
            this.pbfachada.BackgroundImage = global::PymeSoftJuan.Properties.Resources.descarga1;
            this.pbfachada.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pbfachada.Location = new System.Drawing.Point(0, 1);
            this.pbfachada.Name = "pbfachada";
            this.pbfachada.Size = new System.Drawing.Size(211, 1);
            this.pbfachada.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pbfachada.TabIndex = 23;
            this.pbfachada.TabStop = false;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.Coral;
            this.label18.Location = new System.Drawing.Point(4, 438);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(182, 16);
            this.label18.TabIndex = 17;
            this.label18.Text = "ESC = REALIZAR VENTA";
            // 
            // cbmenudeo
            // 
            this.cbmenudeo.AutoSize = true;
            this.cbmenudeo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbmenudeo.Location = new System.Drawing.Point(632, 405);
            this.cbmenudeo.Name = "cbmenudeo";
            this.cbmenudeo.Size = new System.Drawing.Size(177, 28);
            this.cbmenudeo.TabIndex = 15;
            this.cbmenudeo.Text = "Modo menudeo";
            this.cbmenudeo.UseVisualStyleBackColor = true;
            this.cbmenudeo.MouseClick += new System.Windows.Forms.MouseEventHandler(this.cbmenudeo_MouseClick);
            // 
            // frmVentas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(977, 461);
            this.Controls.Add(this.cbmenudeo);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.gbresultado);
            this.Controls.Add(this.btnsalir);
            this.Controls.Add(this.tbdescripcion);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.tbprecio);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.tbcantidad);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.tbcodproducto);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.gbventa);
            this.Controls.Add(this.gbcliente);
            this.Name = "frmVentas";
            this.Text = "VENTAS";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmVentas_FormClosing);
            this.Load += new System.EventHandler(this.frmVentas_Load);
            this.Leave += new System.EventHandler(this.frmVentas_Leave);
            this.gbcliente.ResumeLayout(false);
            this.gbcliente.PerformLayout();
            this.gbventa.ResumeLayout(false);
            this.gbventa.PerformLayout();
            this.gbresultado.ResumeLayout(false);
            this.gbresultado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbfachada)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbcliente;
        private System.Windows.Forms.GroupBox gbventa;
        private System.Windows.Forms.ListBox lbtotal;
        private System.Windows.Forms.ListBox lbprecio;
        private System.Windows.Forms.ListBox lbdescripcion;
        private System.Windows.Forms.ListBox lbcantidad;
        private System.Windows.Forms.ListBox lbcodigo;
        private System.Windows.Forms.TextBox tbtelefono;
        private System.Windows.Forms.TextBox tbcodigo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbcodproducto;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox tbcantidad;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox tbprecio;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblHora;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblfolio;
        private System.Windows.Forms.ComboBox cbCliente;
        private System.Windows.Forms.TextBox tbdescripcion;
        private System.Windows.Forms.Button btnsalir;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.GroupBox gbresultado;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label Subtotal;
        private System.Windows.Forms.CheckBox checkbIVA;
        private System.Windows.Forms.TextBox tbpago;
        private System.Windows.Forms.Label lblNeto;
        private System.Windows.Forms.Label lblIVA;
        private System.Windows.Forms.Label lblSubTotal;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.CheckBox cbmenudeo;
        private System.Windows.Forms.Button btnventa;
        private System.Windows.Forms.Label lblcambio2;
        private System.Windows.Forms.Label lblcambio1;
        private System.Windows.Forms.Button btnNocredito;
        private System.Windows.Forms.Button btncredito;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.PictureBox pbfachada;
    }
}