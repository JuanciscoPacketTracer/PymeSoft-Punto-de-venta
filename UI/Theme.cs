using System;
using System.Drawing;

namespace PymeSoftJuan.UI
{
    /// <summary>
    /// Tokens visuales de PymeSoft. Paleta pastel azul/amarillo, tipografía y medidas.
    /// Los valores son inmutables para que la apariencia sea consistente en toda la app.
    /// </summary>
    public static class Theme
    {
        public const string FontName = "Segoe UI";
        public const string IconFontName = "Segoe MDL2 Assets";

        // Superficies
        public static readonly Color Fondo = Color.FromArgb(245, 249, 253);
        public static readonly Color FondoAlterno = Color.FromArgb(235, 245, 252);
        public static readonly Color Superficie = Color.White;
        public static readonly Color SuperficieAzul = Color.FromArgb(238, 247, 254);
        public static readonly Color SuperficieAmarilla = Color.FromArgb(255, 249, 230);

        // Azules pastel (identidad principal)
        public static readonly Color AzulPastel = Color.FromArgb(168, 216, 245);
        public static readonly Color Azul = Color.FromArgb(124, 190, 232);
        public static readonly Color AzulHover = Color.FromArgb(105, 178, 226);
        public static readonly Color AzulPresionado = Color.FromArgb(88, 163, 214);
        public static readonly Color AzulBorde = Color.FromArgb(190, 220, 242);
        public static readonly Color AzulTexto = Color.FromArgb(43, 96, 140);
        public static readonly Color AzulProfundo = Color.FromArgb(31, 78, 121);

        // Amarillos pastel (acento)
        public static readonly Color AmarilloPastel = Color.FromArgb(255, 226, 154);
        public static readonly Color Amarillo = Color.FromArgb(255, 211, 102);
        public static readonly Color AmarilloHover = Color.FromArgb(255, 200, 75);
        public static readonly Color AmarilloPresionado = Color.FromArgb(245, 190, 55);
        public static readonly Color AmarilloBorde = Color.FromArgb(245, 220, 160);
        public static readonly Color AmarilloTexto = Color.FromArgb(122, 85, 10);

        // Texto
        public static readonly Color Texto = Color.FromArgb(32, 48, 74);
        public static readonly Color TextoSecundario = Color.FromArgb(100, 116, 139);
        public static readonly Color TextoTenue = Color.FromArgb(148, 163, 184);
        public static readonly Color TextoInverso = Color.White;

        // Bordes y estados
        public static readonly Color Borde = Color.FromArgb(221, 233, 243);
        public static readonly Color BordeFuerte = Color.FromArgb(190, 214, 232);
        public static readonly Color Peligro = Color.FromArgb(243, 167, 167);
        public static readonly Color PeligroHover = Color.FromArgb(238, 143, 143);
        public static readonly Color PeligroTexto = Color.FromArgb(127, 42, 42);
        public static readonly Color Exito = Color.FromArgb(167, 227, 196);
        public static readonly Color ExitoHover = Color.FromArgb(143, 216, 179);
        public static readonly Color ExitoTexto = Color.FromArgb(31, 107, 74);
        public static readonly Color Sombra = Color.FromArgb(226, 237, 247);

        // Tipografía
        public static readonly Font Cuerpo = new Font(FontName, 9.75f, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font CuerpoBold = new Font(FontName, 9.75f, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font Pequena = new Font(FontName, 8.75f, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font Etiqueta = new Font(FontName, 9f, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font Seccion = new Font(FontName, 11f, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font Titulo = new Font(FontName, 18f, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font TituloGrande = new Font(FontName, 22f, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font Marca = new Font(FontName, 26f, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font Total = new Font(FontName, 24f, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font Icono = new Font(IconFontName, 12f, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font IconoGrande = new Font(IconFontName, 18f, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font IconoPequeno = new Font(IconFontName, 9f, FontStyle.Regular, GraphicsUnit.Point);

        // Medidas
        public const int RadioTarjeta = 18;
        public const int RadioBoton = 12;
        public const int RadioCampo = 11;
        public const int Espacio = 12;
        public const int EspacioGrande = 20;
    }
}
