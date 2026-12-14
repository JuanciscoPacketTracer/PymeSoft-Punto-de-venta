using System;
using System.Drawing;
using System.Windows.Forms;
using PymeSoft.UI;

namespace PymeSoft
{
    /// <summary>
    /// Selector RGB simple con vista previa. Devuelve ColorSeleccionado
    /// cuando el usuario presiona Aplicar.
    /// </summary>
    public class ColorRgbDialog : Form
    {
        private readonly NumericUpDown _rojo;
        private readonly NumericUpDown _verde;
        private readonly NumericUpDown _azul;
        private readonly Panel _vista;
        private readonly Label _hex;

        public Color ColorSeleccionado { get; private set; }

        public ColorRgbDialog(Color inicial)
        {
            ColorSeleccionado = inicial;
            Text = "Seleccionar color RGB";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(390, 330);
            BackColor = Theme.Fondo;
            Font = Theme.Cuerpo;

            Label titulo = new Label();
            titulo.Text = "Color de la identidad";
            titulo.Font = Theme.Seccion;
            titulo.ForeColor = Theme.Texto;
            titulo.AutoSize = true;
            titulo.Location = new Point(20, 18);
            Controls.Add(titulo);

            Label subtitulo = new Label();
            subtitulo.Text = "Ajusta los canales rojo, verde y azul (0 a 255).";
            subtitulo.Font = Theme.Pequena;
            subtitulo.ForeColor = Theme.TextoSecundario;
            subtitulo.AutoSize = true;
            subtitulo.Location = new Point(20, 44);
            Controls.Add(subtitulo);

            _rojo = CrearNumero(82, 66, inicial.R);
            _verde = CrearNumero(82, 108, inicial.G);
            _azul = CrearNumero(82, 150, inicial.B);
            Controls.Add(_rojo);
            Controls.Add(_verde);
            Controls.Add(_azul);

            Controls.Add(CrearEtiqueta("Rojo", 20, 72));
            Controls.Add(CrearEtiqueta("Verde", 20, 114));
            Controls.Add(CrearEtiqueta("Azul", 20, 156));

            _vista = new Panel();
            _vista.Location = new Point(250, 62);
            _vista.Size = new Size(110, 110);
            _vista.BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(_vista);

            _hex = new Label();
            _hex.AutoSize = false;
            _hex.Location = new Point(250, 178);
            _hex.Size = new Size(110, 22);
            _hex.TextAlign = ContentAlignment.MiddleCenter;
            _hex.Font = Theme.CuerpoBold;
            _hex.ForeColor = Theme.Texto;
            Controls.Add(_hex);

            Button cancelar = new Button();
            cancelar.Text = "Cancelar";
            cancelar.FlatStyle = FlatStyle.Flat;
            cancelar.FlatAppearance.BorderColor = Theme.BordeFuerte;
            cancelar.BackColor = Theme.Superficie;
            cancelar.ForeColor = Theme.TextoSecundario;
            cancelar.Location = new Point(176, 252);
            cancelar.Size = new Size(92, 38);
            cancelar.DialogResult = DialogResult.Cancel;
            Controls.Add(cancelar);

            Button aceptar = new Button();
            aceptar.Text = "Aplicar";
            aceptar.FlatStyle = FlatStyle.Flat;
            aceptar.FlatAppearance.BorderColor = Theme.AzulBorde;
            aceptar.BackColor = Theme.AzulPastel;
            aceptar.ForeColor = Theme.AzulProfundo;
            aceptar.Location = new Point(276, 252);
            aceptar.Size = new Size(92, 38);
            aceptar.Click += delegate
            {
                ColorSeleccionado = Color.FromArgb(
                    (int)_rojo.Value, (int)_verde.Value, (int)_azul.Value);
                DialogResult = DialogResult.OK;
                Close();
            };
            Controls.Add(aceptar);

            AcceptButton = aceptar;
            CancelButton = cancelar;

            _rojo.ValueChanged += delegate { ActualizarVista(); };
            _verde.ValueChanged += delegate { ActualizarVista(); };
            _azul.ValueChanged += delegate { ActualizarVista(); };
            ActualizarVista();
        }

        private NumericUpDown CrearNumero(int x, int y, int valor)
        {
            NumericUpDown numero = new NumericUpDown();
            numero.Minimum = 0;
            numero.Maximum = 255;
            numero.Value = valor;
            numero.Location = new Point(x, y);
            numero.Size = new Size(70, 28);
            numero.Font = Theme.Cuerpo;
            numero.BackColor = Theme.Superficie;
            numero.ForeColor = Theme.Texto;
            numero.BorderStyle = BorderStyle.FixedSingle;
            return numero;
        }

        private Label CrearEtiqueta(string texto, int x, int y)
        {
            Label label = new Label();
            label.Text = texto;
            label.AutoSize = true;
            label.Font = Theme.Cuerpo;
            label.ForeColor = Theme.Texto;
            label.Location = new Point(x, y);
            return label;
        }

        private void ActualizarVista()
        {
            Color color = Color.FromArgb((int)_rojo.Value, (int)_verde.Value, (int)_azul.Value);
            ColorSeleccionado = color;
            _vista.BackColor = color;
            _vista.Invalidate();
            _hex.Text = string.Format("#{0:X2}{1:X2}{2:X2}", color.R, color.G, color.B);
        }
    }
}
