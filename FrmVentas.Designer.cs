using System;
using System.Drawing;
using System.Windows.Forms;
using PymeSoftJuan.UI;
using PymeSoftJuan.UI.Controls;

namespace PymeSoftJuan
{
    partial class frmVentas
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

            this.ClientSize = new Size(1240, 720);
            this.MinimumSize = new Size(1120, 680);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new SizeF(96F, 96F);

            this.root = new TableLayoutPanel();
            this.root.Dock = DockStyle.Fill;
            this.root.BackColor = Color.Transparent;
            this.root.ColumnCount = 1;
            this.root.RowCount = 2;
            this.root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.root.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            this.root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            this.cardCliente = new UiCard();
            this.cardCliente.Dock = DockStyle.Fill;
            this.cardCliente.Padding = new Padding(18, 12, 18, 12);
            this.cardCliente.Margin = new Padding(0, 0, 0, 14);

            this.clientLayout = new TableLayoutPanel();
            this.clientLayout.Dock = DockStyle.Fill;
            this.clientLayout.BackColor = Color.Transparent;
            this.clientLayout.ColumnCount = 3;
            this.clientLayout.RowCount = 2;
            this.clientLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            this.clientLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
            this.clientLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            this.clientLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.clientLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));

            this.lblCliente = Ui.Etiqueta("CLIENTE");
            this.lblCliente.Margin = new Padding(0, 0, 0, 4);
            this.lblTelefono = Ui.Etiqueta("TELÉFONO");
            this.lblTelefono.Margin = new Padding(10, 0, 0, 4);
            this.lblAyudaCliente = new Label();
            this.lblAyudaCliente.Dock = DockStyle.Fill;
            this.lblAyudaCliente.Font = Theme.Pequena;
            this.lblAyudaCliente.ForeColor = Theme.TextoSecundario;
            this.lblAyudaCliente.BackColor = Color.Transparent;
            this.lblAyudaCliente.Margin = new Padding(14, 0, 0, 4);
            this.lblAyudaCliente.Text = "Selecciona al cliente de la venta.";
            this.lblAyudaCliente.TextAlign = ContentAlignment.MiddleLeft;

            this.cbCliente = new UiComboBox();
            this.cbCliente.Dock = DockStyle.Fill;
            this.cbCliente.Margin = new Padding(0, 0, 10, 0);
            this.cbCliente.TabIndex = 0;
            this.cbCliente.SelectedIndexChanged += new EventHandler(this.cbCliente_SelectedIndexChanged);

            this.txtTelefono = new UiTextBox();
            this.txtTelefono.Dock = DockStyle.Fill;
            this.txtTelefono.Margin = new Padding(10, 0, 10, 0);
            this.txtTelefono.ReadOnly = true;
            this.txtTelefono.PlaceholderText = "Sin teléfono";
            this.txtTelefono.TabIndex = 1;
            this.txtTelefono.Inner.TabStop = false;

            this.clientLayout.Controls.Add(this.lblCliente, 0, 0);
            this.clientLayout.Controls.Add(this.lblTelefono, 1, 0);
            this.clientLayout.Controls.Add(this.lblAyudaCliente, 2, 0);
            this.clientLayout.Controls.Add(this.cbCliente, 0, 1);
            this.clientLayout.Controls.Add(this.txtTelefono, 1, 1);
            this.cardCliente.Controls.Add(this.clientLayout);

            this.body = new TableLayoutPanel();
            this.body.Dock = DockStyle.Fill;
            this.body.BackColor = Color.Transparent;
            this.body.ColumnCount = 2;
            this.body.RowCount = 1;
            this.body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 344F));
            this.body.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            this.leftColumn = new TableLayoutPanel();
            this.leftColumn.Dock = DockStyle.Fill;
            this.leftColumn.BackColor = Color.Transparent;
            this.leftColumn.ColumnCount = 1;
            this.leftColumn.RowCount = 2;
            this.leftColumn.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.leftColumn.RowStyles.Add(new RowStyle(SizeType.Absolute, 156F));
            this.leftColumn.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            this.cardCaptura = new UiCard();
            this.cardCaptura.Dock = DockStyle.Fill;
            this.cardCaptura.Padding = new Padding(18, 12, 18, 12);
            this.cardCaptura.Margin = new Padding(0, 0, 0, 14);

            this.captureGrid = new TableLayoutPanel();
            this.captureGrid.Dock = DockStyle.Fill;
            this.captureGrid.BackColor = Color.Transparent;
            this.captureGrid.ColumnCount = 5;
            this.captureGrid.RowCount = 3;
            this.captureGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            this.captureGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.captureGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 86F));
            this.captureGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            this.captureGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
            this.captureGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.captureGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            this.captureGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            this.lblCodigo = Ui.Etiqueta("CÓDIGO");
            this.lblCodigo.Margin = new Padding(0, 0, 0, 4);
            this.lblDescripcion = Ui.Etiqueta("DESCRIPCIÓN");
            this.lblDescripcion.Margin = new Padding(10, 0, 0, 4);
            this.lblCantidad = Ui.Etiqueta("CANTIDAD");
            this.lblCantidad.Margin = new Padding(10, 0, 0, 4);
            this.lblPrecio = Ui.Etiqueta("PRECIO");
            this.lblPrecio.Margin = new Padding(10, 0, 0, 4);

            this.txtCodigo = new UiTextBox();
            this.txtCodigo.Dock = DockStyle.Fill;
            this.txtCodigo.Margin = new Padding(0, 0, 10, 0);
            this.txtCodigo.PlaceholderText = "Código";
            this.txtCodigo.IconGlyph = Icons.Articulos;
            this.txtCodigo.TabIndex = 2;
            this.txtCodigo.KeyPress += new KeyPressEventHandler(this.txtCodigo_KeyPress);

            this.txtDescripcion = new UiTextBox();
            this.txtDescripcion.Dock = DockStyle.Fill;
            this.txtDescripcion.Margin = new Padding(10, 0, 10, 0);
            this.txtDescripcion.ReadOnly = true;
            this.txtDescripcion.PlaceholderText = "Descripción del artículo";
            this.txtDescripcion.TabIndex = 3;
            this.txtDescripcion.Inner.TabStop = false;

            this.txtCantidad = new UiTextBox();
            this.txtCantidad.Dock = DockStyle.Fill;
            this.txtCantidad.Margin = new Padding(10, 0, 10, 0);
            this.txtCantidad.Text = "1";
            this.txtCantidad.PlaceholderText = "1";
            this.txtCantidad.TabIndex = 4;
            this.txtCantidad.KeyPress += new KeyPressEventHandler(this.txtCantidad_KeyPress);

            this.txtPrecio = new UiTextBox();
            this.txtPrecio.Dock = DockStyle.Fill;
            this.txtPrecio.Margin = new Padding(10, 0, 10, 0);
            this.txtPrecio.ReadOnly = true;
            this.txtPrecio.PlaceholderText = "0.00";
            this.txtPrecio.TabIndex = 5;
            this.txtPrecio.Inner.TabStop = false;

            this.btnAgregar = new UiButton();
            this.btnAgregar.Dock = DockStyle.Fill;
            this.btnAgregar.Kind = UiButtonKind.Primary;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.IconGlyph = Icons.Agregar;
            this.btnAgregar.Margin = new Padding(10, 0, 0, 0);
            this.btnAgregar.TabIndex = 6;
            this.btnAgregar.Click += new EventHandler(this.btnAgregar_Click);

            this.lblAyudaCaptura = new Label();
            this.lblAyudaCaptura.Dock = DockStyle.Fill;
            this.lblAyudaCaptura.Font = Theme.Pequena;
            this.lblAyudaCaptura.ForeColor = Theme.TextoTenue;
            this.lblAyudaCaptura.BackColor = Color.Transparent;
            this.lblAyudaCaptura.Margin = new Padding(0, 6, 0, 0);
            this.lblAyudaCaptura.Text = "Captura el código y presiona Enter para buscar. Después indica la cantidad y agrega.";
            this.lblAyudaCaptura.TextAlign = ContentAlignment.MiddleLeft;

            this.captureGrid.Controls.Add(this.lblCodigo, 0, 0);
            this.captureGrid.Controls.Add(this.lblDescripcion, 1, 0);
            this.captureGrid.Controls.Add(this.lblCantidad, 2, 0);
            this.captureGrid.Controls.Add(this.lblPrecio, 3, 0);
            this.captureGrid.Controls.Add(this.txtCodigo, 0, 1);
            this.captureGrid.Controls.Add(this.txtDescripcion, 1, 1);
            this.captureGrid.Controls.Add(this.txtCantidad, 2, 1);
            this.captureGrid.Controls.Add(this.txtPrecio, 3, 1);
            this.captureGrid.Controls.Add(this.btnAgregar, 4, 1);
            this.captureGrid.Controls.Add(this.lblAyudaCaptura, 0, 2);
            this.captureGrid.SetColumnSpan(this.lblAyudaCaptura, 5);
            this.cardCaptura.Controls.Add(this.captureGrid);

            this.cardCarrito = new UiCard();
            this.cardCarrito.Dock = DockStyle.Fill;
            this.cardCarrito.Padding = new Padding(18, 12, 18, 14);
            this.cardCarrito.Margin = new Padding(0);

            this.cartLayout = new TableLayoutPanel();
            this.cartLayout.Dock = DockStyle.Fill;
            this.cartLayout.BackColor = Color.Transparent;
            this.cartLayout.ColumnCount = 1;
            this.cartLayout.RowCount = 2;
            this.cartLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.cartLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            this.cartLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            this.cartHeader = new TableLayoutPanel();
            this.cartHeader.Dock = DockStyle.Fill;
            this.cartHeader.BackColor = Color.Transparent;
            this.cartHeader.ColumnCount = 2;
            this.cartHeader.RowCount = 1;
            this.cartHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.cartHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44F));

            this.lblCarrito = new Label();
            this.lblCarrito.Dock = DockStyle.Fill;
            this.lblCarrito.Font = Theme.Seccion;
            this.lblCarrito.ForeColor = Theme.Texto;
            this.lblCarrito.BackColor = Color.Transparent;
            this.lblCarrito.Text = "Carrito";
            this.lblCarrito.TextAlign = ContentAlignment.MiddleLeft;

            this.btnQuitar = new UiButton();
            this.btnQuitar.Kind = UiButtonKind.Ghost;
            this.btnQuitar.IconGlyph = Icons.Eliminar;
            this.btnQuitar.Size = new Size(34, 30);
            this.btnQuitar.Dock = DockStyle.Fill;
            this.btnQuitar.Margin = new Padding(6, 4, 0, 4);
            this.btnQuitar.TabIndex = 8;
            this.btnQuitar.Enabled = false;
            this.btnQuitar.Click += new EventHandler(this.btnQuitar_Click);

            this.cartHeader.Controls.Add(this.lblCarrito, 0, 0);
            this.cartHeader.Controls.Add(this.btnQuitar, 1, 0);

            this.dgCarrito = new DataGridView();
            this.dgCarrito.Dock = DockStyle.Fill;
            this.dgCarrito.Margin = new Padding(0, 8, 0, 0);
            this.dgCarrito.TabIndex = 7;
            this.dgCarrito.SelectionChanged += new EventHandler(this.dgCarrito_SelectionChanged);
            this.dgCarrito.Paint += new PaintEventHandler(this.dgCarrito_Paint);

            this.lblVacio = new Label();
            this.lblVacio.Dock = DockStyle.Fill;
            this.lblVacio.Font = Theme.Cuerpo;
            this.lblVacio.ForeColor = Theme.TextoTenue;
            this.lblVacio.BackColor = Theme.Superficie;
            this.lblVacio.Text = "El carrito está vacío.\nAgrega un artículo para comenzar la venta.";
            this.lblVacio.TextAlign = ContentAlignment.MiddleCenter;
            this.lblVacio.Margin = new Padding(0, 8, 0, 0);

            this.cartBody = new Panel();
            this.cartBody.Dock = DockStyle.Fill;
            this.cartBody.BackColor = Theme.Superficie;
            this.cartBody.Margin = new Padding(0);
            this.cartBody.Controls.Add(this.dgCarrito);

            this.cartLayout.Controls.Add(this.cartHeader, 0, 0);
            this.cartLayout.Controls.Add(this.cartBody, 0, 1);
            this.cardCarrito.Controls.Add(this.cartLayout);

            this.leftColumn.Controls.Add(this.cardCaptura, 0, 0);
            this.leftColumn.Controls.Add(this.cardCarrito, 0, 1);

            this.cardResumen = new UiCard();
            this.cardResumen.Dock = DockStyle.Fill;
            this.cardResumen.Padding = new Padding(20, 16, 20, 18);
            this.cardResumen.Margin = new Padding(16, 0, 0, 0);

            this.summaryLayout = new TableLayoutPanel();
            this.summaryLayout.Dock = DockStyle.Fill;
            this.summaryLayout.BackColor = Color.Transparent;
            this.summaryLayout.ColumnCount = 1;
            this.summaryLayout.RowCount = 15;
            this.summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.summaryLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.summaryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            this.summaryLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.summaryLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.summaryLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.summaryLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.summaryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            this.summaryLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.summaryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            this.summaryLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.summaryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            this.summaryLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.summaryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            this.summaryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            this.summaryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));

            this.lblResumenTitulo = Ui.Seccion("Resumen de venta");
            this.lblResumenTitulo.Margin = new Padding(0);

            this.lblSubtotal = Ui.Texto("Subtotal", Theme.Cuerpo, Theme.TextoSecundario);
            this.lblSubtotalValor = Ui.Texto("$0.00", Theme.CuerpoBold, Theme.Texto);
            this.lblSubtotalValor.TextAlign = ContentAlignment.MiddleRight;
            this.lblSubtotalValor.Dock = DockStyle.Fill;
            this.lblSubtotalValor.AutoSize = false;
            this.lblSubtotalValor.Height = 24;

            this.lblIvaTitulo = Ui.Texto("IVA", Theme.Cuerpo, Theme.TextoSecundario);
            this.lblIvaValor = Ui.Texto("$0.00", Theme.CuerpoBold, Theme.Texto);
            this.lblIvaValor.TextAlign = ContentAlignment.MiddleRight;
            this.lblIvaValor.Dock = DockStyle.Fill;
            this.lblIvaValor.AutoSize = false;
            this.lblIvaValor.Height = 24;

            this.checkIVA = new UiCheckBox();
            this.checkIVA.Text = "Incluir IVA (16%)";
            this.checkIVA.Dock = DockStyle.Fill;
            this.checkIVA.Margin = new Padding(0, 4, 0, 4);
            this.checkIVA.TabIndex = 9;
            this.checkIVA.Enabled = false;
            this.checkIVA.CheckedChanged += new EventHandler(this.checkIVA_CheckedChanged);

            this.lblTotalTitulo = Ui.Texto("TOTAL", Theme.Etiqueta, Theme.TextoSecundario);
            this.lblTotalValor = Ui.Texto("$0.00", Theme.Total, Theme.AzulProfundo);
            this.lblTotalValor.AutoSize = false;
            this.lblTotalValor.Dock = DockStyle.Fill;
            this.lblTotalValor.Height = 42;
            this.lblTotalValor.TextAlign = ContentAlignment.MiddleRight;

            this.lblPago = Ui.Etiqueta("PAGO DEL CLIENTE");
            this.lblPago.Margin = new Padding(0, 0, 0, 4);

            this.txtPago = new UiTextBox();
            this.txtPago.Dock = DockStyle.Fill;
            this.txtPago.PlaceholderText = "0.00";
            this.txtPago.IconGlyph = Icons.Dinero;
            this.txtPago.TabIndex = 10;
            this.txtPago.Enabled = false;
            this.txtPago.TextChanged += new EventHandler(this.txtPago_TextChanged);
            this.txtPago.KeyPress += new KeyPressEventHandler(this.txtPago_KeyPress);

            this.lblCambio = Ui.Texto("Cambio", Theme.Cuerpo, Theme.TextoSecundario);
            this.lblCambioValor = Ui.Texto("$0.00", Theme.CuerpoBold, Theme.ExitoTexto);
            this.lblCambioValor.Dock = DockStyle.Fill;
            this.lblCambioValor.AutoSize = false;
            this.lblCambioValor.TextAlign = ContentAlignment.MiddleRight;
            this.lblCambioValor.Height = 24;

            this.lblCreditoInfo = new Label();
            this.lblCreditoInfo.Dock = DockStyle.Fill;
            this.lblCreditoInfo.Font = Theme.Pequena;
            this.lblCreditoInfo.ForeColor = Theme.TextoSecundario;
            this.lblCreditoInfo.BackColor = Color.Transparent;
            this.lblCreditoInfo.Text = "Si el pago es menor al total, puedes cargar el saldo a crédito.";
            this.lblCreditoInfo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCreditoInfo.Visible = false;

            this.btnCobrar = new UiButton();
            this.btnCobrar.Dock = DockStyle.Fill;
            this.btnCobrar.Kind = UiButtonKind.Primary;
            this.btnCobrar.Text = "Cobrar";
            this.btnCobrar.IconGlyph = Icons.Dinero;
            this.btnCobrar.Margin = new Padding(0, 4, 0, 4);
            this.btnCobrar.TabIndex = 11;
            this.btnCobrar.Enabled = false;
            this.btnCobrar.Click += new EventHandler(this.btnCobrar_Click);

            this.btnCredito = new UiButton();
            this.btnCredito.Dock = DockStyle.Fill;
            this.btnCredito.Kind = UiButtonKind.Accent;
            this.btnCredito.Text = "Cargar a crédito";
            this.btnCredito.IconGlyph = Icons.Credito;
            this.btnCredito.Margin = new Padding(0, 0, 0, 4);
            this.btnCredito.TabIndex = 12;
            this.btnCredito.Enabled = false;
            this.btnCredito.Click += new EventHandler(this.btnCredito_Click);

            this.btnCancelarVenta = new UiButton();
            this.btnCancelarVenta.Dock = DockStyle.Fill;
            this.btnCancelarVenta.Kind = UiButtonKind.Ghost;
            this.btnCancelarVenta.Text = "Cancelar venta";
            this.btnCancelarVenta.IconGlyph = Icons.Cancelar;
            this.btnCancelarVenta.Margin = new Padding(0);
            this.btnCancelarVenta.TabIndex = 13;
            this.btnCancelarVenta.Enabled = false;
            this.btnCancelarVenta.Click += new EventHandler(this.btnCancelarVenta_Click);

            this.filaSubtotal = this.CrearFilaResumen(this.lblSubtotal, this.lblSubtotalValor);
            this.filaIva = this.CrearFilaResumen(this.lblIvaTitulo, this.lblIvaValor);
            this.filaTotal = this.CrearFilaResumen(this.lblTotalTitulo, this.lblTotalValor);
            this.filaTotal.AutoSize = false;
            this.filaTotal.Height = 42;
            this.filaTotal.MinimumSize = new Size(0, 42);
            this.filaCambio = this.CrearFilaResumen(this.lblCambio, this.lblCambioValor);

            this.summaryLayout.Controls.Add(this.lblResumenTitulo, 0, 0);
            this.summaryLayout.Controls.Add(this.filaSubtotal, 0, 2);
            this.summaryLayout.Controls.Add(this.filaIva, 0, 3);
            this.summaryLayout.Controls.Add(this.checkIVA, 0, 4);
            this.summaryLayout.Controls.Add(this.filaTotal, 0, 5);
            this.summaryLayout.Controls.Add(this.lblPago, 0, 7);
            this.summaryLayout.Controls.Add(this.txtPago, 0, 8);
            this.summaryLayout.Controls.Add(this.filaCambio, 0, 9);
            this.summaryLayout.Controls.Add(this.lblCreditoInfo, 0, 10);
            this.summaryLayout.Controls.Add(this.btnCobrar, 0, 12);
            this.summaryLayout.Controls.Add(this.btnCredito, 0, 13);
            this.summaryLayout.Controls.Add(this.btnCancelarVenta, 0, 14);
            this.cardResumen.Controls.Add(this.summaryLayout);

            this.body.Controls.Add(this.leftColumn, 0, 0);
            this.body.Controls.Add(this.cardResumen, 1, 0);
            this.root.Controls.Add(this.cardCliente, 0, 0);
            this.root.Controls.Add(this.body, 0, 1);
            this.Content.Controls.Add(this.root);

            this.Load += new EventHandler(this.frmVentas_Load);
            this.FormClosing += new FormClosingEventHandler(this.frmVentas_FormClosing);

            this.ResumeLayout(false);
        }

        private TableLayoutPanel CrearFilaResumen(Label titulo, Label valor)
        {
            TableLayoutPanel fila = new TableLayoutPanel();
            fila.Dock = DockStyle.Fill;
            fila.BackColor = Color.Transparent;
            fila.ColumnCount = 2;
            fila.RowCount = 1;
            fila.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            fila.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            fila.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            titulo.Dock = DockStyle.Fill;
            titulo.TextAlign = ContentAlignment.MiddleLeft;
            titulo.AutoSize = false;
            valor.Dock = DockStyle.Fill;
            valor.TextAlign = ContentAlignment.MiddleRight;
            valor.AutoSize = false;
            fila.AutoSize = true;
            fila.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            fila.MinimumSize = new Size(0, 24);
            fila.Controls.Add(titulo, 0, 0);
            fila.Controls.Add(valor, 1, 0);
            return fila;
        }

        private TableLayoutPanel root;
        private TableLayoutPanel body;
        private TableLayoutPanel leftColumn;
        private TableLayoutPanel clientLayout;
        private TableLayoutPanel captureGrid;
        private TableLayoutPanel cartLayout;
        private TableLayoutPanel cartHeader;
        private Panel cartBody;
        private TableLayoutPanel summaryLayout;
        private UiCard cardCliente;
        private UiCard cardCaptura;
        private UiCard cardCarrito;
        private UiCard cardResumen;
        private UiComboBox cbCliente;
        private UiTextBox txtTelefono;
        private UiTextBox txtCodigo;
        private UiTextBox txtDescripcion;
        private UiTextBox txtCantidad;
        private UiTextBox txtPrecio;
        private UiTextBox txtPago;
        private UiCheckBox checkIVA;
        private DataGridView dgCarrito;
        private Label lblCliente;
        private Label lblTelefono;
        private Label lblAyudaCliente;
        private Label lblCodigo;
        private Label lblDescripcion;
        private Label lblCantidad;
        private Label lblPrecio;
        private Label lblAyudaCaptura;
        private Label lblCarrito;
        private Label lblVacio;
        private Label lblResumenTitulo;
        private Label lblSubtotal;
        private Label lblSubtotalValor;
        private Label lblIvaTitulo;
        private Label lblIvaValor;
        private Label lblTotalTitulo;
        private Label lblTotalValor;
        private Label lblPago;
        private Label lblCambio;
        private Label lblCambioValor;
        private Label lblCreditoInfo;
        private TableLayoutPanel filaSubtotal;
        private TableLayoutPanel filaIva;
        private TableLayoutPanel filaTotal;
        private TableLayoutPanel filaCambio;
        private UiButton btnAgregar;
        private UiButton btnQuitar;
        private UiButton btnCobrar;
        private UiButton btnCredito;
        private UiButton btnCancelarVenta;
    }
}
