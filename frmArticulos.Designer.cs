namespace PymeSoftJuan
{
    partial class frmArticulos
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
            this.dgarticulos = new System.Windows.Forms.DataGridView();
            this.btnsalir = new System.Windows.Forms.Button();
            this.btneliminar = new System.Windows.Forms.Button();
            this.btnmodificar = new System.Windows.Forms.Button();
            this.btnguardar = new System.Windows.Forms.Button();
            this.txtcodigo = new System.Windows.Forms.TextBox();
            this.lblcodigo = new System.Windows.Forms.Label();
            this.txtpcompra = new System.Windows.Forms.TextBox();
            this.lblcodproveedor = new System.Windows.Forms.Label();
            this.txtpventa = new System.Windows.Forms.TextBox();
            this.lblpcompra = new System.Windows.Forms.Label();
            this.lblpventa = new System.Windows.Forms.Label();
            this.txtmaximo = new System.Windows.Forms.TextBox();
            this.lblexistencia = new System.Windows.Forms.Label();
            this.txtminimo = new System.Windows.Forms.TextBox();
            this.lblmaximo = new System.Windows.Forms.Label();
            this.txtexistencia = new System.Windows.Forms.TextBox();
            this.lblminimo = new System.Windows.Forms.Label();
            this.txtdescripcion = new System.Windows.Forms.TextBox();
            this.lbldescripcion = new System.Windows.Forms.Label();
            this.cbproveedor = new System.Windows.Forms.ComboBox();
            this.GBBusqueda = new System.Windows.Forms.GroupBox();
            this.cbordenar = new System.Windows.Forms.ComboBox();
            this.cbsort = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgarticulos)).BeginInit();
            this.GBBusqueda.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgarticulos
            // 
            this.dgarticulos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgarticulos.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgarticulos.Location = new System.Drawing.Point(11, 181);
            this.dgarticulos.Name = "dgarticulos";
            this.dgarticulos.Size = new System.Drawing.Size(898, 327);
            this.dgarticulos.TabIndex = 21;
            this.dgarticulos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgarticulos_CellClick);
            // 
            // btnsalir
            // 
            this.btnsalir.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsalir.Location = new System.Drawing.Point(789, 514);
            this.btnsalir.Name = "btnsalir";
            this.btnsalir.Size = new System.Drawing.Size(120, 66);
            this.btnsalir.TabIndex = 20;
            this.btnsalir.Text = "Salir";
            this.btnsalir.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnsalir.UseVisualStyleBackColor = true;
            this.btnsalir.Click += new System.EventHandler(this.btnsalir_Click);
            // 
            // btneliminar
            // 
            this.btneliminar.Enabled = false;
            this.btneliminar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btneliminar.Location = new System.Drawing.Point(339, 514);
            this.btneliminar.Name = "btneliminar";
            this.btneliminar.Size = new System.Drawing.Size(120, 66);
            this.btneliminar.TabIndex = 19;
            this.btneliminar.Text = "Eliminar";
            this.btneliminar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btneliminar.UseVisualStyleBackColor = true;
            this.btneliminar.Click += new System.EventHandler(this.btneliminar_Click);
            // 
            // btnmodificar
            // 
            this.btnmodificar.Enabled = false;
            this.btnmodificar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnmodificar.Location = new System.Drawing.Point(203, 514);
            this.btnmodificar.Name = "btnmodificar";
            this.btnmodificar.Size = new System.Drawing.Size(120, 66);
            this.btnmodificar.TabIndex = 18;
            this.btnmodificar.Text = "Modificar";
            this.btnmodificar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnmodificar.UseVisualStyleBackColor = true;
            this.btnmodificar.Click += new System.EventHandler(this.btnmodificar_Click);
            // 
            // btnguardar
            // 
            this.btnguardar.Enabled = false;
            this.btnguardar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnguardar.Location = new System.Drawing.Point(11, 514);
            this.btnguardar.Name = "btnguardar";
            this.btnguardar.Size = new System.Drawing.Size(120, 66);
            this.btnguardar.TabIndex = 17;
            this.btnguardar.Text = "Guardar";
            this.btnguardar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnguardar.UseVisualStyleBackColor = true;
            this.btnguardar.Click += new System.EventHandler(this.btnguardar_Click);
            // 
            // txtcodigo
            // 
            this.txtcodigo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcodigo.Location = new System.Drawing.Point(227, 12);
            this.txtcodigo.Name = "txtcodigo";
            this.txtcodigo.Size = new System.Drawing.Size(145, 26);
            this.txtcodigo.TabIndex = 0;
            this.txtcodigo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtcodigo_KeyPress);
            // 
            // lblcodigo
            // 
            this.lblcodigo.AutoSize = true;
            this.lblcodigo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcodigo.Location = new System.Drawing.Point(8, 9);
            this.lblcodigo.Name = "lblcodigo";
            this.lblcodigo.Size = new System.Drawing.Size(174, 20);
            this.lblcodigo.TabIndex = 22;
            this.lblcodigo.Text = "CODIGO ARTICULO";
            this.lblcodigo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtpcompra
            // 
            this.txtpcompra.Enabled = false;
            this.txtpcompra.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtpcompra.Location = new System.Drawing.Point(582, 40);
            this.txtpcompra.Name = "txtpcompra";
            this.txtpcompra.Size = new System.Drawing.Size(84, 26);
            this.txtpcompra.TabIndex = 25;
            this.txtpcompra.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtpcompra_KeyPress);
            // 
            // lblcodproveedor
            // 
            this.lblcodproveedor.AutoSize = true;
            this.lblcodproveedor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcodproveedor.Location = new System.Drawing.Point(7, 120);
            this.lblcodproveedor.Name = "lblcodproveedor";
            this.lblcodproveedor.Size = new System.Drawing.Size(121, 20);
            this.lblcodproveedor.TabIndex = 24;
            this.lblcodproveedor.Text = "PROVEEDOR";
            this.lblcodproveedor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtpventa
            // 
            this.txtpventa.Enabled = false;
            this.txtpventa.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtpventa.Location = new System.Drawing.Point(582, 4);
            this.txtpventa.Name = "txtpventa";
            this.txtpventa.Size = new System.Drawing.Size(84, 26);
            this.txtpventa.TabIndex = 29;
            this.txtpventa.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtpventa_KeyPress);
            // 
            // lblpcompra
            // 
            this.lblpcompra.AutoSize = true;
            this.lblpcompra.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblpcompra.Location = new System.Drawing.Point(391, 41);
            this.lblpcompra.Name = "lblpcompra";
            this.lblpcompra.Size = new System.Drawing.Size(186, 20);
            this.lblpcompra.TabIndex = 28;
            this.lblpcompra.Text = "PRECIO DE COMPRA";
            this.lblpcompra.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblpventa
            // 
            this.lblpventa.AutoSize = true;
            this.lblpventa.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblpventa.Location = new System.Drawing.Point(391, 5);
            this.lblpventa.Name = "lblpventa";
            this.lblpventa.Size = new System.Drawing.Size(169, 20);
            this.lblpventa.TabIndex = 26;
            this.lblpventa.Text = "PRECIO DE VENTA";
            this.lblpventa.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtmaximo
            // 
            this.txtmaximo.Enabled = false;
            this.txtmaximo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtmaximo.Location = new System.Drawing.Point(582, 149);
            this.txtmaximo.Name = "txtmaximo";
            this.txtmaximo.Size = new System.Drawing.Size(84, 26);
            this.txtmaximo.TabIndex = 35;
            this.txtmaximo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtmaximo_KeyPress);
            // 
            // lblexistencia
            // 
            this.lblexistencia.AutoSize = true;
            this.lblexistencia.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblexistencia.Location = new System.Drawing.Point(391, 80);
            this.lblexistencia.Name = "lblexistencia";
            this.lblexistencia.Size = new System.Drawing.Size(115, 20);
            this.lblexistencia.TabIndex = 34;
            this.lblexistencia.Text = "EXISTENCIA";
            this.lblexistencia.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtminimo
            // 
            this.txtminimo.Enabled = false;
            this.txtminimo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtminimo.Location = new System.Drawing.Point(582, 114);
            this.txtminimo.Name = "txtminimo";
            this.txtminimo.Size = new System.Drawing.Size(84, 26);
            this.txtminimo.TabIndex = 33;
            this.txtminimo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtminimo_KeyPress);
            // 
            // lblmaximo
            // 
            this.lblmaximo.AutoSize = true;
            this.lblmaximo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmaximo.Location = new System.Drawing.Point(391, 149);
            this.lblmaximo.Name = "lblmaximo";
            this.lblmaximo.Size = new System.Drawing.Size(143, 20);
            this.lblmaximo.TabIndex = 32;
            this.lblmaximo.Text = "STOCK MAXIMO";
            this.lblmaximo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtexistencia
            // 
            this.txtexistencia.Enabled = false;
            this.txtexistencia.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtexistencia.Location = new System.Drawing.Point(582, 79);
            this.txtexistencia.Name = "txtexistencia";
            this.txtexistencia.Size = new System.Drawing.Size(84, 26);
            this.txtexistencia.TabIndex = 31;
            this.txtexistencia.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtexistencia_KeyPress);
            // 
            // lblminimo
            // 
            this.lblminimo.AutoSize = true;
            this.lblminimo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblminimo.Location = new System.Drawing.Point(391, 113);
            this.lblminimo.Name = "lblminimo";
            this.lblminimo.Size = new System.Drawing.Size(137, 20);
            this.lblminimo.TabIndex = 30;
            this.lblminimo.Text = "STOCK MINIMO";
            this.lblminimo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtdescripcion
            // 
            this.txtdescripcion.Enabled = false;
            this.txtdescripcion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdescripcion.Location = new System.Drawing.Point(11, 80);
            this.txtdescripcion.Name = "txtdescripcion";
            this.txtdescripcion.Size = new System.Drawing.Size(361, 26);
            this.txtdescripcion.TabIndex = 37;
            this.txtdescripcion.TextChanged += new System.EventHandler(this.txtdescripcion_TextChanged);
            this.txtdescripcion.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtdescripcion_KeyPress);
            // 
            // lbldescripcion
            // 
            this.lbldescripcion.AutoSize = true;
            this.lbldescripcion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldescripcion.Location = new System.Drawing.Point(7, 41);
            this.lbldescripcion.Name = "lbldescripcion";
            this.lbldescripcion.Size = new System.Drawing.Size(131, 20);
            this.lbldescripcion.TabIndex = 36;
            this.lbldescripcion.Text = "DESCRIPCION";
            this.lbldescripcion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbproveedor
            // 
            this.cbproveedor.Enabled = false;
            this.cbproveedor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbproveedor.FormattingEnabled = true;
            this.cbproveedor.Location = new System.Drawing.Point(11, 143);
            this.cbproveedor.Name = "cbproveedor";
            this.cbproveedor.Size = new System.Drawing.Size(361, 24);
            this.cbproveedor.TabIndex = 38;
            this.cbproveedor.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cbproveedor_KeyPress);
            // 
            // GBBusqueda
            // 
            this.GBBusqueda.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.GBBusqueda.Controls.Add(this.cbordenar);
            this.GBBusqueda.Controls.Add(this.cbsort);
            this.GBBusqueda.Controls.Add(this.label1);
            this.GBBusqueda.Location = new System.Drawing.Point(672, 12);
            this.GBBusqueda.Name = "GBBusqueda";
            this.GBBusqueda.Size = new System.Drawing.Size(237, 121);
            this.GBBusqueda.TabIndex = 39;
            this.GBBusqueda.TabStop = false;
            this.GBBusqueda.Text = "Busqueda";
            // 
            // cbordenar
            // 
            this.cbordenar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbordenar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbordenar.FormattingEnabled = true;
            this.cbordenar.Location = new System.Drawing.Point(10, 68);
            this.cbordenar.Name = "cbordenar";
            this.cbordenar.Size = new System.Drawing.Size(221, 32);
            this.cbordenar.TabIndex = 59;
            this.cbordenar.Visible = false;
            this.cbordenar.SelectedIndexChanged += new System.EventHandler(this.cbordenar_SelectedIndexChanged);
            // 
            // cbsort
            // 
            this.cbsort.AutoSize = true;
            this.cbsort.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.cbsort.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbsort.Location = new System.Drawing.Point(10, 39);
            this.cbsort.Name = "cbsort";
            this.cbsort.Size = new System.Drawing.Size(164, 28);
            this.cbsort.TabIndex = 58;
            this.cbsort.Text = "Por Proveedor";
            this.cbsort.UseVisualStyleBackColor = false;
            this.cbsort.Click += new System.EventHandler(this.cbsort_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 20);
            this.label1.TabIndex = 40;
            this.label1.Text = "Busqueda:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmArticulos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(913, 581);
            this.Controls.Add(this.GBBusqueda);
            this.Controls.Add(this.cbproveedor);
            this.Controls.Add(this.txtdescripcion);
            this.Controls.Add(this.lbldescripcion);
            this.Controls.Add(this.txtmaximo);
            this.Controls.Add(this.lblexistencia);
            this.Controls.Add(this.txtminimo);
            this.Controls.Add(this.lblmaximo);
            this.Controls.Add(this.txtexistencia);
            this.Controls.Add(this.lblminimo);
            this.Controls.Add(this.txtpventa);
            this.Controls.Add(this.lblpcompra);
            this.Controls.Add(this.lblpventa);
            this.Controls.Add(this.txtpcompra);
            this.Controls.Add(this.lblcodproveedor);
            this.Controls.Add(this.txtcodigo);
            this.Controls.Add(this.lblcodigo);
            this.Controls.Add(this.dgarticulos);
            this.Controls.Add(this.btnsalir);
            this.Controls.Add(this.btneliminar);
            this.Controls.Add(this.btnmodificar);
            this.Controls.Add(this.btnguardar);
            this.Name = "frmArticulos";
            this.Text = "Artículos";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmArticulos_FormClosing);
            this.Load += new System.EventHandler(this.frmArticulos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgarticulos)).EndInit();
            this.GBBusqueda.ResumeLayout(false);
            this.GBBusqueda.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgarticulos;
        private System.Windows.Forms.Button btnsalir;
        private System.Windows.Forms.Button btneliminar;
        private System.Windows.Forms.Button btnmodificar;
        private System.Windows.Forms.Button btnguardar;
        private System.Windows.Forms.TextBox txtcodigo;
        private System.Windows.Forms.Label lblcodigo;
        private System.Windows.Forms.TextBox txtpcompra;
        private System.Windows.Forms.Label lblcodproveedor;
        private System.Windows.Forms.TextBox txtpventa;
        private System.Windows.Forms.Label lblpcompra;
        private System.Windows.Forms.Label lblpventa;
        private System.Windows.Forms.TextBox txtmaximo;
        private System.Windows.Forms.Label lblexistencia;
        private System.Windows.Forms.TextBox txtminimo;
        private System.Windows.Forms.Label lblmaximo;
        private System.Windows.Forms.TextBox txtexistencia;
        private System.Windows.Forms.Label lblminimo;
        private System.Windows.Forms.TextBox txtdescripcion;
        private System.Windows.Forms.Label lbldescripcion;
        private System.Windows.Forms.ComboBox cbproveedor;
        private System.Windows.Forms.GroupBox GBBusqueda;
        private System.Windows.Forms.ComboBox cbordenar;
        private System.Windows.Forms.CheckBox cbsort;
        private System.Windows.Forms.Label label1;
    }
}