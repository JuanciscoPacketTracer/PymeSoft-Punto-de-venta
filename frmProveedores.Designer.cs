using System;
using System.Drawing;
using System.Windows.Forms;
using PymeSoft.UI;
using PymeSoft.UI.Controls;

namespace PymeSoft
{
    partial class frmProveedores
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.SuspendLayout();

            this.ClientSize = new Size(1120, 700);
            this.MinimumSize = new Size(1040, 660);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new SizeF(96F, 96F);

            this.root = new TableLayoutPanel();
            this.root.Dock = DockStyle.Fill;
            this.root.BackColor = Color.Transparent;
            this.root.ColumnCount = 2;
            this.root.RowCount = 1;
            this.root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 382F));
            this.root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.root.Padding = new Padding(0);

            this.cardFormulario = new UiCard();
            this.cardFormulario.Dock = DockStyle.Fill;
            this.cardFormulario.Padding = new Padding(22);
            this.cardFormulario.Margin = new Padding(0, 0, 16, 0);

            this.formLayout = new TableLayoutPanel();
            this.formLayout.Dock = DockStyle.Fill;
            this.formLayout.BackColor = Color.Transparent;
            this.formLayout.ColumnCount = 1;
            this.formLayout.RowCount = 20;
            this.formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 12F));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles[11] = new RowStyle(SizeType.Absolute, 8F);
            this.formLayout.RowStyles[14] = new RowStyle(SizeType.Absolute, 8F);
            this.formLayout.RowStyles[17] = new RowStyle(SizeType.Absolute, 24F);
            this.formLayout.RowStyles[18] = new RowStyle(SizeType.Percent, 100F);
            this.formLayout.RowStyles[19] = new RowStyle(SizeType.Absolute, 92F);

            this.lblFormTitulo = Ui.Seccion("Datos del proveedor");
            this.lblFormTitulo.Margin = new Padding(0);
            this.lblFormSub = Ui.Subtitulo("Completa la información para guardar el registro.");
            this.lblFormSub.Margin = new Padding(0, 4, 0, 0);

            this.txtrfc = this.CrearCampo("RFC");
            this.txtnombre = this.CrearCampo("Nombre completo");
            this.txtdireccion = this.CrearCampo("Dirección");
            this.txttelefono = this.CrearCampo("Teléfono");
            this.txtemail = this.CrearCampo("Correo electrónico");
            this.txtrfc.TabIndex = 0;
            this.txtnombre.TabIndex = 1;
            this.txtdireccion.TabIndex = 2;
            this.txttelefono.TabIndex = 3;
            this.txtemail.TabIndex = 4;
            this.txtrfc.Inner.CharacterCasing = CharacterCasing.Upper;

            this.lblError = new Label();
            this.lblError.AutoSize = false;
            this.lblError.Dock = DockStyle.Fill;
            this.lblError.Font = Theme.Pequena;
            this.lblError.ForeColor = Theme.PeligroTexto;
            this.lblError.BackColor = Color.Transparent;
            this.lblError.Margin = new Padding(0, 2, 0, 0);
            this.lblError.TextAlign = ContentAlignment.MiddleLeft;
            this.lblError.Visible = false;

            this.acciones = new TableLayoutPanel();
            this.acciones.Dock = DockStyle.Fill;
            this.acciones.BackColor = Color.Transparent;
            this.acciones.ColumnCount = 3;
            this.acciones.RowCount = 2;
            this.acciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            this.acciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            this.acciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            this.acciones.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.acciones.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            this.btnNuevo = this.CrearBoton("Nuevo", UiButtonKind.Accent, Icons.Agregar, 5);
            this.btnGuardar = this.CrearBoton("Guardar", UiButtonKind.Primary, Icons.Guardar, 6);
            this.btnCancelar = this.CrearBoton("Cancelar", UiButtonKind.Outline, Icons.Cancelar, 7);
            this.btnEditar = this.CrearBoton("Editar", UiButtonKind.Outline, Icons.Editar, 8);
            this.btnEliminar = this.CrearBoton("Eliminar", UiButtonKind.Danger, Icons.Eliminar, 9);

            this.acciones.Controls.Add(this.btnNuevo, 0, 0);
            this.acciones.Controls.Add(this.btnGuardar, 1, 0);
            this.acciones.Controls.Add(this.btnCancelar, 2, 0);
            this.acciones.Controls.Add(this.btnEditar, 0, 1);
            this.acciones.Controls.Add(this.btnEliminar, 1, 1);

            this.formLayout.Controls.Add(this.lblFormTitulo, 0, 0);
            this.formLayout.Controls.Add(this.lblFormSub, 0, 1);
            this.AgregarCampo(this.formLayout, "RFC", this.txtrfc, 3, 4);
            this.AgregarCampo(this.formLayout, "Nombre completo", this.txtnombre, 6, 7);
            this.AgregarCampo(this.formLayout, "Dirección", this.txtdireccion, 9, 10);
            this.AgregarCampo(this.formLayout, "Teléfono", this.txttelefono, 12, 13);
            this.formLayout.Controls.Add(this.CrearEtiqueta("Correo electrónico"), 0, 15);
            this.txtemail.Margin = new Padding(0, 0, 0, 8);
            this.formLayout.Controls.Add(this.txtemail, 0, 16);
            this.formLayout.Controls.Add(this.lblError, 0, 17);
            this.formLayout.Controls.Add(this.acciones, 0, 19);

            this.cardFormulario.Controls.Add(this.formLayout);

            this.cardGrid = new UiCard();
            this.cardGrid.Dock = DockStyle.Fill;
            this.cardGrid.Padding = new Padding(18);

            this.gridLayout = new TableLayoutPanel();
            this.gridLayout.Dock = DockStyle.Fill;
            this.gridLayout.BackColor = Color.Transparent;
            this.gridLayout.ColumnCount = 1;
            this.gridLayout.RowCount = 2;
            this.gridLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.gridLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            this.gridLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            this.gridHeader = new TableLayoutPanel();
            this.gridHeader.Dock = DockStyle.Fill;
            this.gridHeader.BackColor = Color.Transparent;
            this.gridHeader.ColumnCount = 2;
            this.gridHeader.RowCount = 1;
            this.gridHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.gridHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250F));

            this.lblGridTitulo = new Label();
            this.lblGridTitulo.Dock = DockStyle.Fill;
            this.lblGridTitulo.Font = Theme.Seccion;
            this.lblGridTitulo.ForeColor = Theme.Texto;
            this.lblGridTitulo.BackColor = Color.Transparent;
            this.lblGridTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblGridTitulo.Text = "Proveedores registrados";

            this.txtbuscar = new UiTextBox();
            this.txtbuscar.Dock = DockStyle.Fill;
            this.txtbuscar.Margin = new Padding(0, 2, 0, 4);
            this.txtbuscar.PlaceholderText = "Buscar proveedor...";
            this.txtbuscar.IconGlyph = Icons.Buscar;
            this.txtbuscar.TabIndex = 0;
            this.txtbuscar.TextChanged += new EventHandler(this.txtbuscar_TextChanged);

            this.gridHeader.Controls.Add(this.lblGridTitulo, 0, 0);
            this.gridHeader.Controls.Add(this.txtbuscar, 1, 0);

            this.dgproveedores = new DataGridView();
            this.dgproveedores.Dock = DockStyle.Fill;
            this.dgproveedores.Margin = new Padding(0, 10, 0, 0);
            this.dgproveedores.TabIndex = 1;
            this.dgproveedores.SelectionChanged += new EventHandler(this.dgproveedores_SelectionChanged);

            this.gridLayout.Controls.Add(this.gridHeader, 0, 0);
            this.gridLayout.Controls.Add(this.dgproveedores, 0, 1);
            this.cardGrid.Controls.Add(this.gridLayout);

            this.root.Controls.Add(this.cardFormulario, 0, 0);
            this.root.Controls.Add(this.cardGrid, 1, 0);
            this.Content.Controls.Add(this.root);

            this.txtrfc.KeyPress += new KeyPressEventHandler(this.txtrfc_KeyPress);
            this.txtnombre.KeyPress += new KeyPressEventHandler(this.txtnombre_KeyPress);
            this.txtdireccion.KeyPress += new KeyPressEventHandler(this.txtdireccion_KeyPress);
            this.txttelefono.KeyPress += new KeyPressEventHandler(this.txttelefono_KeyPress);
            this.txtemail.KeyPress += new KeyPressEventHandler(this.txtemail_KeyPress);
            this.btnNuevo.Click += new EventHandler(this.btnNuevo_Click);
            this.btnGuardar.Click += new EventHandler(this.btnGuardar_Click);
            this.btnCancelar.Click += new EventHandler(this.btnCancelar_Click);
            this.btnEditar.Click += new EventHandler(this.btnEditar_Click);
            this.btnEliminar.Click += new EventHandler(this.btnEliminar_Click);
            this.Load += new EventHandler(this.frmProveedores_Load);
            this.FormClosing += new FormClosingEventHandler(this.frmProveedores_FormClosing);

            this.ResumeLayout(false);
        }

        private Label CrearEtiqueta(string texto)
        {
            Label etiqueta = Ui.Etiqueta(texto);
            etiqueta.Margin = new Padding(0, 0, 0, 4);
            return etiqueta;
        }

        private void AgregarCampo(TableLayoutPanel layout, string etiqueta, Control campo, int filaEtiqueta, int filaCampo)
        {
            layout.Controls.Add(this.CrearEtiqueta(etiqueta), 0, filaEtiqueta);
            campo.Dock = DockStyle.Fill;
            campo.Margin = new Padding(0, 0, 0, 8);
            layout.Controls.Add(campo, 0, filaCampo);
        }

        private UiTextBox CrearCampo(string placeholder)
        {
            UiTextBox campo = new UiTextBox();
            campo.PlaceholderText = placeholder;
            campo.Dock = DockStyle.Fill;
            return campo;
        }

        private UiButton CrearBoton(string texto, UiButtonKind kind, string icono, int tabIndex)
        {
            UiButton boton = new UiButton();
            boton.Text = texto;
            boton.Kind = kind;
            boton.IconGlyph = icono;
            boton.Dock = DockStyle.Fill;
            boton.Margin = new Padding(3);
            boton.TabIndex = tabIndex;
            return boton;
        }

        private TableLayoutPanel root;
        private TableLayoutPanel formLayout;
        private TableLayoutPanel gridLayout;
        private TableLayoutPanel gridHeader;
        private TableLayoutPanel acciones;
        private UiCard cardFormulario;
        private UiCard cardGrid;
        private Label lblFormTitulo;
        private Label lblFormSub;
        private Label lblError;
        private Label lblGridTitulo;
        private UiTextBox txtrfc;
        private UiTextBox txtnombre;
        private UiTextBox txtdireccion;
        private UiTextBox txttelefono;
        private UiTextBox txtemail;
        private UiTextBox txtbuscar;
        private DataGridView dgproveedores;
        private UiButton btnNuevo;
        private UiButton btnGuardar;
        private UiButton btnCancelar;
        private UiButton btnEditar;
        private UiButton btnEliminar;
    }
}
