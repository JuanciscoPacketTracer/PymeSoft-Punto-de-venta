using System;
using System.Drawing;
using System.Windows.Forms;
using PymeSoft.UI;
using PymeSoft.UI.Controls;

namespace PymeSoft
{
    partial class frmMenu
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

            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.BackColor = Theme.Fondo;
            this.ClientSize = new Size(1200, 720);
            this.MinimumSize = new Size(1180, 680);
            this.Font = Theme.Cuerpo;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Pymesoft · Inicio";
            this.KeyPreview = true;

            this.sidebar = new Panel();
            this.sidebar.Dock = DockStyle.Left;
            this.sidebar.Width = 244;
            this.sidebar.BackColor = Theme.Superficie;
            this.sidebar.Paint += new PaintEventHandler(this.sidebar_Paint);

            this.sidebarLayout = new TableLayoutPanel();
            this.sidebarLayout.Dock = DockStyle.Fill;
            this.sidebarLayout.BackColor = Color.Transparent;
            this.sidebarLayout.ColumnCount = 1;
            this.sidebarLayout.RowCount = 3;
            this.sidebarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
            this.sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 130F));

            this.brandPanel = new Panel();
            this.brandPanel.Dock = DockStyle.Fill;
            this.brandPanel.BackColor = Color.Transparent;
            this.brandPanel.Padding = new Padding(18, 18, 12, 8);

            this.pbLogo = new PictureBox();
            this.pbLogo.Location = new Point(18, 18);
            this.pbLogo.Size = new Size(42, 42);
            this.pbLogo.BackColor = Color.Transparent;
            this.pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            this.pbLogo.Image = Ui.Logo();

            this.lblMarca = new Label();
            this.lblMarca.AutoSize = false;
            this.lblMarca.Location = new Point(68, 18);
            this.lblMarca.Size = new Size(170, 24);
            this.lblMarca.Font = new Font(Theme.FontName, 14f, FontStyle.Bold);
            this.lblMarca.ForeColor = Theme.Texto;
            this.lblMarca.BackColor = Color.Transparent;
            this.lblMarca.Text = "Pymesoft";

            this.lblMarcaSub = new Label();
            this.lblMarcaSub.AutoSize = false;
            this.lblMarcaSub.Location = new Point(70, 42);
            this.lblMarcaSub.Size = new Size(150, 18);
            this.lblMarcaSub.Font = Theme.Pequena;
            this.lblMarcaSub.ForeColor = Theme.TextoSecundario;
            this.lblMarcaSub.BackColor = Color.Transparent;
            this.lblMarcaSub.Text = "Punto de venta";

            this.brandPanel.Controls.Add(this.lblMarcaSub);
            this.brandPanel.Controls.Add(this.lblMarca);
            this.brandPanel.Controls.Add(this.pbLogo);

            this.navPanel = new FlowLayoutPanel();
            this.navPanel.Dock = DockStyle.Fill;
            this.navPanel.FlowDirection = FlowDirection.TopDown;
            this.navPanel.WrapContents = false;
            this.navPanel.AutoScroll = true;
            this.navPanel.BackColor = Color.Transparent;
            this.navPanel.Padding = new Padding(10, 2, 10, 8);

            this.lblSeccionOperacion = this.CrearEtiquetaSeccion("OPERACIÓN");
            this.btnVentas = this.CrearBotonNav("Ventas", Icons.Ventas, this.btnVentas_Click);
            this.btnClientes = this.CrearBotonNav("Clientes", Icons.Clientes, this.btnClientes_Click);
            this.btnProveedores = this.CrearBotonNav("Proveedores", Icons.Proveedores, this.btnProveedores_Click);
            this.btnArticulos = this.CrearBotonNav("Artículos", Icons.Articulos, this.btnArticulos_Click);
            this.btnUsuarios = this.CrearBotonNav("Usuarios", Icons.Usuarios, this.btnUsuarios_Click);
            this.lblSeccionSistema = this.CrearEtiquetaSeccion("SISTEMA");
            this.btnReportes = this.CrearBotonNav("Reportes", Icons.Reportes, this.btnReportes_Click);
            this.btnReporteClientes = this.CrearBotonNav("Reporte clientes", Icons.Clientes, this.btnReporteClientes_Click);
            this.btnConfig = this.CrearBotonNav("Configuración", Icons.Configuracion, this.btnConfig_Click);
            this.btnInicio = this.CrearBotonNav("Inicio", Icons.Inicio, this.btnInicio_Click);
            this.btnInicio.Active = true;

            this.navPanel.Controls.Add(this.lblSeccionOperacion);
            this.navPanel.Controls.Add(this.btnInicio);
            this.navPanel.Controls.Add(this.btnVentas);
            this.navPanel.Controls.Add(this.btnClientes);
            this.navPanel.Controls.Add(this.btnProveedores);
            this.navPanel.Controls.Add(this.btnArticulos);
            this.navPanel.Controls.Add(this.btnUsuarios);
            this.navPanel.Controls.Add(this.lblSeccionSistema);
            this.navPanel.Controls.Add(this.btnReportes);
            this.navPanel.Controls.Add(this.btnReporteClientes);
            this.navPanel.Controls.Add(this.btnConfig);

            this.bottomPanel = new Panel();
            this.bottomPanel.Dock = DockStyle.Fill;
            this.bottomPanel.BackColor = Color.Transparent;
            this.bottomPanel.Padding = new Padding(14, 4, 14, 10);

            this.btnCalculadora = new UiButton();
            this.btnCalculadora.Kind = UiButtonKind.Ghost;
            this.btnCalculadora.Text = "Calculadora";
            this.btnCalculadora.IconGlyph = Icons.Calculadora;
            this.btnCalculadora.AlinearIzquierda = true;
            this.btnCalculadora.Padding = new Padding(42, 0, 0, 0);
            this.btnCalculadora.Size = new Size(216, 34);
            this.btnCalculadora.Location = new Point(14, 2);
            this.btnCalculadora.TabIndex = 20;
            this.btnCalculadora.Click += new EventHandler(this.btnCalculadora_Click);

            this.btnRespaldo = new UiButton();
            this.btnRespaldo.Kind = UiButtonKind.Ghost;
            this.btnRespaldo.Text = "Respaldar base";
            this.btnRespaldo.IconGlyph = Icons.Respaldo;
            this.btnRespaldo.AlinearIzquierda = true;
            this.btnRespaldo.Padding = new Padding(42, 0, 0, 0);
            this.btnRespaldo.Size = new Size(216, 34);
            this.btnRespaldo.Location = new Point(14, 38);
            this.btnRespaldo.TabIndex = 21;
            this.btnRespaldo.Click += new EventHandler(this.btnRespaldo_Click);

            this.btnSalir = new UiButton();
            this.btnSalir.Kind = UiButtonKind.Danger;
            this.btnSalir.Text = "Salir";
            this.btnSalir.IconGlyph = Icons.Salir;
            this.btnSalir.AlinearIzquierda = true;
            this.btnSalir.Padding = new Padding(42, 0, 0, 0);
            this.btnSalir.Size = new Size(216, 34);
            this.btnSalir.Location = new Point(14, 74);
            this.btnSalir.TabIndex = 22;
            this.btnSalir.Click += new EventHandler(this.btnSalir_Click);

            this.bottomPanel.Controls.Add(this.btnSalir);
            this.bottomPanel.Controls.Add(this.btnRespaldo);
            this.bottomPanel.Controls.Add(this.btnCalculadora);

            this.sidebarLayout.Controls.Add(this.brandPanel, 0, 0);
            this.sidebarLayout.Controls.Add(this.navPanel, 0, 1);
            this.sidebarLayout.Controls.Add(this.bottomPanel, 0, 2);
            this.sidebar.Controls.Add(this.sidebarLayout);

            this.main = new Panel();
            this.main.Dock = DockStyle.Fill;
            this.main.BackColor = Theme.Fondo;
            this.main.Padding = new Padding(24, 14, 24, 20);

            this.topBar = new Panel();
            this.topBar.Dock = DockStyle.Top;
            this.topBar.Height = 74;
            this.topBar.BackColor = Theme.Fondo;

            this.topLayout = new TableLayoutPanel();
            this.topLayout.Dock = DockStyle.Fill;
            this.topLayout.BackColor = Color.Transparent;
            this.topLayout.ColumnCount = 2;
            this.topLayout.RowCount = 1;
            this.topLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.topLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.topLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            this.lblSaludo = new Label();
            this.lblSaludo.AutoSize = true;
            this.lblSaludo.Font = new Font(Theme.FontName, 16f, FontStyle.Bold);
            this.lblSaludo.ForeColor = Theme.Texto;
            this.lblSaludo.BackColor = Color.Transparent;
            this.lblSaludo.Location = new Point(0, 2);
            this.lblSaludo.Text = "Hola";

            this.lblFecha = new Label();
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = Theme.Cuerpo;
            this.lblFecha.ForeColor = Theme.TextoSecundario;
            this.lblFecha.BackColor = Color.Transparent;
            this.lblFecha.Location = new Point(2, 32);
            this.lblFecha.Text = "Hoy";

            this.greetingPanel = new Panel();
            this.greetingPanel.Dock = DockStyle.Fill;
            this.greetingPanel.BackColor = Color.Transparent;
            this.greetingPanel.Controls.Add(this.lblFecha);
            this.greetingPanel.Controls.Add(this.lblSaludo);

            this.userChip = new Panel();
            this.userChip.Size = new Size(238, 50);
            this.userChip.BackColor = Color.Transparent;

            this.avatar = new UiCard();
            this.avatar.Size = new Size(40, 40);
            this.avatar.CornerRadius = 20;
            this.avatar.FillColor = Theme.AzulPastel;
            this.avatar.DrawBorder = false;
            this.avatar.Padding = new Padding(0);
            this.avatar.Location = new Point(0, 5);

            this.lblIniciales = new Label();
            this.lblIniciales.Dock = DockStyle.Fill;
            this.lblIniciales.Font = new Font(Theme.FontName, 10.5f, FontStyle.Bold);
            this.lblIniciales.ForeColor = Theme.AzulProfundo;
            this.lblIniciales.BackColor = Color.Transparent;
            this.lblIniciales.TextAlign = ContentAlignment.MiddleCenter;
            this.lblIniciales.Text = "PS";
            this.avatar.Controls.Add(this.lblIniciales);

            this.lblNombreUsuario = new Label();
            this.lblNombreUsuario.AutoSize = false;
            this.lblNombreUsuario.Location = new Point(50, 6);
            this.lblNombreUsuario.Size = new Size(184, 22);
            this.lblNombreUsuario.Font = Theme.CuerpoBold;
            this.lblNombreUsuario.ForeColor = Theme.Texto;
            this.lblNombreUsuario.BackColor = Color.Transparent;
            this.lblNombreUsuario.Text = "Usuario";

            this.lblRolUsuario = new Label();
            this.lblRolUsuario.AutoSize = false;
            this.lblRolUsuario.Location = new Point(50, 27);
            this.lblRolUsuario.Size = new Size(184, 18);
            this.lblRolUsuario.Font = Theme.Pequena;
            this.lblRolUsuario.ForeColor = Theme.TextoSecundario;
            this.lblRolUsuario.BackColor = Color.Transparent;
            this.lblRolUsuario.Text = "Rol";

            this.userChip.Controls.Add(this.lblRolUsuario);
            this.userChip.Controls.Add(this.lblNombreUsuario);
            this.userChip.Controls.Add(this.avatar);

            this.topLayout.Controls.Add(this.greetingPanel, 0, 0);
            this.topLayout.Controls.Add(this.userChip, 1, 0);
            this.topBar.Controls.Add(this.topLayout);

            this.content = new Panel();
            this.content.Dock = DockStyle.Fill;
            this.content.BackColor = Theme.Fondo;
            this.content.Padding = new Padding(0, 8, 0, 0);

            this.contentLayout = new TableLayoutPanel();
            this.contentLayout.Dock = DockStyle.Fill;
            this.contentLayout.BackColor = Color.Transparent;
            this.contentLayout.ColumnCount = 1;
            this.contentLayout.RowCount = 3;
            this.contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 160F));
            this.contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 196F));
            this.contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 160F));

            this.hero = new UiCard();
            this.hero.Dock = DockStyle.Fill;
            this.hero.FillColor = Theme.SuperficieAzul;
            this.hero.BorderColor = Theme.AzulBorde;
            this.hero.Padding = new Padding(24);
            this.hero.Margin = new Padding(0, 0, 0, 12);

            this.lblHeroTitulo = new Label();
            this.lblHeroTitulo.AutoSize = true;
            this.lblHeroTitulo.Font = new Font(Theme.FontName, 17f, FontStyle.Bold);
            this.lblHeroTitulo.ForeColor = Theme.Texto;
            this.lblHeroTitulo.BackColor = Color.Transparent;
            this.lblHeroTitulo.Location = new Point(26, 24);
            this.lblHeroTitulo.Text = "Tu negocio, de un vistazo";

            this.lblHeroSub = new Label();
            this.lblHeroSub.AutoSize = false;
            this.lblHeroSub.Font = Theme.Cuerpo;
            this.lblHeroSub.ForeColor = Theme.TextoSecundario;
            this.lblHeroSub.BackColor = Color.Transparent;
            this.lblHeroSub.Location = new Point(28, 60);
            this.lblHeroSub.Size = new Size(520, 40);
            this.lblHeroSub.Text = "Selecciona un módulo para comenzar. Pronto tendrás aquí los indicadores clave de tu operación.";

            this.heroActions = new FlowLayoutPanel();
            this.heroActions.FlowDirection = FlowDirection.LeftToRight;
            this.heroActions.WrapContents = false;
            this.heroActions.AutoSize = true;
            this.heroActions.BackColor = Color.Transparent;
            this.heroActions.Location = new Point(28, 102);

            this.btnNuevaVenta = new UiButton();
            this.btnNuevaVenta.Kind = UiButtonKind.Primary;
            this.btnNuevaVenta.Text = "Nueva venta";
            this.btnNuevaVenta.IconGlyph = Icons.Ventas;
            this.btnNuevaVenta.Size = new Size(142, 38);
            this.btnNuevaVenta.Margin = new Padding(0, 0, 10, 0);
            this.btnNuevaVenta.TabIndex = 0;
            this.btnNuevaVenta.Click += new EventHandler(this.btnNuevaVenta_Click);

            this.btnVerReportes = new UiButton();
            this.btnVerReportes.Kind = UiButtonKind.Outline;
            this.btnVerReportes.Text = "Ver reportes";
            this.btnVerReportes.IconGlyph = Icons.Reportes;
            this.btnVerReportes.Size = new Size(142, 38);
            this.btnVerReportes.TabIndex = 1;
            this.btnVerReportes.Click += new EventHandler(this.btnVerReportes_Click);

            this.heroActions.Controls.Add(this.btnNuevaVenta);
            this.heroActions.Controls.Add(this.btnVerReportes);

            this.hero.Controls.Add(this.heroActions);
            this.hero.Controls.Add(this.lblHeroSub);
            this.hero.Controls.Add(this.lblHeroTitulo);

            this.quickHost = new Panel();
            this.quickHost.Dock = DockStyle.Fill;
            this.quickHost.BackColor = Color.Transparent;
            this.quickHost.Margin = new Padding(0, 0, 0, 14);

            this.lblAccesos = new Label();
            this.lblAccesos.Dock = DockStyle.Top;
            this.lblAccesos.Height = 26;
            this.lblAccesos.Font = Theme.Seccion;
            this.lblAccesos.ForeColor = Theme.Texto;
            this.lblAccesos.BackColor = Color.Transparent;
            this.lblAccesos.Text = "Accesos rápidos";

            this.quickGrid = new FlowLayoutPanel();
            this.quickGrid.Dock = DockStyle.Fill;
            this.quickGrid.FlowDirection = FlowDirection.LeftToRight;
            this.quickGrid.WrapContents = false;
            this.quickGrid.AutoScroll = false;
            this.quickGrid.BackColor = Color.Transparent;
            this.quickGrid.Padding = new Padding(0, 4, 0, 0);

            this.cardVentas = this.CrearTarjetaAcceso("Ventas", "Registra una venta y genera el ticket.", Icons.Ventas, this.btnNuevaVenta_Click);
            this.cardClientes = this.CrearTarjetaAcceso("Clientes", "Consulta y actualiza tu cartera.", Icons.Clientes, this.btnClientes_Click);
            this.cardArticulos = this.CrearTarjetaAcceso("Artículos", "Controla precios, stock y proveedores.", Icons.Articulos, this.btnArticulos_Click);
            this.cardUsuarios = this.CrearTarjetaAcceso("Usuarios", "Administra accesos y roles.", Icons.Usuarios, this.btnUsuarios_Click);
            this.quickGrid.Controls.Add(this.cardVentas);
            this.quickGrid.Controls.Add(this.cardClientes);
            this.quickGrid.Controls.Add(this.cardArticulos);
            this.quickGrid.Controls.Add(this.cardUsuarios);

            this.quickHost.Controls.Add(this.quickGrid);
            this.quickHost.Controls.Add(this.lblAccesos);

            this.resumenCard = new UiCard();
            this.resumenCard.Dock = DockStyle.Fill;
            this.resumenCard.Padding = new Padding(20, 14, 20, 14);

            this.lblResumen = new Label();
            this.lblResumen.Dock = DockStyle.Top;
            this.lblResumen.Height = 26;
            this.lblResumen.Font = Theme.Seccion;
            this.lblResumen.ForeColor = Theme.Texto;
            this.lblResumen.BackColor = Color.Transparent;
            this.lblResumen.Text = "Resumen de hoy";

            this.lblResumenPie = new Label();
            this.lblResumenPie.Dock = DockStyle.Bottom;
            this.lblResumenPie.Height = 20;
            this.lblResumenPie.Font = Theme.Pequena;
            this.lblResumenPie.ForeColor = Theme.TextoTenue;
            this.lblResumenPie.BackColor = Color.Transparent;
            this.lblResumenPie.Text = "Los indicadores se actualizan al abrir el menú.";
            this.lblResumenPie.TextAlign = ContentAlignment.MiddleLeft;

            this.statsLayout = new TableLayoutPanel();
            this.statsLayout.Dock = DockStyle.Fill;
            this.statsLayout.BackColor = Color.Transparent;
            this.statsLayout.ColumnCount = 4;
            this.statsLayout.RowCount = 1;
            this.statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.statsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            this.statVentas = this.CrearStat("Ventas de hoy", Icons.Dinero, out this.lblVentasHoy);
            this.statTickets = this.CrearStat("Tickets", Icons.Ventas, out this.lblTicketsHoy);
            this.statDeuda = this.CrearStat("Por cobrar", Icons.Credito, out this.lblPorCobrar);
            this.statStock = this.CrearStat("Stock bajo", Icons.Advertencia, out this.lblStockBajo);
            this.statsLayout.Controls.Add(this.statVentas, 0, 0);
            this.statsLayout.Controls.Add(this.statTickets, 1, 0);
            this.statsLayout.Controls.Add(this.statDeuda, 2, 0);
            this.statsLayout.Controls.Add(this.statStock, 3, 0);

            this.resumenCard.Controls.Add(this.statsLayout);
            this.resumenCard.Controls.Add(this.lblResumenPie);
            this.resumenCard.Controls.Add(this.lblResumen);

            this.contentLayout.Controls.Add(this.hero, 0, 0);
            this.contentLayout.Controls.Add(this.quickHost, 0, 1);
            this.contentLayout.Controls.Add(this.resumenCard, 0, 2);
            this.content.Controls.Add(this.contentLayout);

            this.main.Controls.Add(this.content);
            this.main.Controls.Add(this.topBar);

            this.Controls.Add(this.main);
            this.Controls.Add(this.sidebar);

            this.Load += new EventHandler(this.frmMenu_Load);
            this.ResumeLayout(false);
        }

        private Label CrearEtiquetaSeccion(string texto)
        {
            Label label = new Label();
            label.AutoSize = false;
            label.Width = 216;
            label.Height = 24;
            label.Font = Theme.Pequena;
            label.ForeColor = Theme.TextoTenue;
            label.BackColor = Color.Transparent;
            label.Margin = new Padding(8, 10, 0, 2);
            label.Text = texto;
            return label;
        }

        private UiButton CrearBotonNav(string texto, string icono, EventHandler click)
        {
            UiButton boton = new UiButton();
            boton.Kind = UiButtonKind.Nav;
            boton.Text = texto;
            boton.IconGlyph = icono;
            boton.AlinearIzquierda = true;
            boton.Padding = new Padding(44, 0, 0, 0);
            boton.Size = new Size(216, 40);
            boton.Margin = new Padding(0, 0, 0, 2);
            boton.TabIndex = 1;
            boton.Click += click;
            return boton;
        }

        private UiCard CrearTarjetaAcceso(string titulo, string descripcion, string icono, EventHandler click)
        {
            UiCard card = new UiCard();
            card.Size = new Size(205, 146);
            card.Margin = new Padding(0, 0, 12, 0);
            card.Padding = new Padding(16);
            card.FillColor = Theme.Superficie;

            UiCard iconCard = new UiCard();
            iconCard.Size = new Size(36, 36);
            iconCard.CornerRadius = 18;
            iconCard.FillColor = Theme.SuperficieAzul;
            iconCard.DrawBorder = false;
            iconCard.Padding = new Padding(0);
            iconCard.Location = new Point(16, 14);

            Label iconLabel = new Label();
            iconLabel.Dock = DockStyle.Fill;
            iconLabel.Font = Theme.IconoGrande;
            iconLabel.ForeColor = Theme.AzulTexto;
            iconLabel.BackColor = Color.Transparent;
            iconLabel.TextAlign = ContentAlignment.MiddleCenter;
            iconLabel.Text = icono;
            iconCard.Controls.Add(iconLabel);

            Label title = new Label();
            title.AutoSize = false;
            title.Location = new Point(16, 56);
            title.Size = new Size(173, 22);
            title.Font = new Font(Theme.FontName, 10.5f, FontStyle.Bold);
            title.ForeColor = Theme.Texto;
            title.BackColor = Color.Transparent;
            title.Text = titulo;

            Label description = new Label();
            description.AutoSize = false;
            description.Location = new Point(16, 78);
            description.Size = new Size(173, 30);
            description.Font = Theme.Pequena;
            description.ForeColor = Theme.TextoSecundario;
            description.BackColor = Color.Transparent;
            description.Text = descripcion;

            UiButton open = new UiButton();
            open.Kind = UiButtonKind.Ghost;
            open.Text = "Abrir";
            open.IconGlyph = Icons.Siguiente;
            open.AlinearIzquierda = true;
            open.Padding = new Padding(8, 0, 0, 0);
            open.Size = new Size(86, 28);
            open.Location = new Point(108, 108);
            open.TabIndex = 0;
            open.Click += click;

            card.Controls.Add(open);
            card.Controls.Add(description);
            card.Controls.Add(title);
            card.Controls.Add(iconCard);
            return card;
        }

        private UiCard CrearStat(string titulo, string icono, out Label valor)
        {
            UiCard card = new UiCard();
            card.Dock = DockStyle.Top;
            card.Height = 82;
            card.FillColor = Theme.Fondo;
            card.BorderColor = Theme.Borde;
            card.Padding = new Padding(14, 10, 14, 10);
            card.Margin = new Padding(0, 0, 10, 0);

            Label iconLabel = new Label();
            iconLabel.AutoSize = false;
            iconLabel.Location = new Point(14, 10);
            iconLabel.Size = new Size(22, 22);
            iconLabel.Font = Theme.Icono;
            iconLabel.ForeColor = Theme.AzulTexto;
            iconLabel.BackColor = Color.Transparent;
            iconLabel.Text = icono;

            valor = new Label();
            valor.AutoSize = false;
            valor.Location = new Point(40, 6);
            valor.Size = new Size(150, 28);
            valor.Font = new Font(Theme.FontName, 15f, FontStyle.Bold);
            valor.ForeColor = Theme.Texto;
            valor.BackColor = Color.Transparent;
            valor.Text = "—";

            Label caption = new Label();
            caption.AutoSize = false;
            caption.Location = new Point(40, 36);
            caption.Size = new Size(150, 18);
            caption.Font = Theme.Pequena;
            caption.ForeColor = Theme.TextoSecundario;
            caption.BackColor = Color.Transparent;
            caption.Text = titulo;

            card.Controls.Add(caption);
            card.Controls.Add(valor);
            card.Controls.Add(iconLabel);
            return card;
        }

        private void sidebar_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(Theme.Borde, 1f))
                e.Graphics.DrawLine(pen, sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height);
        }

        private Panel sidebar;
        private TableLayoutPanel sidebarLayout;
        private Panel brandPanel;
        private Panel bottomPanel;
        private FlowLayoutPanel navPanel;
        private PictureBox pbLogo;
        private Label lblMarca;
        private Label lblMarcaSub;
        private Label lblSeccionOperacion;
        private Label lblSeccionSistema;
        private UiButton btnInicio;
        private UiButton btnVentas;
        private UiButton btnClientes;
        private UiButton btnProveedores;
        private UiButton btnArticulos;
        private UiButton btnUsuarios;
        private UiButton btnReportes;
        private UiButton btnReporteClientes;
        private UiButton btnConfig;
        private UiButton btnCalculadora;
        private UiButton btnRespaldo;
        private UiButton btnSalir;

        private Panel main;
        private Panel topBar;
        private TableLayoutPanel topLayout;
        private Panel greetingPanel;
        private Label lblSaludo;
        private Label lblFecha;
        private Panel userChip;
        private UiCard avatar;
        private Label lblIniciales;
        private Label lblNombreUsuario;
        private Label lblRolUsuario;

        private Panel content;
        private TableLayoutPanel contentLayout;
        private UiCard hero;
        private Label lblHeroTitulo;
        private Label lblHeroSub;
        private FlowLayoutPanel heroActions;
        private UiButton btnNuevaVenta;
        private UiButton btnVerReportes;
        private Panel quickHost;
        private Label lblAccesos;
        private FlowLayoutPanel quickGrid;
        private UiCard cardVentas;
        private UiCard cardClientes;
        private UiCard cardArticulos;
        private UiCard cardUsuarios;
        private UiCard resumenCard;
        private Label lblResumen;
        private Label lblResumenPie;
        private TableLayoutPanel statsLayout;
        private UiCard statVentas;
        private UiCard statTickets;
        private UiCard statDeuda;
        private UiCard statStock;
        private Label lblVentasHoy;
        private Label lblTicketsHoy;
        private Label lblPorCobrar;
        private Label lblStockBajo;
    }
}
