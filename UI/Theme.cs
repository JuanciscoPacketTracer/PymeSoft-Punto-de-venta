using System;
using System.Drawing;

namespace PymeSoft.UI
{
    /// <summary>
    /// Tokens visuales de PymeSoft. La paleta se puede reconfigurar en tiempo
    /// de ejecución desde FrmConfig y se aplica a los controles nuevos.
    /// </summary>
    public static class Theme
    {
        public const string FontName = "Segoe UI";
        public const string IconFontName = "Segoe MDL2 Assets";

        // Superficies
        public static Color Fondo = Color.FromArgb(245, 249, 253);
        public static Color FondoAlterno = Color.FromArgb(235, 245, 252);
        public static Color Superficie = Color.White;
        public static Color SuperficieAzul = Color.FromArgb(238, 247, 254);
        public static Color SuperficieAmarilla = Color.FromArgb(255, 249, 230);

        // Azules pastel (identidad principal)
        public static Color AzulPastel = Color.FromArgb(168, 216, 245);
        public static Color Azul = Color.FromArgb(124, 190, 232);
        public static Color AzulHover = Color.FromArgb(105, 178, 226);
        public static Color AzulPresionado = Color.FromArgb(88, 163, 214);
        public static Color AzulBorde = Color.FromArgb(190, 220, 242);
        public static Color AzulTexto = Color.FromArgb(43, 96, 140);
        public static Color AzulProfundo = Color.FromArgb(31, 78, 121);

        // Amarillos pastel (acento)
        public static Color AmarilloPastel = Color.FromArgb(255, 226, 154);
        public static Color Amarillo = Color.FromArgb(255, 211, 102);
        public static Color AmarilloHover = Color.FromArgb(255, 200, 75);
        public static Color AmarilloPresionado = Color.FromArgb(245, 190, 55);
        public static Color AmarilloBorde = Color.FromArgb(245, 220, 160);
        public static Color AmarilloTexto = Color.FromArgb(122, 85, 10);

        // Tercer color de identidad: tiñe fondos y superficies
        public static Color Acento = Color.FromArgb(168, 216, 245);

        // Texto
        public static Color Texto = Color.FromArgb(32, 48, 74);
        public static Color TextoSecundario = Color.FromArgb(100, 116, 139);
        public static Color TextoTenue = Color.FromArgb(148, 163, 184);
        public static Color TextoInverso = Color.White;

        // Bordes y estados
        public static Color Borde = Color.FromArgb(221, 233, 243);
        public static Color BordeFuerte = Color.FromArgb(190, 214, 232);
        public static Color Peligro = Color.FromArgb(243, 167, 167);
        public static Color PeligroHover = Color.FromArgb(238, 143, 143);
        public static Color PeligroTexto = Color.FromArgb(127, 42, 42);
        public static Color Exito = Color.FromArgb(167, 227, 196);
        public static Color ExitoHover = Color.FromArgb(143, 216, 179);
        public static Color ExitoTexto = Color.FromArgb(31, 107, 74);
        public static Color Sombra = Color.FromArgb(226, 237, 247);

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

        /// <summary>
        /// Recalcula los derivados de la paleta a partir de los tres colores
        /// principales. Los controles nuevos toman estos valores al construirse.
        /// </summary>
        public static void Aplicar(Color primario, Color secundario, Color acento)
        {
            Azul = primario;
            AzulPastel = Mezclar(primario, Color.White, 0.58);
            AzulHover = Oscurecer(primario, 0.10);
            AzulPresionado = Oscurecer(primario, 0.20);
            AzulBorde = Mezclar(primario, Color.White, 0.72);
            AzulTexto = Oscurecer(primario, 0.55);
            AzulProfundo = Oscurecer(primario, 0.45);

            Amarillo = secundario;
            AmarilloPastel = Mezclar(secundario, Color.White, 0.62);
            AmarilloHover = Oscurecer(secundario, 0.10);
            AmarilloPresionado = Oscurecer(secundario, 0.20);
            AmarilloBorde = Mezclar(secundario, Color.White, 0.70);
            AmarilloTexto = Oscurecer(secundario, 0.62);

            Acento = acento;
            Fondo = Mezclar(acento, Color.White, 0.965);
            FondoAlterno = Mezclar(acento, Color.White, 0.925);
            SuperficieAzul = Mezclar(acento, Color.White, 0.90);
            SuperficieAmarilla = Mezclar(secundario, Color.White, 0.90);
            Borde = Mezclar(primario, Color.White, 0.80);
            BordeFuerte = Mezclar(primario, Color.White, 0.65);
            Sombra = Mezclar(acento, Color.White, 0.90);
        }

        private static Color Mezclar(Color a, Color b, double cantidad)
        {
            if (cantidad < 0) cantidad = 0;
            if (cantidad > 1) cantidad = 1;
            int r = (int)Math.Round(a.R * (1 - cantidad) + b.R * cantidad);
            int g = (int)Math.Round(a.G * (1 - cantidad) + b.G * cantidad);
            int b2 = (int)Math.Round(a.B * (1 - cantidad) + b.B * cantidad);
            return Color.FromArgb(Canal(r), Canal(g), Canal(b2));
        }

        private static Color Oscurecer(Color color, double cantidad)
        {
            return Mezclar(color, Color.Black, cantidad);
        }

        private static int Canal(int valor)
        {
            if (valor < 0) return 0;
            if (valor > 255) return 255;
            return valor;
        }
    }
}
