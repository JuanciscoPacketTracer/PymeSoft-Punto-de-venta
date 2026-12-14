using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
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

        /// <summary>
        /// Ruta del .ico generado a partir del logo. Se deriva de LogoPath,
        /// en la misma carpeta de marca.
        /// </summary>
        public static string IconoPath
        {
            get
            {
                if (string.IsNullOrWhiteSpace(LogoPath))
                    return string.Empty;
                string carpeta = Path.GetDirectoryName(LogoPath);
                if (string.IsNullOrWhiteSpace(carpeta))
                    return string.Empty;
                return Path.Combine(carpeta, "logo.ico");
            }
        }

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

                if (!string.Equals(extension, ".ico", StringComparison.OrdinalIgnoreCase))
                {
                    string errorIcono;
                    CrearIcono(destino, out errorIcono);
                }
                return destino;
            }
            catch (Exception ex)
            {
                error = "No se pudo copiar el icono: " + ex.Message;
                return null;
            }
        }

        /// <summary>
        /// Convierte cualquier imagen compatible a un .ico multirresolución
        /// (16, 24, 32, 48, 64, 128 y 256 px). Devuelve la ruta del .ico.
        /// </summary>
        public static string CrearIcono(string origen, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(origen) || !File.Exists(origen))
            {
                error = "No hay una imagen de logo para convertir.";
                return null;
            }

            string carpeta = Path.GetDirectoryName(origen);
            if (string.IsNullOrWhiteSpace(carpeta))
            {
                error = "No se pudo determinar la carpeta del logo.";
                return null;
            }

            string destino = Path.Combine(carpeta, "logo.ico");
            try
            {
                if (string.Equals(Path.GetExtension(origen), ".ico", StringComparison.OrdinalIgnoreCase))
                {
                    if (!string.Equals(Path.GetFullPath(origen), Path.GetFullPath(destino),
                        StringComparison.OrdinalIgnoreCase))
                        File.Copy(origen, destino, true);
                    return destino;
                }

                Image imagen = Ui.CargarImagen(origen);
                if (imagen == null)
                {
                    error = "El archivo no es una imagen válida.";
                    return null;
                }

                int[] tamanos = new int[] { 16, 24, 32, 48, 64, 128, 256 };
                List<byte[]> imagenes = new List<byte[]>();

                using (imagen)
                {
                    foreach (int tamano in tamanos)
                    {
                        using (Bitmap lienzo = new Bitmap(tamano, tamano, PixelFormat.Format32bppArgb))
                        {
                            using (Graphics g = Graphics.FromImage(lienzo))
                            {
                                g.Clear(Color.Transparent);
                                g.CompositingQuality = CompositingQuality.HighQuality;
                                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                                g.SmoothingMode = SmoothingMode.HighQuality;
                                g.PixelOffsetMode = PixelOffsetMode.HighQuality;

                                float escala = Math.Min(
                                    tamano / (float)imagen.Width,
                                    tamano / (float)imagen.Height);
                                int ancho = Math.Max(1, (int)Math.Round(imagen.Width * escala));
                                int alto = Math.Max(1, (int)Math.Round(imagen.Height * escala));
                                int x = (tamano - ancho) / 2;
                                int y = (tamano - alto) / 2;
                                g.DrawImage(imagen, x, y, ancho, alto);
                            }

                            using (MemoryStream ms = new MemoryStream())
                            {
                                lienzo.Save(ms, ImageFormat.Png);
                                imagenes.Add(ms.ToArray());
                            }
                        }
                    }
                }

                string temporal = destino + ".tmp";
                EscribirIco(temporal, tamanos, imagenes);
                if (File.Exists(destino))
                    File.Delete(destino);
                File.Move(temporal, destino);
                return destino;
            }
            catch (Exception ex)
            {
                error = "No se pudo convertir la imagen a .ico: " + ex.Message;
                return null;
            }
        }

        public static string CrearIconoDesdeLogo(out string error)
        {
            if (string.IsNullOrWhiteSpace(LogoPath))
            {
                error = "No hay logo personalizado.";
                return string.Empty;
            }
            return CrearIcono(LogoPath, out error);
        }

        private static void EscribirIco(string ruta, int[] tamanos, List<byte[]> imagenes)
        {
            using (FileStream stream = new FileStream(ruta, FileMode.Create, FileAccess.Write))
            using (BinaryWriter writer = new BinaryWriter(stream))
            {
                writer.Write((short)0);
                writer.Write((short)1);
                writer.Write((short)tamanos.Length);

                int offset = 6 + (16 * tamanos.Length);
                for (int i = 0; i < tamanos.Length; i++)
                {
                    int tamano = tamanos[i];
                    writer.Write((byte)(tamano >= 256 ? 0 : tamano));
                    writer.Write((byte)(tamano >= 256 ? 0 : tamano));
                    writer.Write((byte)0);
                    writer.Write((byte)0);
                    writer.Write((short)1);
                    writer.Write((short)32);
                    writer.Write(imagenes[i].Length);
                    writer.Write(offset);
                    offset += imagenes[i].Length;
                }

                for (int i = 0; i < imagenes.Count; i++)
                    writer.Write(imagenes[i]);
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
