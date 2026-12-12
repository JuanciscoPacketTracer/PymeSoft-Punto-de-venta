using System;
using System.Drawing;
using System.Windows.Forms;
using PymeSoftJuan.UI;
using PymeSoftJuan.UI.Controls;

namespace PymeSoftJuan
{
    partial class FrmConfig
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

            this.ClientSize = new Size(1000, 700);
            this.MinimumSize = new Size(940, 660);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new SizeF(96F, 96F);

            this.root = new TableLayoutPanel();
            this.root.Dock = DockStyle.Fill;
            this.root.BackColor = Color.Transparent;
            this.root.ColumnCount = 2;
            this.root.RowCount = 1;
            this.root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            this.cardConexion = new UiCard();
            this.cardConexion.Dock = DockStyle.Fill;
            this.cardConexion.Padding = new Padding(24);
            this.cardConexion.Margin = new Padding(0, 0, 12, 0);

            this.conexionLayout = new TableLayoutPanel();
            this.conexionLayout.Dock = DockStyle.Fill;
            this.conexionLayout.BackColor = Color.Transparent;
            this.conexionLayout.ColumnCount = 1;
            this.conexionLayout.RowCount = 15;
            this.conexionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int i = 0; i < 15; i++)
                this.conexionLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.conexionLayout.RowStyles[2] = new RowStyle(SizeType.Absolute, 12F);
            this.conexionLayout.RowStyles[10] = new RowStyle(SizeType.Absolute, 26F);
            this.conexionLayout.RowStyles[11] = new RowStyle(SizeType.Absolute, 40F);
            this.conexionLayout.RowStyles[12] = new RowStyle(SizeType.Percent, 100F);
            this.conexionLayout.RowStyles[13] = new RowStyle(SizeType.Absolute, 42F);
            this.conexionLayout.RowStyles[14] = new RowStyle(SizeType.Absolute, 20F);

            this.lblConexionTitulo = Ui.Seccion("Conexión MySQL");
            this.lblConexionTitulo.Margin = new Padding(0);
            this.lblConexionSub = Ui.Subtitulo("Datos que utiliza la aplicación para leer y guardar la información.");
            this.lblConexionSub.Margin = new Padding(0, 4, 0, 0);

            this.txtServidor = this.CrearCampo("Servidor");
            this.txtBaseDatos = this.CrearCampo("Base de datos");
            this.txtUsuario = this.CrearCampo("Usuario");
            this.txtClave = this.CrearCampo("Contraseña");

            this.lblServidor = this.CrearEtiqueta("SERVIDOR");
            this.lblBaseDatos = this.CrearEtiqueta("BASE DE DATOS");
            this.lblUsuario = this.CrearEtiqueta("USUARIO");
            this.lblClave = this.CrearEtiqueta("CONTRASEÑA");

            this.lblEstado = new Label();
            this.lblEstado.AutoSize = false;
            this.lblEstado.Dock = DockStyle.Fill;
            this.lblEstado.Font = Theme.Pequena;
            this.lblEstado.ForeColor = Theme.TextoSecundario;
            this.lblEstado.BackColor = Color.Transparent;
            this.lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            this.lblEstado.Text = "Sin comprobar.";

            this.lblNota = new Label();
            this.lblNota.AutoSize = false;
            this.lblNota.Dock = DockStyle.Fill;
            this.lblNota.Font = Theme.Pequena;
            this.lblNota.ForeColor = Theme.TextoTenue;
            this.lblNota.BackColor = Color.Transparent;
            this.lblNota.Text = "La edición de la conexión estará disponible en una siguiente versión. Por ahora se configura en ClsServidor.cs.";
            this.lblNota.TextAlign = ContentAlignment.MiddleLeft;

            this.btnProbar = new UiButton();
            this.btnProbar.Dock = DockStyle.Fill;
            this.btnProbar.Kind = UiButtonKind.Primary;
            this.btnProbar.Text = "Probar conexión";
            this.btnProbar.IconGlyph = Icons.Actualizar;
            this.btnProbar.Margin = new Padding(0, 4, 0, 4);
            this.btnProbar.TabIndex = 0;
            this.btnProbar.Click += new EventHandler(this.btnProbar_Click);

            this.conexionLayout.Controls.Add(this.lblConexionTitulo, 0, 0);
            this.conexionLayout.Controls.Add(this.lblConexionSub, 0, 1);
            this.conexionLayout.Controls.Add(this.lblServidor, 0, 3);
            this.conexionLayout.Controls.Add(this.txtServidor, 0, 4);
            this.conexionLayout.Controls.Add(this.lblBaseDatos, 0, 5);
            this.conexionLayout.Controls.Add(this.txtBaseDatos, 0, 6);
            this.conexionLayout.Controls.Add(this.lblUsuario, 0, 7);
            this.conexionLayout.Controls.Add(this.txtUsuario, 0, 8);
            this.conexionLayout.Controls.Add(this.lblClave, 0, 9);
            this.conexionLayout.Controls.Add(this.txtClave, 0, 10);
            this.conexionLayout.Controls.Add(this.lblEstado, 0, 11);
            this.conexionLayout.Controls.Add(this.lblNota, 0, 12);
            this.conexionLayout.Controls.Add(this.btnProbar, 0, 13);
            this.cardConexion.Controls.Add(this.conexionLayout);

            this.rightColumn = new TableLayoutPanel();
            this.rightColumn.Dock = DockStyle.Fill;
            this.rightColumn.BackColor = Color.Transparent;
            this.rightColumn.ColumnCount = 1;
            this.rightColumn.RowCount = 2;
            this.rightColumn.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.rightColumn.RowStyles.Add(new RowStyle(SizeType.Absolute, 300F));
            this.rightColumn.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            this.cardIdentidad = new UiCard();
            this.cardIdentidad.Dock = DockStyle.Fill;
            this.cardIdentidad.Padding = new Padding(24);
            this.cardIdentidad.Margin = new Padding(12, 0, 0, 12);

            this.identidadLayout = new TableLayoutPanel();
            this.identidadLayout.Dock = DockStyle.Fill;
            this.identidadLayout.BackColor = Color.Transparent;
            this.identidadLayout.ColumnCount = 1;
            this.identidadLayout.RowCount = 8;
            this.identidadLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.identidadLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.identidadLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.identidadLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 12F));
            this.identidadLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            this.identidadLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            this.identidadLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 16F));
            this.identidadLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            this.identidadLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            this.lblIdentidadTitulo = Ui.Seccion("Identidad visual");
            this.lblIdentidadTitulo.Margin = new Padding(0);
            this.lblIdentidadSub = Ui.Subtitulo("Azul y amarillo pastel, con superficies claras y controles redondeados.");
            this.lblIdentidadSub.Margin = new Padding(0, 4, 0, 0);

            this.swatches = new FlowLayoutPanel();
            this.swatches.Dock = DockStyle.Fill;
            this.swatches.BackColor = Color.Transparent;
            this.swatches.FlowDirection = FlowDirection.LeftToRight;
            this.swatches.WrapContents = false;
            this.swatches.Margin = new Padding(0);
            this.swatches.Controls.Add(this.CrearSwatch(Theme.AzulPastel, "Azul pastel"));
            this.swatches.Controls.Add(this.CrearSwatch(Theme.AmarilloPastel, "Amarillo pastel"));
            this.swatches.Controls.Add(this.CrearSwatch(Theme.SuperficieAzul, "Superficie"));

            this.lblFuente = new Label();
            this.lblFuente.AutoSize = false;
            this.lblFuente.Dock = DockStyle.Fill;
            this.lblFuente.Font = new Font(Theme.FontName, 16f, FontStyle.Bold);
            this.lblFuente.ForeColor = Theme.Texto;
            this.lblFuente.BackColor = Color.Transparent;
            this.lblFuente.Text = "Segoe UI · títulos y cuerpo";
            this.lblFuente.TextAlign = ContentAlignment.MiddleLeft;
            this.lblFuente.Height = 40;

            this.lblIdentidadNota = new Label();
            this.lblIdentidadNota.AutoSize = false;
            this.lblIdentidadNota.Dock = DockStyle.Fill;
            this.lblIdentidadNota.Font = Theme.Cuerpo;
            this.lblIdentidadNota.ForeColor = Theme.TextoSecundario;
            this.lblIdentidadNota.BackColor = Color.Transparent;
            this.lblIdentidadNota.Text = "Los colores y las fuentes se centralizan en la clase Theme. Los controles UiButton, UiTextBox, UiComboBox y UiCard aplican el estilo.";
            this.lblIdentidadNota.TextAlign = ContentAlignment.TopLeft;
            this.lblIdentidadNota.Height = 56;

            this.identidadLayout.Controls.Add(this.lblIdentidadTitulo, 0, 0);
            this.identidadLayout.Controls.Add(this.lblIdentidadSub, 0, 1);
            this.identidadLayout.Controls.Add(this.swatches, 0, 3);
            this.identidadLayout.Controls.Add(this.lblFuente, 0, 4);
            this.identidadLayout.Controls.Add(this.lblIdentidadNota, 0, 6);
            this.cardIdentidad.Controls.Add(this.identidadLayout);

            this.cardAcerca = new UiCard();
            this.cardAcerca.Dock = DockStyle.Fill;
            this.cardAcerca.Padding = new Padding(24);
            this.cardAcerca.Margin = new Padding(12, 0, 0, 0);

            this.acercaLayout = new TableLayoutPanel();
            this.acercaLayout.Dock = DockStyle.Fill;
            this.acercaLayout.BackColor = Color.Transparent;
            this.acercaLayout.ColumnCount = 1;
            this.acercaLayout.RowCount = 6;
            this.acercaLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int i = 0; i < 6; i++)
                this.acercaLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            this.lblAcercaTitulo = Ui.Seccion("Acerca de PymeSoft");
            this.lblAcercaTitulo.Margin = new Padding(0);
            this.lblAcercaVersion = Ui.Subtitulo("Punto de venta para pequeñas y medianas empresas.");
            this.lblAcercaVersion.Margin = new Padding(0, 4, 0, 12);
            this.lblAcerca1 = this.CrearLineaAcerca("Versión 1.0 · 2026");
            this.lblAcerca2 = this.CrearLineaAcerca("Proyecto iniciado en 2024 en Ingeniería de Software I y II.");
            this.lblAcerca3 = this.CrearLineaAcerca("Retomado en 2026 con el alcance de KPIs para la toma de decisiones.");
            this.lblAcerca4 = this.CrearLineaAcerca("Desarrollado en C# con Windows Forms y MySQL.");

            this.acercaLayout.Controls.Add(this.lblAcercaTitulo, 0, 0);
            this.acercaLayout.Controls.Add(this.lblAcercaVersion, 0, 1);
            this.acercaLayout.Controls.Add(this.lblAcerca1, 0, 2);
            this.acercaLayout.Controls.Add(this.lblAcerca2, 0, 3);
            this.acercaLayout.Controls.Add(this.lblAcerca3, 0, 4);
            this.acercaLayout.Controls.Add(this.lblAcerca4, 0, 5);
            this.cardAcerca.Controls.Add(this.acercaLayout);

            this.rightColumn.Controls.Add(this.cardIdentidad, 0, 0);
            this.rightColumn.Controls.Add(this.cardAcerca, 0, 1);

            this.root.Controls.Add(this.cardConexion, 0, 0);
            this.root.Controls.Add(this.rightColumn, 1, 0);
            this.Content.Controls.Add(this.root);

            this.Load += new EventHandler(this.FrmConfig_Load);
            this.FormClosing += new FormClosingEventHandler(this.FrmConfig_FormClosing);

            this.ResumeLayout(false);
        }

        private Label CrearEtiqueta(string texto)
        {
            Label etiqueta = Ui.Etiqueta(texto);
            etiqueta.Margin = new Padding(0, 0, 0, 4);
            return etiqueta;
        }

        private UiTextBox CrearCampo(string placeholder)
        {
            UiTextBox campo = new UiTextBox();
            campo.PlaceholderText = placeholder;
            campo.Dock = DockStyle.Fill;
            campo.ReadOnly = true;
            campo.Margin = new Padding(0, 0, 0, 6);
            campo.Height = 40;
            return campo;
        }

        private Label CrearLineaAcerca(string texto)
        {
            Label label = Ui.Texto(texto, Theme.Cuerpo, Theme.TextoSecundario);
            label.Margin = new Padding(0, 0, 0, 6);
            return label;
        }

        private UiCard CrearSwatch(Color color, string nombre)
        {
            UiCard swatch = new UiCard();
            swatch.Size = new Size(72, 54);
            swatch.FillColor = color;
            swatch.DrawBorder = true;
            swatch.BorderColor = Theme.Borde;
            swatch.CornerRadius = 12;
            swatch.Padding = new Padding(0);
            swatch.Margin = new Padding(0, 0, 10, 0);

            Label label = new Label();
            label.Dock = DockStyle.Fill;
            label.Font = Theme.Pequena;
            label.ForeColor = Theme.Texto;
            label.BackColor = Color.Transparent;
            label.TextAlign = ContentAlignment.MiddleCenter;
            label.Text = nombre;
            swatch.Controls.Add(label);
            return swatch;
        }

        private TableLayoutPanel root;
        private TableLayoutPanel conexionLayout;
        private TableLayoutPanel identidadLayout;
        private TableLayoutPanel acercaLayout;
        private TableLayoutPanel rightColumn;
        private UiCard cardConexion;
        private UiCard cardIdentidad;
        private UiCard cardAcerca;
        private Label lblConexionTitulo;
        private Label lblConexionSub;
        private Label lblServidor;
        private Label lblBaseDatos;
        private Label lblUsuario;
        private Label lblClave;
        private Label lblEstado;
        private Label lblNota;
        private Label lblIdentidadTitulo;
        private Label lblIdentidadSub;
        private Label lblFuente;
        private Label lblIdentidadNota;
        private Label lblAcercaTitulo;
        private Label lblAcercaVersion;
        private Label lblAcerca1;
        private Label lblAcerca2;
        private Label lblAcerca3;
        private Label lblAcerca4;
        private UiTextBox txtServidor;
        private UiTextBox txtBaseDatos;
        private UiTextBox txtUsuario;
        private UiTextBox txtClave;
        private FlowLayoutPanel swatches;
        private UiButton btnProbar;
    }
}
