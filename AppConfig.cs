using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using PymeSoft.UI;

namespace PymeSoft
{
    /// <summary>
    /// Configuración de identidad del producto: nombre, icono y tres colores.
    /// Se guarda en la tabla `configuracion` y se aplica al arrancar.
    /// </summary>
    public static class AppConfig
    {
        public const string NombrePorDefecto = "Pymesoft";
        public const string ClaveNombre = "producto_nombre";
        public const string ClavePrimario = "color_primario";
        public const string ClaveSecundario = "color_secundario";
        public const string ClaveAcento = "color_acento";
        public const string ClaveLogo = "logo_path";

        public static Color PrimarioPorDefecto = Color.FromArgb(124, 190, 232);
        public static Color SecundarioPorDefecto = Color.FromArgb(255, 211, 102);
        public static Color AcentoPorDefecto = Color.FromArgb(168, 216, 245);

        public static string NombreProducto { get; private set; }
        public static Color ColorPrimario { get; private set; }
        public static Color ColorSecundario { get; private set; }
        public static Color ColorAcento { get; private set; }
        public static string LogoPath { get; private set; }

        static AppConfig()
        {
            RestablecerValores();
        }

        public static void Cargar()
        {
            RestablecerValores();

            try
            {
                using (MySqlConnection conexion = new MySqlConnection(CadenaConexion()))
                {
                    conexion.Open();
                    using (MySqlCommand comando = new MySqlCommand(
                        "SELECT clave, valor FROM configuracion", conexion))
                    using (MySqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            string clave = lector.GetString(0);
                            string valor = lector.IsDBNull(1) ? null : lector.GetString(1);
                            AplicarValor(clave, valor);
                        }
                    }
                }
            }
            catch
            {
                // Si la base todavía no está disponible, se usan los valores por defecto.
            }

            Theme.Aplicar(ColorPrimario, ColorSecundario, ColorAcento);
        }

        public static bool Guardar(string nombre, Color primario, Color secundario, Color acento,
            string logoPath, out string error)
        {
            error = null;
            nombre = (nombre ?? string.Empty).Trim();
            if (nombre.Length == 0)
            {
                error = "El nombre del producto no puede quedar vacío.";
                return false;
            }

            try
            {
                using (MySqlConnection conexion = new MySqlConnection(CadenaConexion()))
                {
                    conexion.Open();
                    using (MySqlTransaction transaccion = conexion.BeginTransaction())
                    {
                        GuardarValor(conexion, transaccion, ClaveNombre, nombre);
                        GuardarValor(conexion, transaccion, ClavePrimario, Hex(primario));
                        GuardarValor(conexion, transaccion, ClaveSecundario, Hex(secundario));
                        GuardarValor(conexion, transaccion, ClaveAcento, Hex(acento));
                        GuardarValor(conexion, transaccion, ClaveLogo,
                            string.IsNullOrWhiteSpace(logoPath) ? null : logoPath);
                        transaccion.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                error = "No se pudo guardar la configuración: " + ex.Message;
                return false;
            }

            NombreProducto = nombre;
            ColorPrimario = primario;
            ColorSecundario = secundario;
            ColorAcento = acento;
            LogoPath = logoPath ?? string.Empty;
            Theme.Aplicar(ColorPrimario, ColorSecundario, ColorAcento);
            Ui.InvalidarLogo();
            return true;
        }

        /// <summary>
        /// Copia el archivo elegido a una carpeta estable de AppData y devuelve
        /// la ruta final. Así el icono no depende de la ubicación original.
        /// </summary>
        public static string CopiarLogo(string origen, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(origen))
                return string.Empty;

            try
            {
                if (!File.Exists(origen))
                {
                    error = "El archivo de imagen ya no existe.";
                    return null;
                }

                string extension = Path.GetExtension(origen).ToLowerInvariant();
                if (extension != ".png" && extension != ".jpg" && extension != ".jpeg" &&
                    extension != ".bmp" && extension != ".ico")
                {
                    error = "Formato no compatible. Usa PNG, JPG, BMP o ICO.";
                    return null;
                }

                string carpeta = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "Pymesoft", "branding");
                Directory.CreateDirectory(carpeta);

                string destino = Path.Combine(carpeta, "logo" + extension);
                if (string.Equals(Path.GetFullPath(origen), Path.GetFullPath(destino),
                    StringComparison.OrdinalIgnoreCase))
                    return destino;

                string temporal = destino + ".tmp";
                File.Copy(origen, temporal, true);
                if (File.Exists(destino))
                    File.Delete(destino);
                File.Move(temporal, destino);
                return destino;
            }
            catch (Exception ex)
            {
                error = "No se pudo copiar el icono: " + ex.Message;
                return null;
            }
        }

        public static string RutaLogoPredeterminada()
        {
            return Path.Combine(Application.StartupPath, "PyMeSoft_Punto_de_Venta.png");
        }

        private static void RestablecerValores()
        {
            NombreProducto = NombrePorDefecto;
            ColorPrimario = PrimarioPorDefecto;
            ColorSecundario = SecundarioPorDefecto;
            ColorAcento = AcentoPorDefecto;
            LogoPath = string.Empty;
        }

        private static void AplicarValor(string clave, string valor)
        {
            if (clave == ClaveNombre)
            {
                if (!string.IsNullOrWhiteSpace(valor))
                    NombreProducto = valor.Trim();
            }
            else if (clave == ClavePrimario)
            {
                ColorPrimario = LeerColor(valor, ColorPrimario);
            }
            else if (clave == ClaveSecundario)
            {
                ColorSecundario = LeerColor(valor, ColorSecundario);
            }
            else if (clave == ClaveAcento)
            {
                ColorAcento = LeerColor(valor, ColorAcento);
            }
            else if (clave == ClaveLogo)
            {
                LogoPath = valor ?? string.Empty;
            }
        }

        private static void GuardarValor(MySqlConnection conexion, MySqlTransaction transaccion,
            string clave, string valor)
        {
            using (MySqlCommand comando = new MySqlCommand(
                "INSERT INTO configuracion (clave, valor, tipo, grupo, descripcion) " +
                "VALUES(@clave, @valor, 'texto', 'identidad', NULL) " +
                "ON DUPLICATE KEY UPDATE valor=VALUES(valor), updated_at=NOW()",
                conexion, transaccion))
            {
                comando.Parameters.AddWithValue("@clave", clave);
                comando.Parameters.AddWithValue("@valor", (object)valor ?? DBNull.Value);
                comando.ExecuteNonQuery();
            }
        }

        private static string CadenaConexion()
        {
            string cadena = miclase.conexion;
            if (cadena.IndexOf("ConnectionTimeout", StringComparison.OrdinalIgnoreCase) < 0)
                cadena += ";ConnectionTimeout=3";
            return cadena;
        }

        private static string Hex(Color color)
        {
            return string.Format("#{0:X2}{1:X2}{2:X2}", color.R, color.G, color.B);
        }

        private static Color LeerColor(string valor, Color porDefecto)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return porDefecto;

            string texto = valor.Trim().TrimStart('#');
            if (texto.Length != 6)
                return porDefecto;

            try
            {
                int r = Convert.ToInt32(texto.Substring(0, 2), 16);
                int g = Convert.ToInt32(texto.Substring(2, 2), 16);
                int b = Convert.ToInt32(texto.Substring(4, 2), 16);
                return Color.FromArgb(r, g, b);
            }
            catch
            {
                return porDefecto;
            }
        }
    }
}
