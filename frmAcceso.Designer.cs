using System;
using System.Drawing;
using System.Windows.Forms;
using PymeSoftJuan.UI;
using PymeSoftJuan.UI.Controls;

namespace PymeSoftJuan
{
    partial class FrmAcceso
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
            this.ClientSize = new Size(880, 560);
            this.Font = Theme.Cuerpo;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "PymeSoft · Acceso";
            this.KeyPreview = true;

            this.panelMarca = new Panel();
            this.panelMarca.Dock = DockStyle.Left;
            this.panelMarca.Width = 360;
            this.panelMarca.BackColor = Theme.AzulPastel;
            this.panelMarca.Paint += new PaintEventHandler(this.panelMarca_Paint);

            this.pbLogo = new PictureBox();
            this.pbLogo.Location = new Point(120, 70);
            this.pbLogo.Size = new Size(120, 120);
            this.pbLogo.BackColor = Color.Transparent;
            this.pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            this.pbLogo.Image = Ui.Logo();

            this.lblMarca = new Label();
            this.lblMarca.AutoSize = false;
            this.lblMarca.Location = new Point(40, 212);
            this.lblMarca.Size = new Size(280, 44);
            this.lblMarca.Font = Theme.Marca;
            this.lblMarca.ForeColor = Theme.AzulProfundo;
            this.lblMarca.BackColor = Color.Transparent;
            this.lblMarca.TextAlign = ContentAlignment.MiddleCenter;
            this.lblMarca.Text = "PymeSoft";

            this.lblMarcaSub = new Label();
            this.lblMarcaSub.AutoSize = false;
            this.lblMarcaSub.Location = new Point(40, 260);
            this.lblMarcaSub.Size = new Size(280, 24);
            this.lblMarcaSub.Font = new Font(Theme.FontName, 11.5f, FontStyle.Regular);
            this.lblMarcaSub.ForeColor = Theme.AzulTexto;
            this.lblMarcaSub.BackColor = Color.Transparent;
            this.lblMarcaSub.TextAlign = ContentAlignment.MiddleCenter;
            this.lblMarcaSub.Text = "Punto de venta";

            this.lblTagline = new Label();
            this.lblTagline.AutoSize = false;
            this.lblTagline.Location = new Point(40, 404);
            this.lblTagline.Size = new Size(280, 64);
            this.lblTagline.Font = new Font(Theme.FontName, 10.5f, FontStyle.Regular);
            this.lblTagline.ForeColor = Theme.AzulProfundo;
            this.lblTagline.BackColor = Color.Transparent;
            this.lblTagline.TextAlign = ContentAlignment.MiddleCenter;
            this.lblTagline.Text = "Catálogos, ventas y tickets\npara tu negocio.";

            this.lblPieMarca = new Label();
            this.lblPieMarca.AutoSize = false;
            this.lblPieMarca.Location = new Point(40, 512);
            this.lblPieMarca.Size = new Size(280, 20);
            this.lblPieMarca.Font = Theme.Pequena;
            this.lblPieMarca.ForeColor = Theme.AzulTexto;
            this.lblPieMarca.BackColor = Color.Transparent;
            this.lblPieMarca.TextAlign = ContentAlignment.MiddleCenter;
            this.lblPieMarca.Text = "PymeSoft · 2026";

            this.panelMarca.Controls.Add(this.lblPieMarca);
            this.panelMarca.Controls.Add(this.lblTagline);
            this.panelMarca.Controls.Add(this.lblMarcaSub);
            this.panelMarca.Controls.Add(this.lblMarca);
            this.panelMarca.Controls.Add(this.pbLogo);

            this.panelDerecho = new Panel();
            this.panelDerecho.Dock = DockStyle.Fill;
            this.panelDerecho.BackColor = Theme.Fondo;
            this.panelDerecho.Padding = new Padding(54, 56, 54, 56);

            this.cardAcceso = new UiCard();
            this.cardAcceso.Dock = DockStyle.Fill;
            this.cardAcceso.Padding = new Padding(32);
            this.cardAcceso.FillColor = Theme.Superficie;
            this.cardAcceso.CornerRadius = 22;
            this.cardAcceso.TabIndex = 0;

