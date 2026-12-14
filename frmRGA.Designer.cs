using System;
using System.Drawing;
using System.Windows.Forms;
using PymeSoft.UI;
using PymeSoft.UI.Controls;

namespace PymeSoft
{
    partial class frmRGA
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

            this.ClientSize = new Size(1100, 680);
            this.MinimumSize = new Size(1000, 640);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new SizeF(96F, 96F);

            this.root = new TableLayoutPanel();
            this.root.Dock = DockStyle.Fill;
            this.root.BackColor = Color.Transparent;
            this.root.ColumnCount = 1;
            this.root.RowCount = 2;
            this.root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.root.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
            this.root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            this.cardFiltros = new UiCard();
            this.cardFiltros.Dock = DockStyle.Fill;
            this.cardFiltros.Padding = new Padding(18, 12, 18, 12);
            this.cardFiltros.Margin = new Padding(0, 0, 0, 14);

            this.filtrosLayout = new TableLayoutPanel();
            this.filtrosLayout.Dock = DockStyle.Fill;
            this.filtrosLayout.BackColor = Color.Transparent;
            this.filtrosLayout.ColumnCount = 5;
            this.filtrosLayout.RowCount = 2;
            this.filtrosLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.filtrosLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
            this.filtrosLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
            this.filtrosLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
            this.filtrosLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
            this.filtrosLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.filtrosLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));

                        this.lblBuscar = new Label();
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Text = "BUSCAR";
            this.lblBuscar.Font = Theme.Etiqueta;
            this.lblBuscar.ForeColor = Theme.TextoSecundario;
            this.lblBuscar.BackColor = Color.Transparent;
            this.lblBuscar.Margin = new Padding(0, 0, 10, 4);
                        this.lblProveedor = new Label();
            this.lblProveedor.AutoSize = true;
            this.lblProveedor.Text = "PROVEEDOR";
            this.lblProveedor.Font = Theme.Etiqueta;
            this.lblProveedor.ForeColor = Theme.TextoSecundario;
            this.lblProveedor.BackColor = Color.Transparent;
            this.lblProveedor.Margin = new Padding(0, 0, 10, 4);

            this.txtBuscar = new UiTextBox();
            this.txtBuscar.Dock = DockStyle.Fill;
            this.txtBuscar.Margin = new Padding(0, 0, 10, 0);
            this.txtBuscar.PlaceholderText = "Código, descripción o proveedor...";
            this.txtBuscar.IconGlyph = Icons.Buscar;
            this.txtBuscar.TabIndex = 0;
            this.txtBuscar.TextChanged += new EventHandler(this.txtBuscar_TextChanged);

            this.cbProveedor = new UiComboBox();
            this.cbProveedor.Dock = DockStyle.Fill;
            this.cbProveedor.Margin = new Padding(0, 0, 10, 0);
            this.cbProveedor.TabIndex = 1;
            this.cbProveedor.SelectedIndexChanged += new EventHandler(this.cbProveedor_SelectedIndexChanged);

            this.btnActualizar = new UiButton();
            this.btnActualizar.Dock = DockStyle.Fill;
            this.btnActualizar.Kind = UiButtonKind.Outline;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.IconGlyph = Icons.Actualizar;
            this.btnActualizar.Margin = new Padding(0, 0, 8, 0);
            this.btnActualizar.TabIndex = 2;
            this.btnActualizar.Click += new EventHandler(this.btnActualizar_Click);

            this.btnExportar = new UiButton();
            this.btnExportar.Dock = DockStyle.Fill;
            this.btnExportar.Kind = UiButtonKind.Primary;
            this.btnExportar.Text = "CSV";
            this.btnExportar.IconGlyph = Icons.Guardar;
            this.btnExportar.Margin = new Padding(0, 0, 6, 0);
            this.btnExportar.TabIndex = 3;
            this.btnExportar.Click += new EventHandler(this.btnExportar_Click);

            this.btnPdf = new UiButton();
            this.btnPdf.Dock = DockStyle.Fill;
            this.btnPdf.Kind = UiButtonKind.Accent;
            this.btnPdf.Text = "PDF";
            this.btnPdf.IconGlyph = Icons.Imprimir;
            this.btnPdf.Margin = new Padding(0);
            this.btnPdf.TabIndex = 4;
            this.btnPdf.Click += new EventHandler(this.btnPdf_Click);

            this.filtrosLayout.Controls.Add(this.lblBuscar, 0, 0);
            this.filtrosLayout.Controls.Add(this.lblProveedor, 1, 0);
            this.filtrosLayout.Controls.Add(this.txtBuscar, 0, 1);
            this.filtrosLayout.Controls.Add(this.cbProveedor, 1, 1);
            this.filtrosLayout.Controls.Add(this.btnActualizar, 2, 1);
            this.filtrosLayout.Controls.Add(this.btnExportar, 3, 1);
            this.filtrosLayout.Controls.Add(this.btnPdf, 4, 1);
            this.cardFiltros.Controls.Add(this.filtrosLayout);

            this.cardReporte = new UiCard();
            this.cardReporte.Dock = DockStyle.Fill;
            this.cardReporte.Padding = new Padding(18, 12, 18, 18);
            this.cardReporte.Margin = new Padding(0);

            this.reporteLayout = new TableLayoutPanel();
            this.reporteLayout.Dock = DockStyle.Fill;
            this.reporteLayout.BackColor = Color.Transparent;
            this.reporteLayout.ColumnCount = 1;
            this.reporteLayout.RowCount = 2;
            this.reporteLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.reporteLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            this.reporteLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            this.reporteHeader = new TableLayoutPanel();
            this.reporteHeader.Dock = DockStyle.Fill;
            this.reporteHeader.BackColor = Color.Transparent;
            this.reporteHeader.ColumnCount = 2;
            this.reporteHeader.RowCount = 1;
            this.reporteHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.reporteHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            this.lblReporteTitulo = new Label();
            this.lblReporteTitulo.Dock = DockStyle.Fill;
            this.lblReporteTitulo.Font = Theme.Seccion;
            this.lblReporteTitulo.ForeColor = Theme.Texto;
            this.lblReporteTitulo.BackColor = Color.Transparent;
            this.lblReporteTitulo.Text = "Reporte general de artículos";
            this.lblReporteTitulo.TextAlign = ContentAlignment.MiddleLeft;

            this.lblResumen = new Label();
            this.lblResumen.AutoSize = true;
            this.lblResumen.Font = Theme.Pequena;
            this.lblResumen.ForeColor = Theme.TextoSecundario;
            this.lblResumen.BackColor = Color.Transparent;
            this.lblResumen.Margin = new Padding(0, 0, 0, 0);
            this.lblResumen.Text = "0 artículos";

            this.reporteHeader.Controls.Add(this.lblReporteTitulo, 0, 0);
            this.reporteHeader.Controls.Add(this.lblResumen, 1, 0);

            this.dgReporte = new DataGridView();
            this.dgReporte.Dock = DockStyle.Fill;
            this.dgReporte.Margin = new Padding(0, 8, 0, 0);
            this.dgReporte.TabIndex = 4;

            this.reporteLayout.Controls.Add(this.reporteHeader, 0, 0);
            this.reporteLayout.Controls.Add(this.dgReporte, 0, 1);
            this.cardReporte.Controls.Add(this.reporteLayout);

            this.root.Controls.Add(this.cardFiltros, 0, 0);
            this.root.Controls.Add(this.cardReporte, 0, 1);

            this.tabs = new TabControl();
            this.tabs.Dock = DockStyle.Fill;
            this.tabs.Font = Theme.Cuerpo;
            this.tabs.BackColor = Theme.Fondo;
            this.tabReporte = new TabPage("Reporte de artículos");
            this.tabReporte.BackColor = Theme.Fondo;
            this.tabReporte.Padding = new Padding(0);
            this.tabReporte.Controls.Add(this.root);

            this.tabReposicion = new TabPage("Productos a restablecer");
            this.tabReposicion.BackColor = Theme.Fondo;
            this.tabReposicion.Padding = new Padding(0);

            this.cardReposicion = new UiCard();
            this.cardReposicion.Dock = DockStyle.Fill;
            this.cardReposicion.Padding = new Padding(18, 14, 18, 18);
            this.cardReposicion.Margin = new Padding(0);

            this.reposicionLayout = new TableLayoutPanel();
            this.reposicionLayout.Dock = DockStyle.Fill;
            this.reposicionLayout.BackColor = Color.Transparent;
            this.reposicionLayout.ColumnCount = 1;
            this.reposicionLayout.RowCount = 3;
            this.reposicionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.reposicionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            this.reposicionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.reposicionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));

            this.repoTop = new TableLayoutPanel();
            this.repoTop.Dock = DockStyle.Fill;
            this.repoTop.BackColor = Color.Transparent;
            this.repoTop.ColumnCount = 3;
            this.repoTop.RowCount = 1;
            this.repoTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.repoTop.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.repoTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 124F));
            this.repoTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            this.lblRepoInfo = new Label();
            this.lblRepoInfo.Dock = DockStyle.Fill;
            this.lblRepoInfo.Font = Theme.Cuerpo;
            this.lblRepoInfo.ForeColor = Theme.TextoSecundario;
            this.lblRepoInfo.BackColor = Color.Transparent;
            this.lblRepoInfo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblRepoInfo.Text = "Selecciona un producto, indica la cantidad y agrega existencias.";

            this.chkSoloBajo = new UiCheckBox();
            this.chkSoloBajo.Text = "Solo bajo mínimo";
            this.chkSoloBajo.Checked = true;
            this.chkSoloBajo.AutoSize = false;
            this.chkSoloBajo.Size = new Size(150, 26);
            this.chkSoloBajo.Margin = new Padding(10, 10, 10, 0);
            this.chkSoloBajo.TabIndex = 5;
            this.chkSoloBajo.CheckedChanged += new EventHandler(this.chkSoloBajo_CheckedChanged);

            this.btnRecargarRepo = new UiButton();
            this.btnRecargarRepo.Dock = DockStyle.Fill;
            this.btnRecargarRepo.Kind = UiButtonKind.Outline;
            this.btnRecargarRepo.Text = "Actualizar";
            this.btnRecargarRepo.IconGlyph = Icons.Actualizar;
            this.btnRecargarRepo.Margin = new Padding(0, 4, 0, 4);
            this.btnRecargarRepo.TabIndex = 6;
            this.btnRecargarRepo.Click += new EventHandler(this.btnRecargarRepo_Click);

            this.repoTop.Controls.Add(this.lblRepoInfo, 0, 0);
            this.repoTop.Controls.Add(this.chkSoloBajo, 1, 0);
            this.repoTop.Controls.Add(this.btnRecargarRepo, 2, 0);

            this.dgReposicion = new DataGridView();
            this.dgReposicion.Dock = DockStyle.Fill;
            this.dgReposicion.Margin = new Padding(0, 4, 0, 8);
            this.dgReposicion.TabIndex = 7;
            this.dgReposicion.SelectionChanged += new EventHandler(this.dgReposicion_SelectionChanged);

            this.repoBottom = new TableLayoutPanel();
            this.repoBottom.Dock = DockStyle.Fill;
            this.repoBottom.BackColor = Color.Transparent;
            this.repoBottom.ColumnCount = 3;
            this.repoBottom.RowCount = 1;
            this.repoBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.repoBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            this.repoBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
            this.repoBottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            this.lblRepoSeleccion = new Label();
            this.lblRepoSeleccion.Dock = DockStyle.Fill;
            this.lblRepoSeleccion.Font = Theme.Pequena;
            this.lblRepoSeleccion.ForeColor = Theme.TextoSecundario;
            this.lblRepoSeleccion.BackColor = Color.Transparent;
            this.lblRepoSeleccion.TextAlign = ContentAlignment.MiddleLeft;
            this.lblRepoSeleccion.Text = "Selecciona un producto de la lista.";

            this.txtRepoCantidad = new UiTextBox();
            this.txtRepoCantidad.PlaceholderText = "Cantidad";
            this.txtRepoCantidad.Dock = DockStyle.Fill;
            this.txtRepoCantidad.Margin = new Padding(8, 7, 8, 7);
            this.txtRepoCantidad.TabIndex = 8;
            this.txtRepoCantidad.KeyPress += new KeyPressEventHandler(this.txtRepoCantidad_KeyPress);

            this.btnReponer = new UiButton();
            this.btnReponer.Dock = DockStyle.Fill;
            this.btnReponer.Kind = UiButtonKind.Primary;
            this.btnReponer.Text = "Agregar existencias";
            this.btnReponer.IconGlyph = Icons.Agregar;
            this.btnReponer.Margin = new Padding(0, 7, 0, 7);
            this.btnReponer.TabIndex = 9;
            this.btnReponer.Click += new EventHandler(this.btnReponer_Click);

            this.repoBottom.Controls.Add(this.lblRepoSeleccion, 0, 0);
            this.repoBottom.Controls.Add(this.txtRepoCantidad, 1, 0);
            this.repoBottom.Controls.Add(this.btnReponer, 2, 0);

            this.reposicionLayout.Controls.Add(this.repoTop, 0, 0);
            this.reposicionLayout.Controls.Add(this.dgReposicion, 0, 1);
            this.reposicionLayout.Controls.Add(this.repoBottom, 0, 2);
            this.cardReposicion.Controls.Add(this.reposicionLayout);
            this.tabReposicion.Controls.Add(this.cardReposicion);
            this.tabs.TabPages.Add(this.tabReporte);
            this.tabs.TabPages.Add(this.tabReposicion);

            this.Content.Controls.Add(this.tabs);

            this.Load += new EventHandler(this.frmRGA_Load);
            this.FormClosing += new FormClosingEventHandler(this.frmRGA_FormClosing);

            this.ResumeLayout(false);
        }

        private TableLayoutPanel root;
        private TableLayoutPanel filtrosLayout;
        private TableLayoutPanel reporteLayout;
        private TableLayoutPanel reporteHeader;
        private UiCard cardFiltros;
        private UiCard cardReporte;
        private Label lblBuscar;
        private Label lblProveedor;
        private Label lblReporteTitulo;
        private Label lblResumen;
        private UiTextBox txtBuscar;
        private UiComboBox cbProveedor;
        private UiButton btnActualizar;
        private UiButton btnExportar;
        private UiButton btnPdf;
        private DataGridView dgReporte;
        private TabControl tabs;
        private TabPage tabReporte;
        private TabPage tabReposicion;
        private UiCard cardReposicion;
        private TableLayoutPanel reposicionLayout;
        private TableLayoutPanel repoTop;
        private TableLayoutPanel repoBottom;
        private Label lblRepoInfo;
        private Label lblRepoSeleccion;
        private UiCheckBox chkSoloBajo;
        private UiTextBox txtRepoCantidad;
        private UiButton btnRecargarRepo;
        private UiButton btnReponer;
        private DataGridView dgReposicion;
    }
}
