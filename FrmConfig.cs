using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using PymeSoft.UI;

namespace PymeSoft
{
    public partial class FrmConfig : UiPage
    {
        public string ingreso;

        private Color _primario;
        private Color _secundario;
        private Color _acento;
        private string _logoPath;

        public FrmConfig(string login)
        {
            InitializeComponent();
            ingreso = login;
            SetHeader("Configuración", "Ajusta la conexión, el nombre, el icono y los colores de la aplicación.");
        }

        private void FrmConfig_Load(object sender, EventArgs e)
        {
            txtServidor.Text = ClsServidor.servidor;
            txtBaseDatos.Text = ClsServidor.nombrebd;
            txtUsuario.Text = ClsServidor.usuarioid;
            txtClave.PasswordChar = '●';
            txtClave.Text = ClsServidor.claveid;
            lblEstado.Text = "Sin comprobar.";
            lblEstado.ForeColor = Theme.TextoSecundario;

            txtNombreProducto.Text = AppConfig.NombreProducto;
            _primario = AppConfig.ColorPrimario;
            _secundario = AppConfig.ColorSecundario;
            _acento = AppConfig.ColorAcento;
            _logoPath = AppConfig.LogoPath;

            ActualizarColores();
            MostrarIcono(_logoPath);
            lblEstadoConfig.Text = "Los cambios se aplican al volver al menú.";
            lblEstadoConfig.ForeColor = Theme.TextoSecundario;
        }

        private void txtNombreProducto_TextChanged(object sender, EventArgs e)
        {
            lblEstadoConfig.Text = "Hay cambios sin guardar.";
            lblEstadoConfig.ForeColor = Theme.AmarilloTexto;
        }

        private void btnPrimario_Click(object sender, EventArgs e)
        {
            ElegirColor("Primario");
        }

        private void btnSecundario_Click(object sender, EventArgs e)
        {
            ElegirColor("Secundario");
        }

        private void btnAcento_Click(object sender, EventArgs e)
        {
            ElegirColor("Acento");
        }

        private void ElegirColor(string nombre)
        {            Color actual;
            if (nombre == "Primario") actual = _primario;
            else if (nombre == "Secundario") actual = _secundario;
            else actual = _acento;

            using (ColorRgbDialog dialogo = new ColorRgbDialog(actual))
            {
                if (dialogo.ShowDialog(this) != DialogResult.OK)
                    return;

                if (nombre == "Primario") _primario = dialogo.ColorSeleccionado;
                else if (nombre == "Secundario") _secundario = dialogo.ColorSeleccionado;
                else _acento = dialogo.ColorSeleccionado;

                ActualizarColores();
                lblEstadoConfig.Text = "Color " + nombre.ToLowerInvariant() + " actualizado. Guarda para conservarlo.";
                lblEstadoConfig.ForeColor = Theme.AmarilloTexto;
            }
        }

        private void ActualizarColores()
        {
            cardPrimario.FillColor = _primario;
            cardPrimario.BorderColor = Theme.Borde;
            hexPrimario.Text = Hex(_primario);

            cardSecundario.FillColor = _secundario;
            cardSecundario.BorderColor = Theme.Borde;
            hexSecundario.Text = Hex(_secundario);

            cardAcento.FillColor = _acento;
            cardAcento.BorderColor = Theme.Borde;
            hexAcento.Text = Hex(_acento);
        }

        private void MostrarIcono(string ruta)
        {
            string rutaEfectiva = string.IsNullOrWhiteSpace(ruta)
                ? AppConfig.RutaLogoPredeterminada()
                : ruta;

            Image baseImagen = Ui.CargarImagen(rutaEfectiva);
            if (baseImagen == null)
                baseImagen = Ui.CargarImagen(AppConfig.RutaLogoPredeterminada());

            Image copia = baseImagen == null ? null : new Bitmap(baseImagen);
            if (baseImagen != null)
                baseImagen.Dispose();

            Image anterior = pbIcono.Image;
            pbIcono.Image = copia;
            if (anterior != null)
                anterior.Dispose();

            if (string.IsNullOrWhiteSpace(ruta))
            {
                lblIconoNota.Text = "Logo predeterminado del proyecto.";
            }
            else
            {
                lblIconoNota.Text = Path.GetFileName(ruta);
            }
        }

