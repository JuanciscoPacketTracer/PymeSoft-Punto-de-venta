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
            this.filtrosLayout.ColumnCount = 4;
            this.filtrosLayout.RowCount = 2;
            this.filtrosLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.filtrosLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250F));
            this.filtrosLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
            this.filtrosLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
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
            this.btnExportar.Text = "Exportar CSV";
            this.btnExportar.IconGlyph = Icons.Guardar;
            this.btnExportar.Margin = new Padding(0);
            this.btnExportar.TabIndex = 3;
            this.btnExportar.Click += new EventHandler(this.btnExportar_Click);

            this.filtrosLayout.Controls.Add(this.lblBuscar, 0, 0);
            this.filtrosLayout.Controls.Add(this.lblProveedor, 1, 0);
            this.filtrosLayout.Controls.Add(this.txtBuscar, 0, 1);
            this.filtrosLayout.Controls.Add(this.cbProveedor, 1, 1);
            this.filtrosLayout.Controls.Add(this.btnActualizar, 2, 1);
            this.filtrosLayout.Controls.Add(this.btnExportar, 3, 1);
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
            this.Content.Controls.Add(this.root);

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
        private DataGridView dgReporte;
    }
}
