using System;
using System.Drawing;
using System.Windows.Forms;
using PymeSoft.UI;
using PymeSoft.UI.Controls;

namespace PymeSoft
{
    partial class frmUsuarios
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

            this.cardFormulario = new UiCard();
            this.cardFormulario.Dock = DockStyle.Fill;
            this.cardFormulario.Padding = new Padding(22);
            this.cardFormulario.Margin = new Padding(0, 0, 16, 0);

            this.formLayout = new TableLayoutPanel();
            this.formLayout.Dock = DockStyle.Fill;
            this.formLayout.BackColor = Color.Transparent;
            this.formLayout.ColumnCount = 1;
            this.formLayout.RowCount = 16;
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
            this.formLayout.RowStyles[11] = new RowStyle(SizeType.Absolute, 12F);
            this.formLayout.RowStyles[12] = new RowStyle(SizeType.Absolute, 116F);
            this.formLayout.RowStyles[13] = new RowStyle(SizeType.Absolute, 24F);
            this.formLayout.RowStyles[14] = new RowStyle(SizeType.Percent, 100F);
            this.formLayout.RowStyles[15] = new RowStyle(SizeType.Absolute, 84F);

            this.lblFormTitulo = new Label();
            this.lblFormTitulo.AutoSize = true;
            this.lblFormTitulo.Text = "Datos del usuario";
            this.lblFormTitulo.Font = Theme.Seccion;
            this.lblFormTitulo.ForeColor = Theme.Texto;
            this.lblFormTitulo.BackColor = Color.Transparent;
            this.lblFormTitulo.Margin = new Padding(0);
            this.lblFormSub = new Label();
            this.lblFormSub.AutoSize = true;
            this.lblFormSub.Text = "Define el acceso y el rol de la persona.";
            this.lblFormSub.Font = Theme.Cuerpo;
            this.lblFormSub.ForeColor = Theme.TextoSecundario;
            this.lblFormSub.BackColor = Color.Transparent;
            this.lblFormSub.Margin = new Padding(0, 4, 0, 0);

            this.txtusuario = new UiTextBox();
            this.txtusuario.PlaceholderText = "Nombre de usuario";
            this.txtusuario.Dock = DockStyle.Fill;
            this.txtusuario.Margin = new Padding(0, 0, 0, 8);
            this.txtclave = new UiTextBox();
            this.txtclave.PlaceholderText = "Contraseña";
            this.txtclave.Dock = DockStyle.Fill;
            this.txtclave.Margin = new Padding(0, 0, 0, 8);
            this.txtclave.PasswordChar = '●';
            this.txtusuario.TabIndex = 0;
            this.txtclave.TabIndex = 1;

            this.cbrol = new UiComboBox();
            this.cbrol.Dock = DockStyle.Fill;
            this.cbrol.TabIndex = 2;

            this.infoRoles = new UiCard();
            this.infoRoles.Dock = DockStyle.Fill;
            this.infoRoles.FillColor = Theme.SuperficieAzul;
            this.infoRoles.BorderColor = Theme.AzulBorde;
            this.infoRoles.Padding = new Padding(14, 10, 14, 10);
            this.infoRoles.Margin = new Padding(0, 0, 0, 8);

