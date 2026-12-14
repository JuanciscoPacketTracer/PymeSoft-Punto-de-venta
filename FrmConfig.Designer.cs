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

            this.lblConexionTitulo = new Label();
            this.lblConexionTitulo.AutoSize = true;
            this.lblConexionTitulo.Text = "Conexión MySQL";
            this.lblConexionTitulo.Font = Theme.Seccion;
            this.lblConexionTitulo.ForeColor = Theme.Texto;
            this.lblConexionTitulo.BackColor = Color.Transparent;
            this.lblConexionSub = new Label();
            this.lblConexionSub.AutoSize = true;
            this.lblConexionSub.Text = "Datos que utiliza la aplicación para leer y guardar la información.";
            this.lblConexionSub.Font = Theme.Cuerpo;
            this.lblConexionSub.ForeColor = Theme.TextoSecundario;
            this.lblConexionSub.BackColor = Color.Transparent;

            this.txtServidor = new UiTextBox();
            this.txtServidor.PlaceholderText = "Servidor";
            this.txtServidor.Dock = DockStyle.Fill;
            this.txtServidor.ReadOnly = true;
            this.txtServidor.Margin = new Padding(0, 0, 0, 6);
            this.txtServidor.Height = 40;
            this.txtBaseDatos = new UiTextBox();
            this.txtBaseDatos.PlaceholderText = "Base de datos";
            this.txtBaseDatos.Dock = DockStyle.Fill;
            this.txtBaseDatos.ReadOnly = true;
            this.txtBaseDatos.Margin = new Padding(0, 0, 0, 6);
            this.txtBaseDatos.Height = 40;
            this.txtUsuario = new UiTextBox();
            this.txtUsuario.PlaceholderText = "Usuario";
            this.txtUsuario.Dock = DockStyle.Fill;
            this.txtUsuario.ReadOnly = true;
            this.txtUsuario.Margin = new Padding(0, 0, 0, 6);
            this.txtUsuario.Height = 40;
            this.txtClave = new UiTextBox();
            this.txtClave.PlaceholderText = "Contraseña";
            this.txtClave.Dock = DockStyle.Fill;
            this.txtClave.ReadOnly = true;
            this.txtClave.Margin = new Padding(0, 0, 0, 6);
            this.txtClave.Height = 40;

            this.lblServidor = new Label();
            this.lblServidor.AutoSize = true;
            this.lblServidor.Text = "SERVIDOR";
            this.lblServidor.Font = Theme.Etiqueta;
            this.lblServidor.ForeColor = Theme.TextoSecundario;
            this.lblServidor.BackColor = Color.Transparent;
            this.lblBaseDatos = new Label();
            this.lblBaseDatos.AutoSize = true;
            this.lblBaseDatos.Text = "BASE DE DATOS";
            this.lblBaseDatos.Font = Theme.Etiqueta;
            this.lblBaseDatos.ForeColor = Theme.TextoSecundario;
            this.lblBaseDatos.BackColor = Color.Transparent;
            this.lblUsuario = new Label();
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Text = "USUARIO";
            this.lblUsuario.Font = Theme.Etiqueta;
            this.lblUsuario.ForeColor = Theme.TextoSecundario;
            this.lblUsuario.BackColor = Color.Transparent;
            this.lblClave = new Label();
            this.lblClave.AutoSize = true;
            this.lblClave.Text = "CONTRASEÑA";
            this.lblClave.Font = Theme.Etiqueta;
            this.lblClave.ForeColor = Theme.TextoSecundario;
            this.lblClave.BackColor = Color.Transparent;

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

            this.lblProductoTitulo = new Label();
            this.lblProductoTitulo.AutoSize = true;
            this.lblProductoTitulo.Text = "Identidad del producto";
            this.lblProductoTitulo.Font = Theme.Seccion;
            this.lblProductoTitulo.ForeColor = Theme.Texto;
            this.lblProductoTitulo.BackColor = Color.Transparent;
            this.lblProductoSub = new Label();
            this.lblProductoSub.AutoSize = true;
            this.lblProductoSub.Text = "Nombre, icono y tres colores principales de la aplicación.";
            this.lblProductoSub.Font = Theme.Cuerpo;
            this.lblProductoSub.ForeColor = Theme.TextoSecundario;
            this.lblProductoSub.BackColor = Color.Transparent;

            this.lblNombreProducto = new Label();
            this.lblNombreProducto.AutoSize = true;
            this.lblNombreProducto.Text = "NOMBRE DEL PRODUCTO";
            this.lblNombreProducto.Font = Theme.Etiqueta;
            this.lblNombreProducto.ForeColor = Theme.TextoSecundario;
            this.lblNombreProducto.BackColor = Color.Transparent;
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

            this.lblColoresTitulo = new Label();
            this.lblColoresTitulo.AutoSize = true;
            this.lblColoresTitulo.Text = "Colores principales";
            this.lblColoresTitulo.Font = Theme.Seccion;
            this.lblColoresTitulo.ForeColor = Theme.Texto;
            this.lblColoresTitulo.BackColor = Color.Transparent;

            this.filaPrimario = new TableLayoutPanel();
            this.filaPrimario.Dock = DockStyle.Fill;
            this.filaPrimario.BackColor = Color.Transparent;
            this.filaPrimario.ColumnCount = 4;
            this.filaPrimario.RowCount = 1;
            this.filaPrimario.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 48F));
            this.filaPrimario.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.filaPrimario.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76F));
            this.filaPrimario.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 94F));
            this.filaPrimario.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.filaPrimario.Margin = new Padding(0);
            this.cardPrimario = new UiCard();
            this.cardPrimario.Dock = DockStyle.Fill;
            this.cardPrimario.Margin = new Padding(0, 4, 8, 4);
            this.cardPrimario.CornerRadius = 8;
            this.cardPrimario.DrawBorder = true;
            this.lblColorPrimario = new Label();
            this.lblColorPrimario.AutoSize = true;
            this.lblColorPrimario.Text = "Primario";
            this.lblColorPrimario.Font = Theme.Etiqueta;
            this.lblColorPrimario.ForeColor = Theme.TextoSecundario;
            this.lblColorPrimario.BackColor = Color.Transparent;
            this.lblColorPrimario.Dock = DockStyle.Fill;
            this.lblColorPrimario.TextAlign = ContentAlignment.MiddleLeft;
            this.lblColorPrimario.Margin = new Padding(0);
            this.hexPrimario = new Label();
            this.hexPrimario.AutoSize = false;
            this.hexPrimario.Dock = DockStyle.Fill;
            this.hexPrimario.Font = Theme.CuerpoBold;
            this.hexPrimario.ForeColor = Theme.Texto;
            this.hexPrimario.BackColor = Color.Transparent;
            this.hexPrimario.TextAlign = ContentAlignment.MiddleLeft;
            this.hexPrimario.Margin = new Padding(0);
            this.btnPrimario = new UiButton();
            this.btnPrimario.Kind = UiButtonKind.Outline;
            this.btnPrimario.Text = "Elegir RGB";
            this.btnPrimario.Dock = DockStyle.Fill;
            this.btnPrimario.Margin = new Padding(4, 4, 0, 4);
            this.btnPrimario.TabIndex = 4;
            this.btnPrimario.Click += new EventHandler(this.btnPrimario_Click);
            this.filaPrimario.Controls.Add(this.cardPrimario, 0, 0);
            this.filaPrimario.Controls.Add(this.lblColorPrimario, 1, 0);
            this.filaPrimario.Controls.Add(this.hexPrimario, 2, 0);
            this.filaPrimario.Controls.Add(this.btnPrimario, 3, 0);

            this.filaSecundario = new TableLayoutPanel();
            this.filaSecundario.Dock = DockStyle.Fill;
            this.filaSecundario.BackColor = Color.Transparent;
            this.filaSecundario.ColumnCount = 4;
            this.filaSecundario.RowCount = 1;
            this.filaSecundario.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 48F));
            this.filaSecundario.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.filaSecundario.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76F));
            this.filaSecundario.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 94F));
            this.filaSecundario.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.filaSecundario.Margin = new Padding(0);
            this.cardSecundario = new UiCard();
            this.cardSecundario.Dock = DockStyle.Fill;
            this.cardSecundario.Margin = new Padding(0, 4, 8, 4);
            this.cardSecundario.CornerRadius = 8;
            this.cardSecundario.DrawBorder = true;
            this.lblColorSecundario = new Label();
            this.lblColorSecundario.AutoSize = true;
            this.lblColorSecundario.Text = "Secundario";
            this.lblColorSecundario.Font = Theme.Etiqueta;
            this.lblColorSecundario.ForeColor = Theme.TextoSecundario;
            this.lblColorSecundario.BackColor = Color.Transparent;
            this.lblColorSecundario.Dock = DockStyle.Fill;
            this.lblColorSecundario.TextAlign = ContentAlignment.MiddleLeft;
            this.lblColorSecundario.Margin = new Padding(0);
            this.hexSecundario = new Label();
            this.hexSecundario.AutoSize = false;
            this.hexSecundario.Dock = DockStyle.Fill;
            this.hexSecundario.Font = Theme.CuerpoBold;
            this.hexSecundario.ForeColor = Theme.Texto;
            this.hexSecundario.BackColor = Color.Transparent;
            this.hexSecundario.TextAlign = ContentAlignment.MiddleLeft;
            this.hexSecundario.Margin = new Padding(0);
            this.btnSecundario = new UiButton();
            this.btnSecundario.Kind = UiButtonKind.Outline;
            this.btnSecundario.Text = "Elegir RGB";
            this.btnSecundario.Dock = DockStyle.Fill;
            this.btnSecundario.Margin = new Padding(4, 4, 0, 4);
            this.btnSecundario.TabIndex = 5;
            this.btnSecundario.Click += new EventHandler(this.btnSecundario_Click);
            this.filaSecundario.Controls.Add(this.cardSecundario, 0, 0);
            this.filaSecundario.Controls.Add(this.lblColorSecundario, 1, 0);
            this.filaSecundario.Controls.Add(this.hexSecundario, 2, 0);
            this.filaSecundario.Controls.Add(this.btnSecundario, 3, 0);

            this.filaAcento = new TableLayoutPanel();
            this.filaAcento.Dock = DockStyle.Fill;
            this.filaAcento.BackColor = Color.Transparent;
            this.filaAcento.ColumnCount = 4;
            this.filaAcento.RowCount = 1;
            this.filaAcento.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 48F));
            this.filaAcento.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.filaAcento.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76F));
            this.filaAcento.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 94F));
            this.filaAcento.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.filaAcento.Margin = new Padding(0);
            this.cardAcento = new UiCard();
            this.cardAcento.Dock = DockStyle.Fill;
            this.cardAcento.Margin = new Padding(0, 4, 8, 4);
            this.cardAcento.CornerRadius = 8;
            this.cardAcento.DrawBorder = true;
            this.lblColorAcento = new Label();
            this.lblColorAcento.AutoSize = true;
            this.lblColorAcento.Text = "Acento";
            this.lblColorAcento.Font = Theme.Etiqueta;
            this.lblColorAcento.ForeColor = Theme.TextoSecundario;
            this.lblColorAcento.BackColor = Color.Transparent;
            this.lblColorAcento.Dock = DockStyle.Fill;
            this.lblColorAcento.TextAlign = ContentAlignment.MiddleLeft;
            this.lblColorAcento.Margin = new Padding(0);
            this.hexAcento = new Label();
            this.hexAcento.AutoSize = false;
            this.hexAcento.Dock = DockStyle.Fill;
            this.hexAcento.Font = Theme.CuerpoBold;
            this.hexAcento.ForeColor = Theme.Texto;
            this.hexAcento.BackColor = Color.Transparent;
            this.hexAcento.TextAlign = ContentAlignment.MiddleLeft;
            this.hexAcento.Margin = new Padding(0);
            this.btnAcento = new UiButton();
            this.btnAcento.Kind = UiButtonKind.Outline;
            this.btnAcento.Text = "Elegir RGB";
            this.btnAcento.Dock = DockStyle.Fill;
            this.btnAcento.Margin = new Padding(4, 4, 0, 4);
            this.btnAcento.TabIndex = 6;
            this.btnAcento.Click += new EventHandler(this.btnAcento_Click);
            this.filaAcento.Controls.Add(this.cardAcento, 0, 0);
            this.filaAcento.Controls.Add(this.lblColorAcento, 1, 0);
            this.filaAcento.Controls.Add(this.hexAcento, 2, 0);
            this.filaAcento.Controls.Add(this.btnAcento, 3, 0);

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

        private TableLayoutPanel root;
        private TableLayoutPanel conexionLayout;
        private TableLayoutPanel productoLayout;
        private TableLayoutPanel iconoLayout;
        private TableLayoutPanel filaPrimario;
        private Label lblColorPrimario;
        private Label lblColorSecundario;
        private Label lblColorAcento;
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
