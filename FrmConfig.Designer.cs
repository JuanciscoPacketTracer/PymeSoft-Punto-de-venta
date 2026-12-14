using System;
using System.Drawing;
using System.Windows.Forms;
using PymeSoft.UI;
using PymeSoft.UI.Controls;

namespace PymeSoft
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
            this.root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            this.root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            this.root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // ------------------------------------------------------------
            // Conexión
            // ------------------------------------------------------------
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
            this.conexionLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.conexionLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.conexionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 12F));
            this.conexionLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.conexionLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.conexionLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.conexionLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.conexionLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.conexionLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.conexionLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.conexionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            this.conexionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            this.conexionLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.conexionLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.conexionLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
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
            this.lblNota.Text = "La conexión se configura en ClsServidor.cs. Desde aquí puedes comprobarla.";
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

            // ------------------------------------------------------------
            // Identidad del producto
            // ------------------------------------------------------------
            this.cardProducto = new UiCard();
            this.cardProducto.Dock = DockStyle.Fill;
            this.cardProducto.Padding = new Padding(24);
            this.cardProducto.Margin = new Padding(12, 0, 0, 0);
            this.cardProducto.AutoScroll = true;

            this.productoLayout = new TableLayoutPanel();
            this.productoLayout.Dock = DockStyle.Top;
            this.productoLayout.AutoSize = true;
            this.productoLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.productoLayout.BackColor = Color.Transparent;
            this.productoLayout.ColumnCount = 1;
            this.productoLayout.RowCount = 16;
            this.productoLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.productoLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.productoLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.productoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));
            this.productoLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.productoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            this.productoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            this.productoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 108F));
            this.productoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            this.productoLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.productoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            this.productoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            this.productoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            this.productoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            this.productoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            this.productoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            this.productoLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.productoLayout.RowStyles[15] = new RowStyle(SizeType.Percent, 100F);

            this.lblProductoTitulo = Ui.Seccion("Identidad del producto");
            this.lblProductoTitulo.Margin = new Padding(0);
            this.lblProductoSub = Ui.Subtitulo("Nombre, icono y tres colores principales de la aplicación.");
            this.lblProductoSub.Margin = new Padding(0, 4, 0, 0);

            this.lblNombreProducto = this.CrearEtiqueta("NOMBRE DEL PRODUCTO");
            this.txtNombreProducto = new UiTextBox();
            this.txtNombreProducto.PlaceholderText = "Pymesoft";
            this.txtNombreProducto.Dock = DockStyle.Fill;
            this.txtNombreProducto.Margin = new Padding(0, 0, 0, 6);
            this.txtNombreProducto.TabIndex = 1;
            this.txtNombreProducto.TextChanged += new EventHandler(this.txtNombreProducto_TextChanged);

            this.iconoLayout = new TableLayoutPanel();
            this.iconoLayout.Dock = DockStyle.Fill;
            this.iconoLayout.BackColor = Color.Transparent;
            this.iconoLayout.ColumnCount = 2;
            this.iconoLayout.RowCount = 3;
            this.iconoLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            this.iconoLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.iconoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            this.iconoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            this.iconoLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            this.cardIcono = new UiCard();
            this.cardIcono.Dock = DockStyle.Fill;
            this.cardIcono.Margin = new Padding(0, 0, 12, 0);
            this.cardIcono.Padding = new Padding(6);
            this.cardIcono.CornerRadius = 12;

            this.pbIcono = new PictureBox();
            this.pbIcono.Dock = DockStyle.Fill;
            this.pbIcono.BackColor = Theme.Superficie;
            this.pbIcono.SizeMode = PictureBoxSizeMode.Zoom;
            this.cardIcono.Controls.Add(this.pbIcono);

            this.btnElegirIcono = new UiButton();
            this.btnElegirIcono.Kind = UiButtonKind.Outline;
            this.btnElegirIcono.Text = "Elegir icono";
            this.btnElegirIcono.IconGlyph = Icons.Articulos;
            this.btnElegirIcono.Dock = DockStyle.Fill;
            this.btnElegirIcono.Margin = new Padding(0, 0, 0, 6);
            this.btnElegirIcono.TabIndex = 2;
            this.btnElegirIcono.Click += new EventHandler(this.btnElegirIcono_Click);

            this.btnQuitarIcono = new UiButton();
            this.btnQuitarIcono.Kind = UiButtonKind.Ghost;
            this.btnQuitarIcono.Text = "Quitar icono";
            this.btnQuitarIcono.IconGlyph = Icons.Eliminar;
            this.btnQuitarIcono.Dock = DockStyle.Fill;
            this.btnQuitarIcono.Margin = new Padding(0, 0, 0, 4);
            this.btnQuitarIcono.TabIndex = 3;
            this.btnQuitarIcono.Click += new EventHandler(this.btnQuitarIcono_Click);

            this.lblIconoNota = new Label();
            this.lblIconoNota.AutoSize = false;
            this.lblIconoNota.Dock = DockStyle.Fill;
            this.lblIconoNota.Font = Theme.Pequena;
            this.lblIconoNota.ForeColor = Theme.TextoTenue;
            this.lblIconoNota.BackColor = Color.Transparent;
            this.lblIconoNota.TextAlign = ContentAlignment.MiddleLeft;
            this.lblIconoNota.Text = "PNG, JPG, BMP o ICO.";

            this.iconoLayout.Controls.Add(this.cardIcono, 0, 0);
            this.iconoLayout.SetRowSpan(this.cardIcono, 3);
            this.iconoLayout.Controls.Add(this.btnElegirIcono, 1, 0);
            this.iconoLayout.Controls.Add(this.btnQuitarIcono, 1, 1);
            this.iconoLayout.Controls.Add(this.lblIconoNota, 1, 2);

            this.lblColoresTitulo = Ui.Seccion("Colores principales");
            this.lblColoresTitulo.Margin = new Padding(0, 0, 0, 4);

            this.filaPrimario = this.CrearFilaColor("Primario", out this.cardPrimario,
                out this.hexPrimario, out this.btnPrimario, 4);
            this.filaSecundario = this.CrearFilaColor("Secundario", out this.cardSecundario,
                out this.hexSecundario, out this.btnSecundario, 5);
            this.filaAcento = this.CrearFilaColor("Acento", out this.cardAcento,
                out this.hexAcento, out this.btnAcento, 6);

            this.lblEstadoConfig = new Label();
            this.lblEstadoConfig.AutoSize = false;
            this.lblEstadoConfig.Dock = DockStyle.Fill;
            this.lblEstadoConfig.Font = Theme.Pequena;
            this.lblEstadoConfig.ForeColor = Theme.TextoSecundario;
            this.lblEstadoConfig.BackColor = Color.Transparent;
            this.lblEstadoConfig.TextAlign = ContentAlignment.MiddleLeft;
            this.lblEstadoConfig.Text = "Los cambios se aplican al volver al menú.";

            this.botonesLayout = new FlowLayoutPanel();
            this.botonesLayout.Dock = DockStyle.Fill;
            this.botonesLayout.FlowDirection = FlowDirection.RightToLeft;
            this.botonesLayout.WrapContents = false;
            this.botonesLayout.BackColor = Color.Transparent;
            this.botonesLayout.Margin = new Padding(0);

            this.btnGuardarConfig = new UiButton();
            this.btnGuardarConfig.Kind = UiButtonKind.Primary;
            this.btnGuardarConfig.Text = "Guardar cambios";
            this.btnGuardarConfig.IconGlyph = Icons.Guardar;
            this.btnGuardarConfig.Size = new Size(150, 38);
            this.btnGuardarConfig.Margin = new Padding(8, 4, 0, 0);
            this.btnGuardarConfig.TabIndex = 7;
            this.btnGuardarConfig.Click += new EventHandler(this.btnGuardarConfig_Click);

            this.btnRestablecer = new UiButton();
            this.btnRestablecer.Kind = UiButtonKind.Ghost;
            this.btnRestablecer.Text = "Restablecer";
            this.btnRestablecer.IconGlyph = Icons.Actualizar;
            this.btnRestablecer.Size = new Size(120, 38);
            this.btnRestablecer.Margin = new Padding(0, 4, 0, 0);
            this.btnRestablecer.TabIndex = 8;
            this.btnRestablecer.Click += new EventHandler(this.btnRestablecer_Click);

            this.botonesLayout.Controls.Add(this.btnGuardarConfig);
            this.botonesLayout.Controls.Add(this.btnRestablecer);

            this.lblConfigNota = new Label();
            this.lblConfigNota.AutoSize = false;
            this.lblConfigNota.Dock = DockStyle.Fill;
            this.lblConfigNota.Font = Theme.Pequena;
            this.lblConfigNota.ForeColor = Theme.TextoTenue;
            this.lblConfigNota.BackColor = Color.Transparent;
            this.lblConfigNota.Text = "Nombre y colores se guardan en la base; el icono se copia a AppData.";
            this.lblConfigNota.TextAlign = ContentAlignment.TopLeft;

            this.productoLayout.Controls.Add(this.lblProductoTitulo, 0, 0);
            this.productoLayout.Controls.Add(this.lblProductoSub, 0, 1);
            this.productoLayout.Controls.Add(this.lblNombreProducto, 0, 3);
            this.productoLayout.Controls.Add(this.txtNombreProducto, 0, 4);
            this.productoLayout.Controls.Add(this.iconoLayout, 0, 6);
            this.productoLayout.Controls.Add(this.lblColoresTitulo, 0, 8);
            this.productoLayout.Controls.Add(this.filaPrimario, 0, 9);
            this.productoLayout.Controls.Add(this.filaSecundario, 0, 10);
            this.productoLayout.Controls.Add(this.filaAcento, 0, 11);
            this.productoLayout.Controls.Add(this.lblEstadoConfig, 0, 13);
            this.productoLayout.Controls.Add(this.botonesLayout, 0, 14);
            this.productoLayout.Controls.Add(this.lblConfigNota, 0, 15);
            this.cardProducto.Controls.Add(this.productoLayout);

            this.root.Controls.Add(this.cardConexion, 0, 0);
            this.root.Controls.Add(this.cardProducto, 1, 0);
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

        private TableLayoutPanel CrearFilaColor(string nombre, out UiCard swatch,
            out Label hex, out UiButton boton, int tabIndex)
        {
            TableLayoutPanel fila = new TableLayoutPanel();
            fila.Dock = DockStyle.Fill;
            fila.BackColor = Color.Transparent;
            fila.ColumnCount = 4;
            fila.RowCount = 1;
            fila.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 48F));
            fila.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            fila.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76F));
            fila.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 94F));
            fila.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            fila.Margin = new Padding(0);

            swatch = new UiCard();
            swatch.Dock = DockStyle.Fill;
            swatch.Margin = new Padding(0, 4, 8, 4);
            swatch.CornerRadius = 8;
            swatch.DrawBorder = true;

            Label etiqueta = Ui.Etiqueta(nombre);
            etiqueta.Dock = DockStyle.Fill;
            etiqueta.TextAlign = ContentAlignment.MiddleLeft;
            etiqueta.Margin = new Padding(0);

            hex = new Label();
            hex.AutoSize = false;
            hex.Dock = DockStyle.Fill;
            hex.Font = Theme.CuerpoBold;
            hex.ForeColor = Theme.Texto;
            hex.BackColor = Color.Transparent;
            hex.TextAlign = ContentAlignment.MiddleLeft;
            hex.Margin = new Padding(0);

            boton = new UiButton();
            boton.Kind = UiButtonKind.Outline;
            boton.Text = "Elegir RGB";
            boton.Dock = DockStyle.Fill;
            boton.Margin = new Padding(4, 4, 0, 4);
            boton.TabIndex = tabIndex;
            boton.Click += delegate { this.ElegirColor(nombre); };

            fila.Controls.Add(swatch, 0, 0);
            fila.Controls.Add(etiqueta, 1, 0);
            fila.Controls.Add(hex, 2, 0);
            fila.Controls.Add(boton, 3, 0);
            return fila;
        }

        private TableLayoutPanel root;
        private TableLayoutPanel conexionLayout;
        private TableLayoutPanel productoLayout;
        private TableLayoutPanel iconoLayout;
        private TableLayoutPanel filaPrimario;
        private TableLayoutPanel filaSecundario;
        private TableLayoutPanel filaAcento;
        private FlowLayoutPanel botonesLayout;
        private UiCard cardConexion;
        private UiCard cardProducto;
        private UiCard cardIcono;
        private UiCard cardPrimario;
        private UiCard cardSecundario;
        private UiCard cardAcento;
        private Label lblConexionTitulo;
        private Label lblConexionSub;
        private Label lblServidor;
        private Label lblBaseDatos;
        private Label lblUsuario;
        private Label lblClave;
        private Label lblEstado;
        private Label lblNota;
        private Label lblProductoTitulo;
        private Label lblProductoSub;
        private Label lblNombreProducto;
        private Label lblColoresTitulo;
        private Label lblIconoNota;
        private Label lblEstadoConfig;
        private Label lblConfigNota;
        private Label hexPrimario;
        private Label hexSecundario;
        private Label hexAcento;
        private UiTextBox txtServidor;
        private UiTextBox txtBaseDatos;
        private UiTextBox txtUsuario;
        private UiTextBox txtClave;
        private UiTextBox txtNombreProducto;
        private PictureBox pbIcono;
        private UiButton btnProbar;
        private UiButton btnElegirIcono;
        private UiButton btnQuitarIcono;
        private UiButton btnPrimario;
        private UiButton btnSecundario;
        private UiButton btnAcento;
        private UiButton btnGuardarConfig;
        private UiButton btnRestablecer;
    }
}