            this.infoLayout = new TableLayoutPanel();
            this.infoLayout.Dock = DockStyle.Fill;
            this.infoLayout.BackColor = Color.Transparent;
            this.infoLayout.ColumnCount = 1;
            this.infoLayout.RowCount = 4;
            this.infoLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.infoLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            this.infoLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            this.infoLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            this.infoLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));

            this.lblInfoTitulo = new Label();
            this.lblInfoTitulo.Dock = DockStyle.Fill;
            this.lblInfoTitulo.Font = Theme.Etiqueta;
            this.lblInfoTitulo.ForeColor = Theme.AzulTexto;
            this.lblInfoTitulo.BackColor = Color.Transparent;
            this.lblInfoTitulo.Text = "PERMISOS POR ROL";
            this.lblInfoTitulo.TextAlign = ContentAlignment.MiddleLeft;

            this.lblInfoAdmin = new Label();
            this.lblInfoAdmin.AutoSize = true;
            this.lblInfoAdmin.Text = "ADMINISTRADOR · Acceso total al sistema.";
            this.lblInfoAdmin.Font = Theme.Pequena;
            this.lblInfoAdmin.ForeColor = Theme.TextoSecundario;
            this.lblInfoAdmin.BackColor = Color.Transparent;
            this.lblInfoAdmin.Dock = DockStyle.Fill;
            this.lblInfoAdmin.AutoSize = false;
            this.lblInfoSupervisor = new Label();
            this.lblInfoSupervisor.AutoSize = true;
            this.lblInfoSupervisor.Text = "SUPERVISOR · Catálogos y ventas, sin usuarios.";
            this.lblInfoSupervisor.Font = Theme.Pequena;
            this.lblInfoSupervisor.ForeColor = Theme.TextoSecundario;
            this.lblInfoSupervisor.BackColor = Color.Transparent;
            this.lblInfoSupervisor.Dock = DockStyle.Fill;
            this.lblInfoSupervisor.AutoSize = false;
            this.lblInfoOperador = new Label();
            this.lblInfoOperador.AutoSize = true;
            this.lblInfoOperador.Text = "OPERADOR · Ventas y reportes.";
            this.lblInfoOperador.Font = Theme.Pequena;
            this.lblInfoOperador.ForeColor = Theme.TextoSecundario;
            this.lblInfoOperador.BackColor = Color.Transparent;
            this.lblInfoOperador.Dock = DockStyle.Fill;
            this.lblInfoOperador.AutoSize = false;

            this.infoLayout.Controls.Add(this.lblInfoTitulo, 0, 0);
            this.infoLayout.Controls.Add(this.lblInfoAdmin, 0, 1);
            this.infoLayout.Controls.Add(this.lblInfoSupervisor, 0, 2);
            this.infoLayout.Controls.Add(this.lblInfoOperador, 0, 3);
            this.infoRoles.Controls.Add(this.infoLayout);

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
            this.btnNuevo.TabIndex = 3;
            this.btnGuardar = new UiButton();
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Kind = UiButtonKind.Primary;
            this.btnGuardar.IconGlyph = Icons.Guardar;
            this.btnGuardar.Dock = DockStyle.Fill;
            this.btnGuardar.Margin = new Padding(3);
            this.btnGuardar.TabIndex = 4;
            this.btnCancelar = new UiButton();
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Kind = UiButtonKind.Outline;
            this.btnCancelar.IconGlyph = Icons.Cancelar;
            this.btnCancelar.Dock = DockStyle.Fill;
            this.btnCancelar.Margin = new Padding(3);
            this.btnCancelar.TabIndex = 5;
            this.btnEditar = new UiButton();
            this.btnEditar.Text = "Editar";
            this.btnEditar.Kind = UiButtonKind.Outline;
            this.btnEditar.IconGlyph = Icons.Editar;
            this.btnEditar.Dock = DockStyle.Fill;
            this.btnEditar.Margin = new Padding(3);
            this.btnEditar.TabIndex = 6;
            this.btnEliminar = new UiButton();
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Kind = UiButtonKind.Danger;
            this.btnEliminar.IconGlyph = Icons.Eliminar;
            this.btnEliminar.Dock = DockStyle.Fill;
            this.btnEliminar.Margin = new Padding(3);
            this.btnEliminar.TabIndex = 7;
            this.acciones.Controls.Add(this.btnNuevo, 0, 0);
            this.acciones.Controls.Add(this.btnGuardar, 1, 0);
            this.acciones.Controls.Add(this.btnCancelar, 2, 0);
            this.acciones.Controls.Add(this.btnEditar, 0, 1);
            this.acciones.Controls.Add(this.btnEliminar, 1, 1);

            this.lblUsuario = new Label();
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Text = "Usuario";
            this.lblUsuario.Font = Theme.Etiqueta;
            this.lblUsuario.ForeColor = Theme.TextoSecundario;
            this.lblUsuario.BackColor = Color.Transparent;
            this.lblUsuario.Margin = new Padding(0, 0, 0, 4);
            this.formLayout.Controls.Add(this.lblFormTitulo, 0, 0);
            this.formLayout.Controls.Add(this.lblFormSub, 0, 1);
            this.formLayout.Controls.Add(this.lblUsuario, 0, 3);
            this.formLayout.Controls.Add(this.txtusuario, 0, 4);
            this.lblClave = new Label();
            this.lblClave.AutoSize = true;
            this.lblClave.Text = "Contraseña";
            this.lblClave.Font = Theme.Etiqueta;
            this.lblClave.ForeColor = Theme.TextoSecundario;
            this.lblClave.BackColor = Color.Transparent;
            this.lblClave.Margin = new Padding(0, 0, 0, 4);
            this.formLayout.Controls.Add(this.lblClave, 0, 6);
            this.formLayout.Controls.Add(this.txtclave, 0, 7);
            this.lblRol = new Label();
            this.lblRol.AutoSize = true;
            this.lblRol.Text = "Rol";
            this.lblRol.Font = Theme.Etiqueta;
            this.lblRol.ForeColor = Theme.TextoSecundario;
            this.lblRol.BackColor = Color.Transparent;
            this.lblRol.Margin = new Padding(0, 0, 0, 4);
            this.formLayout.Controls.Add(this.lblRol, 0, 9);
            this.formLayout.Controls.Add(this.cbrol, 0, 10);
            this.formLayout.Controls.Add(this.infoRoles, 0, 12);
            this.formLayout.Controls.Add(this.lblError, 0, 13);
            this.formLayout.Controls.Add(this.acciones, 0, 15);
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
            this.lblGridTitulo.Text = "Usuarios registrados";

            this.txtbuscar = new UiTextBox();
            this.txtbuscar.Dock = DockStyle.Fill;
            this.txtbuscar.Margin = new Padding(0, 2, 0, 4);
            this.txtbuscar.PlaceholderText = "Buscar usuario...";
            this.txtbuscar.IconGlyph = Icons.Buscar;
            this.txtbuscar.TabIndex = 0;
            this.txtbuscar.TextChanged += new EventHandler(this.txtbuscar_TextChanged);

            this.gridHeader.Controls.Add(this.lblGridTitulo, 0, 0);
            this.gridHeader.Controls.Add(this.txtbuscar, 1, 0);

            this.dgusuarios = new DataGridView();
            this.dgusuarios.Dock = DockStyle.Fill;
            this.dgusuarios.Margin = new Padding(0, 10, 0, 0);
            this.dgusuarios.TabIndex = 1;
            this.dgusuarios.SelectionChanged += new EventHandler(this.dgusuarios_SelectionChanged);
            this.dgusuarios.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgusuarios_CellFormatting);

            this.gridLayout.Controls.Add(this.gridHeader, 0, 0);
            this.gridLayout.Controls.Add(this.dgusuarios, 0, 1);
            this.cardGrid.Controls.Add(this.gridLayout);

            this.root.Controls.Add(this.cardFormulario, 0, 0);
            this.root.Controls.Add(this.cardGrid, 1, 0);
            this.Content.Controls.Add(this.root);

            this.txtusuario.KeyPress += new KeyPressEventHandler(this.txtusuario_KeyPress);
            this.txtclave.KeyPress += new KeyPressEventHandler(this.txtclave_KeyPress);
            this.cbrol.KeyPress += new KeyPressEventHandler(this.cbrol_KeyPress);
            this.btnNuevo.Click += new EventHandler(this.btnNuevo_Click);
            this.btnGuardar.Click += new EventHandler(this.btnGuardar_Click);
            this.btnCancelar.Click += new EventHandler(this.btnCancelar_Click);
            this.btnEditar.Click += new EventHandler(this.btnEditar_Click);
            this.btnEliminar.Click += new EventHandler(this.btnEliminar_Click);
            this.Load += new EventHandler(this.frmUsuarios_Load);
            this.FormClosing += new FormClosingEventHandler(this.frmUsuarios_FormClosing);

            this.ResumeLayout(false);
        }

        private TableLayoutPanel root;
        private TableLayoutPanel formLayout;
        private TableLayoutPanel gridLayout;
        private TableLayoutPanel gridHeader;
        private TableLayoutPanel acciones;
        private TableLayoutPanel infoLayout;
        private UiCard cardFormulario;
        private UiCard cardGrid;
        private UiCard infoRoles;
        private Label lblFormTitulo;
        private Label lblFormSub;
        private Label lblError;
        private Label lblUsuario;
        private Label lblClave;
        private Label lblRol;
        private Label lblGridTitulo;
        private Label lblInfoTitulo;
        private Label lblInfoAdmin;
        private Label lblInfoSupervisor;
        private Label lblInfoOperador;
        private UiTextBox txtusuario;
        private UiTextBox txtclave;
        private UiTextBox txtbuscar;
        private UiComboBox cbrol;
        private DataGridView dgusuarios;
        private UiButton btnNuevo;
        private UiButton btnGuardar;
        private UiButton btnCancelar;
        private UiButton btnEditar;
        private UiButton btnEliminar;
    }
}
