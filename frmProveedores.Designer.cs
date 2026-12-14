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

            this.lblFormTitulo = new Label();
            this.lblFormTitulo.AutoSize = true;
            this.lblFormTitulo.Text = "Datos del proveedor";
            this.lblFormTitulo.Font = Theme.Seccion;
            this.lblFormTitulo.ForeColor = Theme.Texto;
            this.lblFormTitulo.BackColor = Color.Transparent;
            this.lblFormTitulo.Margin = new Padding(0);
            this.lblFormSub = new Label();
            this.lblFormSub.AutoSize = true;
            this.lblFormSub.Text = "Completa la información para guardar el registro.";
            this.lblFormSub.Font = Theme.Cuerpo;
            this.lblFormSub.ForeColor = Theme.TextoSecundario;
            this.lblFormSub.BackColor = Color.Transparent;
            this.lblFormSub.Margin = new Padding(0, 4, 0, 0);

                        this.txtrfc = new UiTextBox();
            this.txtrfc.PlaceholderText = "RFC";
            this.txtrfc.Dock = DockStyle.Fill;
                        this.txtnombre = new UiTextBox();
            this.txtnombre.PlaceholderText = "Nombre completo";
            this.txtnombre.Dock = DockStyle.Fill;
                        this.txtdireccion = new UiTextBox();
            this.txtdireccion.PlaceholderText = "Dirección";
            this.txtdireccion.Dock = DockStyle.Fill;
                        this.txttelefono = new UiTextBox();
            this.txttelefono.PlaceholderText = "Teléfono";
            this.txttelefono.Dock = DockStyle.Fill;
                        this.txtemail = new UiTextBox();
            this.txtemail.PlaceholderText = "Correo electrónico";
            this.txtemail.Dock = DockStyle.Fill;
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

            this.btnNuevo = new UiButton();
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.Kind = UiButtonKind.Accent;
            this.btnNuevo.IconGlyph = Icons.Agregar;
            this.btnNuevo.Dock = DockStyle.Fill;
            this.btnNuevo.Margin = new Padding(3);
            this.btnNuevo.TabIndex = 5;
            this.btnGuardar = new UiButton();
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Kind = UiButtonKind.Primary;
            this.btnGuardar.IconGlyph = Icons.Guardar;
            this.btnGuardar.Dock = DockStyle.Fill;
            this.btnGuardar.Margin = new Padding(3);
            this.btnGuardar.TabIndex = 6;
            this.btnCancelar = new UiButton();
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Kind = UiButtonKind.Outline;
            this.btnCancelar.IconGlyph = Icons.Cancelar;
            this.btnCancelar.Dock = DockStyle.Fill;
            this.btnCancelar.Margin = new Padding(3);
            this.btnCancelar.TabIndex = 7;
            this.btnEditar = new UiButton();
            this.btnEditar.Text = "Editar";
            this.btnEditar.Kind = UiButtonKind.Outline;
            this.btnEditar.IconGlyph = Icons.Editar;
            this.btnEditar.Dock = DockStyle.Fill;
            this.btnEditar.Margin = new Padding(3);
            this.btnEditar.TabIndex = 8;
            this.btnEliminar = new UiButton();
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Kind = UiButtonKind.Danger;
            this.btnEliminar.IconGlyph = Icons.Eliminar;
            this.btnEliminar.Dock = DockStyle.Fill;
            this.btnEliminar.Margin = new Padding(3);
            this.btnEliminar.TabIndex = 9;

            this.acciones.Controls.Add(this.btnNuevo, 0, 0);
            this.acciones.Controls.Add(this.btnGuardar, 1, 0);
            this.acciones.Controls.Add(this.btnCancelar, 2, 0);
            this.acciones.Controls.Add(this.btnEditar, 0, 1);
            this.acciones.Controls.Add(this.btnEliminar, 1, 1);

            this.formLayout.Controls.Add(this.lblFormTitulo, 0, 0);
            this.formLayout.Controls.Add(this.lblFormSub, 0, 1);
            this.lblRfc = new Label();
            this.lblRfc.AutoSize = true;
            this.lblRfc.Text = "RFC";
            this.lblRfc.Font = Theme.Etiqueta;
            this.lblRfc.ForeColor = Theme.TextoSecundario;
            this.lblRfc.BackColor = Color.Transparent;
            this.lblRfc.Margin = new Padding(0, 0, 0, 4);
            this.formLayout.Controls.Add(this.lblRfc, 0, 3);
            this.txtrfc.Margin = new Padding(0, 0, 0, 8);
            this.formLayout.Controls.Add(this.txtrfc, 0, 4);
            this.lblNombre = new Label();
            this.lblNombre.AutoSize = true;
            this.lblNombre.Text = "Nombre completo";
            this.lblNombre.Font = Theme.Etiqueta;
            this.lblNombre.ForeColor = Theme.TextoSecundario;
            this.lblNombre.BackColor = Color.Transparent;
            this.lblNombre.Margin = new Padding(0, 0, 0, 4);
            this.formLayout.Controls.Add(this.lblNombre, 0, 6);
            this.txtnombre.Margin = new Padding(0, 0, 0, 8);
            this.formLayout.Controls.Add(this.txtnombre, 0, 7);
            this.lblDireccion = new Label();
            this.lblDireccion.AutoSize = true;
            this.lblDireccion.Text = "Dirección";
            this.lblDireccion.Font = Theme.Etiqueta;
            this.lblDireccion.ForeColor = Theme.TextoSecundario;
            this.lblDireccion.BackColor = Color.Transparent;
            this.lblDireccion.Margin = new Padding(0, 0, 0, 4);
            this.formLayout.Controls.Add(this.lblDireccion, 0, 9);
            this.txtdireccion.Margin = new Padding(0, 0, 0, 8);
            this.formLayout.Controls.Add(this.txtdireccion, 0, 10);
            this.lblTelefono = new Label();
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Text = "Teléfono";
            this.lblTelefono.Font = Theme.Etiqueta;
            this.lblTelefono.ForeColor = Theme.TextoSecundario;
            this.lblTelefono.BackColor = Color.Transparent;
            this.lblTelefono.Margin = new Padding(0, 0, 0, 4);
            this.formLayout.Controls.Add(this.lblTelefono, 0, 12);
            this.txttelefono.Margin = new Padding(0, 0, 0, 8);
            this.formLayout.Controls.Add(this.txttelefono, 0, 13);
            this.lblEmail = new Label();
            this.lblEmail.AutoSize = true;
            this.lblEmail.Text = "Correo electrónico";
            this.lblEmail.Font = Theme.Etiqueta;
            this.lblEmail.ForeColor = Theme.TextoSecundario;
            this.lblEmail.BackColor = Color.Transparent;
            this.lblEmail.Margin = new Padding(0, 0, 0, 4);
            this.formLayout.Controls.Add(this.lblEmail, 0, 15);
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
        private Label lblRfc;
        private Label lblNombre;
        private Label lblDireccion;
        private Label lblTelefono;
        private Label lblEmail;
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
