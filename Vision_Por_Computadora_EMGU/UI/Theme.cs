using System.Drawing;

namespace Vision_Por_Computadora_EMGU.UI
{
    /// <summary>
    /// Tokens visuales de la aplicación (colores, tipografías, radios y espaciados).
    /// Paleta base: #CFF0EA, #88C9C4, #3E9B94, #20666B y #0C3B45.
    /// </summary>
    public static class Theme
    {
        public const string FontName = "Segoe UI";
        public const string IconFontName = "Segoe MDL2 Assets";

        // --- Paleta del proyecto -------------------------------------------------
        /// <summary>#CFF0EA — menta claro.</summary>
        public static readonly Color MentaClaro = Color.FromArgb(0xCF, 0xF0, 0xEA);

        /// <summary>#88C9C4 — menta medio.</summary>
        public static readonly Color Menta = Color.FromArgb(0x88, 0xC9, 0xC4);

        /// <summary>#3E9B94 — verde azulado (acción principal).</summary>
        public static readonly Color Teal = Color.FromArgb(0x3E, 0x9B, 0x94);

        /// <summary>#20666B — verde azulado oscuro.</summary>
        public static readonly Color TealOscuro = Color.FromArgb(0x20, 0x66, 0x6B);

        /// <summary>#0C3B45 — verde azulado profundo (texto y barra lateral).</summary>
        public static readonly Color TealProfundo = Color.FromArgb(0x0C, 0x3B, 0x45);

        // --- Superficies ---------------------------------------------------------
        public static readonly Color Fondo = Color.FromArgb(0xF2, 0xFA, 0xF8);
        public static readonly Color Superficie = Color.White;
        public static readonly Color SuperficieSuave = MentaClaro;
        public static readonly Color SuperficieMenta = Color.FromArgb(0xE7, 0xF6, 0xF2);
        public static readonly Color Borde = Color.FromArgb(0xD6, 0xEC, 0xE8);
        public static readonly Color BordeFuerte = Menta;

        // --- Acciones ------------------------------------------------------------
        public static readonly Color Primario = Teal;
        public static readonly Color PrimarioHover = Color.FromArgb(0x33, 0x89, 0x83);
        public static readonly Color PrimarioPresionado = TealOscuro;
        public static readonly Color TextoSobrePrimario = Color.White;

        // --- Texto ---------------------------------------------------------------
        public static readonly Color Texto = TealProfundo;
        public static readonly Color TextoSecundario = Color.FromArgb(0x4E, 0x7A, 0x7C);
        public static readonly Color TextoTenue = Color.FromArgb(0x91, 0xB6, 0xB6);
        public static readonly Color TextoSobreOscuro = Color.FromArgb(0xE6, 0xF6, 0xF3);

        // --- Estados -------------------------------------------------------------
        public static readonly Color Peligro = Color.FromArgb(0xB3, 0x4A, 0x4A);
        public static readonly Color PeligroSuave = Color.FromArgb(0xFA, 0xE8, 0xE6);
        public static readonly Color Exito = Teal;
        public static readonly Color ExitoSuave = MentaClaro;

        // --- Tipografía ----------------------------------------------------------
        public static readonly Font Cuerpo = new Font(FontName, 9.75f);
        public static readonly Font CuerpoBold = new Font(FontName, 9.75f, FontStyle.Bold);
        public static readonly Font Pequena = new Font(FontName, 8.75f);
        public static readonly Font Etiqueta = new Font(FontName, 8.25f, FontStyle.Bold);
        public static readonly Font Seccion = new Font(FontName, 11f, FontStyle.Bold);
        public static readonly Font Titulo = new Font(FontName, 18f, FontStyle.Bold);
        public static readonly Font TituloGrande = new Font(FontName, 22f, FontStyle.Bold);
        public static readonly Font Numero = new Font(FontName, 24f, FontStyle.Bold);
        public static readonly Font Icono = new Font(IconFontName, 12f);
        public static readonly Font IconoGrande = new Font(IconFontName, 16f);
        public static readonly Font IconoPequeno = new Font(IconFontName, 9f);

        // --- Geometría y espaciado ----------------------------------------------
        public const int RadioTarjeta = 16;
        public const int RadioBoton = 10;
        public const int RadioCampo = 10;
        public const int Espacio = 12;
        public const int EspacioGrande = 20;

        public static readonly Color Sidebar = TealProfundo;
        public static readonly Color SidebarHover = Color.FromArgb(0x15, 0x4A, 0x55);
        public static readonly Color SidebarActivo = TealOscuro;
    }
}