        private void btnElegirIcono_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialogo = new OpenFileDialog())
            {
                dialogo.Title = "Seleccionar icono del producto";
                dialogo.Filter = "Imágenes|*.png;*.jpg;*.jpeg;*.bmp;*.ico|Todos los archivos|*.*";
                if (dialogo.ShowDialog(this) != DialogResult.OK)
                    return;

                Image prueba = Ui.CargarImagen(dialogo.FileName);
                if (prueba == null)
                {
                    MessageBox.Show(this, "El archivo seleccionado no es una imagen válida.",
                        "Icono no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                prueba.Dispose();

                _logoPath = dialogo.FileName;
                MostrarIcono(_logoPath);
                lblEstadoConfig.Text = "Icono seleccionado. Guarda para conservarlo.";
                lblEstadoConfig.ForeColor = Theme.AmarilloTexto;
            }
        }

        private void btnQuitarIcono_Click(object sender, EventArgs e)
        {
            _logoPath = string.Empty;
            MostrarIcono(_logoPath);
            lblEstadoConfig.Text = "Se usará el logo predeterminado. Guarda para conservarlo.";
            lblEstadoConfig.ForeColor = Theme.AmarilloTexto;
        }

        private void btnGuardarConfig_Click(object sender, EventArgs e)
        {
            string nombre = txtNombreProducto.Text.Trim();
            if (nombre.Length == 0)
            {
                MessageBox.Show(this, "Escribe el nombre del producto.",
                    "Configuración", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreProducto.Focus();
                return;
            }

            string logoFinal = _logoPath;
            if (!string.IsNullOrWhiteSpace(_logoPath))
            {
                string errorCopia;
                logoFinal = AppConfig.CopiarLogo(_logoPath, out errorCopia);
                if (logoFinal == null)
                {
                    MessageBox.Show(this, errorCopia, "No se pudo copiar el icono",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            string error;
            if (!AppConfig.Guardar(nombre, _primario, _secundario, _acento, logoFinal, out error))
            {
                MessageBox.Show(this, error, "Configuración",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _logoPath = logoFinal;
            MostrarIcono(_logoPath);
            ActualizarColores();
            SetHeader("Configuración", "Identidad guardada. Se aplicará al volver al menú.");
            lblEstadoConfig.Text = "Configuración guardada correctamente.";
            lblEstadoConfig.ForeColor = Theme.ExitoTexto;
        }

        private void btnRestablecer_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(this,
                "¿Restablecer nombre, colores e icono a los valores originales?",
                "Restablecer identidad", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes)
                return;

            txtNombreProducto.Text = AppConfig.NombrePorDefecto;
            _primario = AppConfig.PrimarioPorDefecto;
            _secundario = AppConfig.SecundarioPorDefecto;
            _acento = AppConfig.AcentoPorDefecto;
            _logoPath = string.Empty;
            ActualizarColores();
            MostrarIcono(_logoPath);
            lblEstadoConfig.Text = "Valores restablecidos. Presiona Guardar cambios para aplicarlos.";
            lblEstadoConfig.ForeColor = Theme.AmarilloTexto;
        }

        private void btnProbar_Click(object sender, EventArgs e)
        {
            lblEstado.Text = "Comprobando conexión...";
            lblEstado.ForeColor = Theme.AzulTexto;
            Application.DoEvents();

            string cadena = "server=" + ClsServidor.servidor +
                            ";userid=" + ClsServidor.usuarioid +
                            ";password=" + ClsServidor.claveid +
                            ";database=" + ClsServidor.nombrebd;

            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();
                    lblEstado.Text = "Conexión correcta con " + ClsServidor.nombrebd + ".";
                    lblEstado.ForeColor = Theme.ExitoTexto;
                }
            }
            catch (Exception ex)
            {
                lblEstado.Text = "No se pudo conectar: " + ex.Message;
                lblEstado.ForeColor = Theme.PeligroTexto;
            }
        }

        private void FrmConfig_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.ApplicationExitCall)
                return;

            frmMenu menu = new frmMenu(ingreso);
            menu.Show();
        }

        private static string Hex(Color color)
        {
            return string.Format("#{0:X2}{1:X2}{2:X2}", color.R, color.G, color.B);
        }
    }
}