            this.formulario = new TableLayoutPanel();
            this.formulario.Dock = DockStyle.Fill;
            this.formulario.BackColor = Color.Transparent;
            this.formulario.ColumnCount = 1;
            this.formulario.RowCount = 12;
            this.formulario.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.formulario.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formulario.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formulario.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            this.formulario.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formulario.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            this.formulario.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));
            this.formulario.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formulario.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            this.formulario.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            this.formulario.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.formulario.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            this.formulario.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.formulario.TabIndex = 0;

            this.lblBienvenido = new Label();
            this.lblBienvenido.AutoSize = true;
            this.lblBienvenido.Font = Theme.TituloGrande;
            this.lblBienvenido.ForeColor = Theme.Texto;
            this.lblBienvenido.BackColor = Color.Transparent;
            this.lblBienvenido.Margin = new Padding(0);
            this.lblBienvenido.Text = "Bienvenido";

            this.lblIndicacion = new Label();
            this.lblIndicacion.AutoSize = true;
            this.lblIndicacion.Font = Theme.Cuerpo;
            this.lblIndicacion.ForeColor = Theme.TextoSecundario;
            this.lblIndicacion.BackColor = Color.Transparent;
            this.lblIndicacion.Margin = new Padding(0, 5, 0, 0);
            this.lblIndicacion.Text = "Ingresa con tu cuenta para continuar.";

            this.lblUsuario = new Label();
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Font = Theme.Etiqueta;
            this.lblUsuario.ForeColor = Theme.TextoSecundario;
            this.lblUsuario.BackColor = Color.Transparent;
            this.lblUsuario.Margin = new Padding(0, 0, 0, 5);
            this.lblUsuario.Text = "USUARIO";

            this.tbusuario = new UiTextBox();
            this.tbusuario.Dock = DockStyle.Fill;
            this.tbusuario.Margin = new Padding(0, 0, 0, 0);
            this.tbusuario.PlaceholderText = "Escribe tu usuario";
            this.tbusuario.IconGlyph = Icons.Usuario;
            this.tbusuario.TabIndex = 0;
            this.tbusuario.TextChanged += new EventHandler(this.credenciales_TextChanged);
            this.tbusuario.KeyPress += new KeyPressEventHandler(this.tbusuario_KeyPress);

            this.lblContrasena = new Label();
            this.lblContrasena.AutoSize = true;
            this.lblContrasena.Font = Theme.Etiqueta;
            this.lblContrasena.ForeColor = Theme.TextoSecundario;
            this.lblContrasena.BackColor = Color.Transparent;
            this.lblContrasena.Margin = new Padding(0, 0, 0, 5);
            this.lblContrasena.Text = "CONTRASEÑA";

            this.tbcontraseña = new UiTextBox();
            this.tbcontraseña.Dock = DockStyle.Fill;
            this.tbcontraseña.Margin = new Padding(0);
            this.tbcontraseña.PlaceholderText = "Escribe tu contraseña";
            this.tbcontraseña.IconGlyph = Icons.Candado;
            this.tbcontraseña.PasswordChar = '●';
            this.tbcontraseña.TabIndex = 1;
            this.tbcontraseña.TextChanged += new EventHandler(this.credenciales_TextChanged);
            this.tbcontraseña.KeyPress += new KeyPressEventHandler(this.tbcontraseña_KeyPress);

            this.lblError = new Label();
            this.lblError.AutoSize = false;
            this.lblError.Dock = DockStyle.Fill;
            this.lblError.Font = Theme.Pequena;
            this.lblError.ForeColor = Theme.PeligroTexto;
            this.lblError.BackColor = Color.Transparent;
            this.lblError.Margin = new Padding(0, 4, 0, 0);
            this.lblError.TextAlign = ContentAlignment.MiddleLeft;
            this.lblError.Visible = false;

            this.btnaccesar = new UiButton();
            this.btnaccesar.Dock = DockStyle.Fill;
            this.btnaccesar.Margin = new Padding(0, 8, 0, 0);
            this.btnaccesar.Kind = UiButtonKind.Primary;
            this.btnaccesar.Text = "Ingresar";
            this.btnaccesar.IconGlyph = Icons.Siguiente;
            this.btnaccesar.Font = Theme.CuerpoBold;
            this.btnaccesar.TabIndex = 2;
            this.btnaccesar.Enabled = false;
            this.btnaccesar.Click += new EventHandler(this.btnaccesar_Click);

            this.lblPie = new Label();
            this.lblPie.AutoSize = true;
            this.lblPie.Dock = DockStyle.Fill;
            this.lblPie.Font = Theme.Pequena;
            this.lblPie.ForeColor = Theme.TextoTenue;
            this.lblPie.BackColor = Color.Transparent;
            this.lblPie.Margin = new Padding(0, 12, 0, 0);
            this.lblPie.TextAlign = ContentAlignment.MiddleCenter;
            this.lblPie.Text = "Sistema de punto de venta para PyMEs";

            this.formulario.Controls.Add(this.lblBienvenido, 0, 0);
            this.formulario.Controls.Add(this.lblIndicacion, 0, 1);
            this.formulario.Controls.Add(this.lblUsuario, 0, 3);
            this.formulario.Controls.Add(this.tbusuario, 0, 4);
            this.formulario.Controls.Add(this.lblContrasena, 0, 6);
            this.formulario.Controls.Add(this.tbcontraseña, 0, 7);
            this.formulario.Controls.Add(this.lblError, 0, 8);
            this.formulario.Controls.Add(this.btnaccesar, 0, 10);
            this.formulario.Controls.Add(this.lblPie, 0, 11);

            this.cardAcceso.Controls.Add(this.formulario);
            this.panelDerecho.Controls.Add(this.cardAcceso);

            this.Controls.Add(this.panelDerecho);
            this.Controls.Add(this.panelMarca);

            this.AcceptButton = this.btnaccesar;
            this.ResumeLayout(false);
        }

        private void panelMarca_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (SolidBrush blanco = new SolidBrush(Color.FromArgb(55, Color.White)))
                e.Graphics.FillEllipse(blanco, -70, 330, 230, 230);
            using (SolidBrush amarillo = new SolidBrush(Color.FromArgb(105, 255, 246, 214)))
                e.Graphics.FillEllipse(amarillo, 250, 24, 120, 120);
            using (SolidBrush azul = new SolidBrush(Color.FromArgb(45, Theme.AzulProfundo)))
                e.Graphics.FillEllipse(azul, 280, 456, 90, 90);
        }

        private Panel panelMarca;
        private Panel panelDerecho;
        private UiCard cardAcceso;
        private TableLayoutPanel formulario;
        private PictureBox pbLogo;
        private Label lblMarca;
        private Label lblMarcaSub;
        private Label lblTagline;
        private Label lblPieMarca;
        private Label lblBienvenido;
        private Label lblIndicacion;
        private Label lblUsuario;
        private Label lblContrasena;
        private Label lblError;
        private Label lblPie;
        private UiTextBox tbusuario;
        private UiTextBox tbcontraseña;
        private UiButton btnaccesar;
    }
}
