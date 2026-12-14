using System;
using System.Drawing;
using System.Windows.Forms;
using PymeSoft.UI;
using PymeSoft.UI.Controls;

namespace PymeSoft
{
    partial class frmArticulos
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

            this.ClientSize = new Size(1160, 720);
            this.MinimumSize = new Size(1080, 680);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new SizeF(96F, 96F);

            this.root = new TableLayoutPanel();
            this.root.Dock = DockStyle.Fill;
            this.root.BackColor = Color.Transparent;
            this.root.ColumnCount = 2;
            this.root.RowCount = 1;
            this.root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 420F));
            this.root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            this.cardFormulario = new UiCard();
            this.cardFormulario.Dock = DockStyle.Fill;
            this.cardFormulario.Padding = new Padding(22);
            this.cardFormulario.Margin = new Padding(0, 0, 16, 0);
            this.cardFormulario.AutoScroll = true;

            this.formLayout = new TableLayoutPanel();
            this.formLayout.Dock = DockStyle.Fill;
            this.formLayout.BackColor = Color.Transparent;
            this.formLayout.ColumnCount = 1;
            this.formLayout.RowCount = 11;
            this.formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));

            this.lblFormTitulo = Ui.Seccion("Datos del artículo");
            this.lblFormTitulo.Margin = new Padding(0);
            this.lblFormSub = Ui.Subtitulo("Precios, existencias y proveedor. Usa Producto · Presentación.");
            this.lblFormSub.Margin = new Padding(0, 4, 0, 0);

            this.txtcodigo = this.CrearCampo("Ej. 1001");
            this.txtdescripcion = this.CrearCampo("Producto · Presentación");
            this.txtpcompra = this.CrearCampo("0.00");
            this.txtpventa = this.CrearCampo("0.00");
            this.txtexistencia = this.CrearCampo("0");
            this.txtminimo = this.CrearCampo("0");
            this.txtmaximo = this.CrearCampo("0");

            this.cbproveedor = new UiComboBox();
            this.cbproveedor.Dock = DockStyle.Fill;
            this.cbproveedor.TabIndex = 7;
            this.txtcodigo.TabIndex = 0;
            this.txtdescripcion.TabIndex = 1;
            this.txtpcompra.TabIndex = 2;
            this.txtpventa.TabIndex = 3;
            this.txtexistencia.TabIndex = 4;
            this.txtminimo.TabIndex = 5;
            this.txtmaximo.TabIndex = 6;

            this.grupoCodigo = this.CrearGrupoCampo("Código", this.txtcodigo);
            this.grupoDescripcion = this.CrearGrupoCampo("Descripción", this.txtdescripcion);

            this.paresPrecios = new TableLayoutPanel();
            this.paresPrecios.Dock = DockStyle.Fill;
            this.paresPrecios.AutoSize = true;
            this.paresPrecios.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.paresPrecios.BackColor = Color.Transparent;
            this.paresPrecios.ColumnCount = 2;
            this.paresPrecios.RowCount = 1;
            this.paresPrecios.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.paresPrecios.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.paresPrecios.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.paresPrecios.Controls.Add(this.CrearGrupoCampo("Precio de compra", this.txtpcompra), 0, 0);
            this.paresPrecios.Controls.Add(this.CrearGrupoCampo("Precio de venta", this.txtpventa), 1, 0);

            this.paresStock1 = new TableLayoutPanel();
            this.paresStock1.Dock = DockStyle.Fill;
            this.paresStock1.AutoSize = true;
            this.paresStock1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.paresStock1.BackColor = Color.Transparent;
            this.paresStock1.ColumnCount = 2;
            this.paresStock1.RowCount = 1;
            this.paresStock1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.paresStock1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.paresStock1.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.paresStock1.Controls.Add(this.CrearGrupoCampo("Existencia", this.txtexistencia), 0, 0);
            this.paresStock1.Controls.Add(this.CrearGrupoCampo("Stock mínimo", this.txtminimo), 1, 0);

            this.paresStock2 = new TableLayoutPanel();
            this.paresStock2.Dock = DockStyle.Fill;
            this.paresStock2.AutoSize = true;
            this.paresStock2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.paresStock2.BackColor = Color.Transparent;
            this.paresStock2.ColumnCount = 2;
            this.paresStock2.RowCount = 1;
            this.paresStock2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.paresStock2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.paresStock2.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.paresStock2.Controls.Add(this.CrearGrupoCampo("Stock máximo", this.txtmaximo), 0, 0);

            this.lblAyudaStock = new Label();
            this.lblAyudaStock.AutoSize = false;
            this.lblAyudaStock.Dock = DockStyle.Fill;
            this.lblAyudaStock.Font = Theme.Pequena;
            this.lblAyudaStock.ForeColor = Theme.TextoSecundario;
            this.lblAyudaStock.BackColor = Color.Transparent;
            this.lblAyudaStock.Margin = new Padding(6, 22, 0, 0);
            this.lblAyudaStock.Text = "El mínimo debe ser menor que el máximo.";
            this.paresStock2.Controls.Add(this.lblAyudaStock, 1, 0);

            this.grupoProveedor = this.CrearGrupoCampo("Proveedor", this.cbproveedor);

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

            this.btnNuevo = this.CrearBoton("Nuevo", UiButtonKind.Accent, Icons.Agregar, 8);
            this.btnGuardar = this.CrearBoton("Guardar", UiButtonKind.Primary, Icons.Guardar, 9);
            this.btnCancelar = this.CrearBoton("Cancelar", UiButtonKind.Outline, Icons.Cancelar, 10);
            this.btnEditar = this.CrearBoton("Editar", UiButtonKind.Outline, Icons.Editar, 11);
            this.btnEliminar = this.CrearBoton("Eliminar", UiButtonKind.Danger, Icons.Eliminar, 12);
            this.acciones.Controls.Add(this.btnNuevo, 0, 0);
            this.acciones.Controls.Add(this.btnGuardar, 1, 0);
            this.acciones.Controls.Add(this.btnCancelar, 2, 0);
            this.acciones.Controls.Add(this.btnEditar, 0, 1);
            this.acciones.Controls.Add(this.btnEliminar, 1, 1);

            this.formLayout.Controls.Add(this.lblFormTitulo, 0, 0);
            this.formLayout.Controls.Add(this.lblFormSub, 0, 1);
            this.formLayout.Controls.Add(this.grupoCodigo, 0, 3);
            this.formLayout.Controls.Add(this.grupoDescripcion, 0, 4);
            this.formLayout.Controls.Add(this.paresPrecios, 0, 5);
            this.formLayout.Controls.Add(this.paresStock1, 0, 6);
            this.formLayout.Controls.Add(this.paresStock2, 0, 7);
            this.formLayout.Controls.Add(this.grupoProveedor, 0, 8);
            this.formLayout.RowStyles.Clear();
            this.formLayout.RowCount = 12;
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));

            this.formLayout.Controls.Add(this.lblError, 0, 9);
            this.formLayout.Controls.Add(this.acciones, 0, 11);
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
            this.gridHeader.ColumnCount = 3;
            this.gridHeader.RowCount = 1;
            this.gridHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.gridHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
            this.gridHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));

            this.lblGridTitulo = new Label();
            this.lblGridTitulo.Dock = DockStyle.Fill;
            this.lblGridTitulo.Font = Theme.Seccion;
            this.lblGridTitulo.ForeColor = Theme.Texto;
            this.lblGridTitulo.BackColor = Color.Transparent;
            this.lblGridTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblGridTitulo.Text = "Artículos registrados";

            this.txtbuscar = new UiTextBox();
            this.txtbuscar.Dock = DockStyle.Fill;
            this.txtbuscar.Margin = new Padding(0, 2, 10, 4);
            this.txtbuscar.PlaceholderText = "Buscar artículo...";
            this.txtbuscar.IconGlyph = Icons.Buscar;
            this.txtbuscar.TabIndex = 0;
            this.txtbuscar.TextChanged += new EventHandler(this.txtbuscar_TextChanged);

            this.cbFiltro = new UiComboBox();
            this.cbFiltro.Dock = DockStyle.Fill;
            this.cbFiltro.Margin = new Padding(0, 2, 0, 4);
            this.cbFiltro.TabIndex = 1;
            this.cbFiltro.SelectedIndexChanged += new EventHandler(this.cbFiltro_SelectedIndexChanged);

            this.gridHeader.Controls.Add(this.lblGridTitulo, 0, 0);
            this.gridHeader.Controls.Add(this.txtbuscar, 1, 0);
            this.gridHeader.Controls.Add(this.cbFiltro, 2, 0);

            this.dgarticulos = new DataGridView();
            this.dgarticulos.Dock = DockStyle.Fill;
            this.dgarticulos.Margin = new Padding(0, 10, 0, 0);
            this.dgarticulos.TabIndex = 2;
            this.dgarticulos.SelectionChanged += new EventHandler(this.dgarticulos_SelectionChanged);
            this.dgarticulos.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgarticulos_CellFormatting);

            this.gridLayout.Controls.Add(this.gridHeader, 0, 0);
            this.gridLayout.Controls.Add(this.dgarticulos, 0, 1);
            this.cardGrid.Controls.Add(this.gridLayout);

            this.root.Controls.Add(this.cardFormulario, 0, 0);
            this.root.Controls.Add(this.cardGrid, 1, 0);
            this.Content.Controls.Add(this.root);

            this.txtcodigo.KeyPress += new KeyPressEventHandler(this.txtcodigo_KeyPress);
            this.txtdescripcion.KeyPress += new KeyPressEventHandler(this.txtdescripcion_KeyPress);
            this.txtpcompra.KeyPress += new KeyPressEventHandler(this.txtpcompra_KeyPress);
            this.txtpventa.KeyPress += new KeyPressEventHandler(this.txtpventa_KeyPress);
            this.txtexistencia.KeyPress += new KeyPressEventHandler(this.txtexistencia_KeyPress);
            this.txtminimo.KeyPress += new KeyPressEventHandler(this.txtminimo_KeyPress);
            this.txtmaximo.KeyPress += new KeyPressEventHandler(this.txtmaximo_KeyPress);
            this.cbproveedor.KeyPress += new KeyPressEventHandler(this.cbproveedor_KeyPress);
            this.btnNuevo.Click += new EventHandler(this.btnNuevo_Click);
            this.btnGuardar.Click += new EventHandler(this.btnGuardar_Click);
            this.btnCancelar.Click += new EventHandler(this.btnCancelar_Click);
            this.btnEditar.Click += new EventHandler(this.btnEditar_Click);
            this.btnEliminar.Click += new EventHandler(this.btnEliminar_Click);
            this.Load += new EventHandler(this.frmArticulos_Load);
            this.FormClosing += new FormClosingEventHandler(this.frmArticulos_FormClosing);

            this.ResumeLayout(false);
        }

        private UiTextBox CrearCampo(string placeholder)
        {
            UiTextBox campo = new UiTextBox();
            campo.PlaceholderText = placeholder;
            campo.Dock = DockStyle.Fill;
            campo.Height = 36;
            return campo;
        }

        private TableLayoutPanel CrearGrupoCampo(string etiqueta, Control campo)
        {
            TableLayoutPanel grupo = new TableLayoutPanel();
            grupo.Dock = DockStyle.Fill;
            grupo.AutoSize = true;
            grupo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grupo.BackColor = Color.Transparent;
            grupo.ColumnCount = 1;
            grupo.RowCount = 2;
            grupo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            grupo.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            grupo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            grupo.Margin = new Padding(0, 0, 8, 2);

            Label label = Ui.Etiqueta(etiqueta);
            label.Margin = new Padding(0, 0, 0, 2);

            campo.Dock = DockStyle.Fill;
            campo.Margin = new Padding(0);

            grupo.Controls.Add(label, 0, 0);
            grupo.Controls.Add(campo, 0, 1);
            return grupo;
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
        private TableLayoutPanel paresPrecios;
        private TableLayoutPanel paresStock1;
        private TableLayoutPanel paresStock2;
        private TableLayoutPanel grupoCodigo;
        private TableLayoutPanel grupoDescripcion;
        private TableLayoutPanel grupoProveedor;
        private UiCard cardFormulario;
        private UiCard cardGrid;
        private Label lblFormTitulo;
        private Label lblFormSub;
        private Label lblError;
        private Label lblAyudaStock;
        private Label lblGridTitulo;
        private UiTextBox txtcodigo;
        private UiTextBox txtdescripcion;
        private UiTextBox txtpcompra;
        private UiTextBox txtpventa;
        private UiTextBox txtexistencia;
        private UiTextBox txtminimo;
        private UiTextBox txtmaximo;
        private UiTextBox txtbuscar;
        private UiComboBox cbproveedor;
        private UiComboBox cbFiltro;
        private DataGridView dgarticulos;
        private UiButton btnNuevo;
        private UiButton btnGuardar;
        private UiButton btnCancelar;
        private UiButton btnEditar;
        private UiButton btnEliminar;
    }
}
