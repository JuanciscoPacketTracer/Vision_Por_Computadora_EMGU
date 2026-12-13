using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Vision_Por_Computadora_EMGU.UI;
using Vision_Por_Computadora_EMGU.UI.Controls;

namespace Vision_Por_Computadora_EMGU
{
    public partial class FrmMenu : Form
    {
        private UiButton btnImagenes = null!;
        private UiButton btnVideo = null!;
        private UiButton btnExamen1 = null!;
        private UiButton BtnReconoce2 = null!;
        private UiButton BtnAbrirImagenes = null!;
        private UiButton BtnAbrirVideo = null!;
        private UiButton BtnAbrirReconoce = null!;
        private UiButton BtnAbrirExamen = null!;
        private Form? _moduloAbierto;

        public FrmMenu()
        {
            InitializeComponent();
            ConstruirInterfaz();
        }

        private void ConstruirInterfaz()
        {
            SuspendLayout();

            TableLayoutPanel raiz = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Fondo,
                ColumnCount = 2,
                RowCount = 1
            };
            raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 268F));
            raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            raiz.Controls.Add(ConstruirSidebar(), 0, 0);
            raiz.Controls.Add(ConstruirContenido(), 1, 0);
            Controls.Add(raiz);

            ResumeLayout(false);
        }

        private Control ConstruirSidebar()
        {
            Panel sidebar = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Sidebar,
                Padding = new Padding(18, 24, 18, 18)
            };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 1,
                RowCount = 3
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // --- Marca -----------------------------------------------------------
            Panel marca = new Panel
            {
                Dock = DockStyle.Top,
                Height = 118,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };

            Label logo = new Label
            {
                Text = "VP",
                Font = Theme.TituloGrande,
                ForeColor = Theme.Menta,
                AutoSize = true,
                Location = new Point(0, 0)
            };

            Label nombreA = new Label
            {
                Text = "Visión por",
                Font = Theme.Pequena,
                ForeColor = Theme.TextoSobreOscuro,
                AutoSize = true,
                Location = new Point(2, 44)
            };

            Label nombreB = new Label
            {
                Text = "Computadora",
                Font = new Font(Theme.FontName, 13f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(2, 60)
            };

            Label detalle = new Label
            {
                Text = "Sistemas de\nreconocimiento",
                Font = Theme.Pequena,
                ForeColor = Theme.TextoTenue,
                AutoSize = true,
                Location = new Point(2, 86)
            };

            marca.Controls.Add(logo);
            marca.Controls.Add(nombreA);
            marca.Controls.Add(nombreB);
            marca.Controls.Add(detalle);

            // --- Navegación ------------------------------------------------------
            FlowLayoutPanel nav = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 22, 0, 0)
            };

            Label modulos = Ui.Etiqueta("Módulos");
            modulos.ForeColor = Theme.TextoTenue;
            modulos.Margin = new Padding(2, 0, 0, 10);
            nav.Controls.Add(modulos);

            btnImagenes = CrearNav("Imágenes", Icons.Imagen, 0);
            btnVideo = CrearNav("Video", Icons.Video, 1);
            BtnReconoce2 = CrearNav("Reconocimiento", Icons.Rostro, 2);
            btnExamen1 = CrearNav("Examen", Icons.Documento, 3);
            btnImagenes.Name = nameof(btnImagenes);
            btnVideo.Name = nameof(btnVideo);
            BtnReconoce2.Name = nameof(BtnReconoce2);
            btnExamen1.Name = nameof(btnExamen1);

            btnImagenes.Click += BtnImagenes_Click;
            btnVideo.Click += BtnVideo_Click;
            BtnReconoce2.Click += BtnReconoce2_Click;
            btnExamen1.Click += btnExamen1_Click;

            nav.Controls.Add(btnImagenes);
            nav.Controls.Add(btnVideo);
            nav.Controls.Add(BtnReconoce2);
            nav.Controls.Add(btnExamen1);

            // --- Pie -------------------------------------------------------------
            Panel pie = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 54,
                BackColor = Color.Transparent
            };

            Label semestre = new Label
            {
                Text = "6º semestre · 2026",
                Font = Theme.Pequena,
                ForeColor = Theme.TextoSobreOscuro,
                AutoSize = true,
                Location = new Point(2, 0)
            };

            Label docente = new Label
            {
                Text = "Docente: Luis Raul Pineda Acosta",
                Font = Theme.Pequena,
                ForeColor = Theme.TextoTenue,
                AutoSize = true,
                Location = new Point(2, 20)
            };

            pie.Controls.Add(semestre);
            pie.Controls.Add(docente);

            layout.Controls.Add(marca, 0, 0);
            layout.Controls.Add(nav, 0, 1);
            layout.Controls.Add(pie, 0, 2);
            sidebar.Controls.Add(layout);

            return sidebar;
        }

        private UiButton CrearNav(string texto, string icono, int tabIndex)
        {
            return new UiButton
            {
                Kind = UiButtonKind.Nav,
                Text = texto,
                IconGlyph = icono,
                AlinearIzquierda = true,
                Size = new Size(232, 44),
                Margin = new Padding(0, 0, 0, 6),
                TabIndex = tabIndex
            };
        }

        private Control ConstruirContenido()
        {
            Panel contenido = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Fondo,
                Padding = new Padding(28, 22, 28, 18)
            };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 1,
                RowCount = 4
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // --- Barra superior --------------------------------------------------
            TableLayoutPanel barra = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                BackColor = Color.Transparent,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 6)
            };
            barra.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            barra.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            barra.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            FlowLayoutPanel titulos = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };
            titulos.Controls.Add(Ui.Titulo("Panel de prácticas"));
            titulos.Controls.Add(Ui.Subtitulo("Selecciona un módulo para comenzar"));

            string fecha = DateTime.Now.ToString("dddd d 'de' MMMM", new CultureInfo("es-MX"));
            UiBadge badgeFecha = new UiBadge
            {
                Text = char.ToUpper(fecha[0], CultureInfo.CurrentCulture) + fecha[1..],
                AutoSize = false,
                Size = new Size(190, 28),
                Margin = new Padding(0, 12, 0, 0)
            };

            barra.Controls.Add(titulos, 0, 0);
            barra.Controls.Add(badgeFecha, 1, 0);

            // --- Tarjeta principal ----------------------------------------------
            UiCard hero = new UiCard
            {
                Dock = DockStyle.Fill,
                Height = 158,
                FillColor = Theme.SuperficieSuave,
                BorderColor = Theme.Menta,
                Padding = new Padding(24, 18, 24, 18),
                Margin = new Padding(0, 10, 0, 18)
            };

            Label heroTitulo = new Label
            {
                Text = "Sistemas de reconocimiento de imágenes",
                Font = Theme.Titulo,
                ForeColor = Theme.Texto,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(24, 16)
            };

            Label heroTexto = new Label
            {
                Text = "Practicas de visión por computadora con Emgu CV: transformación de modelos de color, detección de rostros, ojos, gatos y placas, tanto en imágenes como en video.",
                Font = Theme.Cuerpo,
                ForeColor = Theme.TextoSecundario,
                AutoSize = false,
                BackColor = Color.Transparent,
                Location = new Point(24, 56),
                Size = new Size(700, 44)
            };

            FlowLayoutPanel chips = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(22, 106)
            };
            chips.Controls.Add(CrearChip("6º semestre"));
            chips.Controls.Add(CrearChip("EMGU CV 4.12"));
            chips.Controls.Add(CrearChip(".NET 10"));

            hero.Controls.Add(heroTitulo);
            hero.Controls.Add(heroTexto);
            hero.Controls.Add(chips);

            // --- Tarjetas de módulos --------------------------------------------
            TableLayoutPanel grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 2,
                RowCount = 2,
                Margin = new Padding(0)
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            BtnAbrirImagenes = CrearBotonAbrir(4);
            BtnAbrirVideo = CrearBotonAbrir(5);
            BtnAbrirReconoce = CrearBotonAbrir(6);
            BtnAbrirExamen = CrearBotonAbrir(7);

            BtnAbrirImagenes.Click += BtnImagenes_Click;
            BtnAbrirVideo.Click += BtnVideo_Click;
            BtnAbrirReconoce.Click += BtnReconoce2_Click;
            BtnAbrirExamen.Click += btnExamen1_Click;

            grid.Controls.Add(CrearTarjetaModulo(
                Icons.Imagen, "Procesar imágenes",
                "Carga una imagen, cambia su modelo de color y detecta rostros y ojos.",
                BtnAbrirImagenes), 0, 0);

            grid.Controls.Add(CrearTarjetaModulo(
                Icons.Video, "Procesar video",
                "Usa la webcam o un archivo y ajusta brillo, contraste, nitidez y detección.",
                BtnAbrirVideo), 1, 0);

            grid.Controls.Add(CrearTarjetaModulo(
                Icons.Rostro, "Reconocimiento",
                "Detecta personas, gatos o placas, guarda registros en MySQL y envíalos por correo.",
                BtnAbrirReconoce), 0, 1);

            grid.Controls.Add(CrearTarjetaModulo(
                Icons.Documento, "Examen 1er parcial",
                "Práctica de conversión y comparación de imágenes del primer parcial.",
                BtnAbrirExamen), 1, 1);

            // --- Pie -------------------------------------------------------------
            Label pie = new Label
            {
                Text = "Docente: Luis Raul Pineda Acosta · Prácticas de visión por computadora",
                Font = Theme.Pequena,
                ForeColor = Theme.TextoTenue,
                AutoSize = true,
                BackColor = Color.Transparent,
                Dock = DockStyle.Left,
                Margin = new Padding(0, 8, 0, 0)
            };

            layout.Controls.Add(barra, 0, 0);
            layout.Controls.Add(hero, 0, 1);
            layout.Controls.Add(grid, 0, 2);
            layout.Controls.Add(pie, 0, 3);
            contenido.Controls.Add(layout);

            return contenido;
        }

        private static UiBadge CrearChip(string texto)
        {
            return new UiBadge
            {
                Text = texto,
                AutoSize = false,
                Size = new Size(104, 26),
                Margin = new Padding(0, 0, 8, 0)
            };
        }

        private static UiButton CrearBotonAbrir(int tabIndex)
        {
            return new UiButton
            {
                Kind = UiButtonKind.Outline,
                Text = "Abrir",
                IconGlyph = Icons.Derecha,
                Size = new Size(104, 36),
                Margin = new Padding(0, 8, 0, 0),
                TabIndex = tabIndex
            };
        }

        private static UiCard CrearTarjetaModulo(string icono, string titulo, string descripcion, UiButton boton)
        {
            UiCard tarjeta = new UiCard
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 16, 16),
                Padding = new Padding(20, 14, 20, 14)
            };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 1,
                RowCount = 4
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Label lblIcono = new Label
            {
                Text = icono,
                Font = Theme.IconoGrande,
                ForeColor = Theme.Primario,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 6)
            };

            Label lblTitulo = new Label
            {
                Text = titulo,
                Font = Theme.Seccion,
                ForeColor = Theme.Texto,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 4)
            };

            Label lblDescripcion = new Label
            {
                Text = descripcion,
                Font = Theme.Cuerpo,
                ForeColor = Theme.TextoSecundario,
                AutoSize = false,
                Dock = DockStyle.Fill,
                Margin = new Padding(0)
            };

            layout.Controls.Add(lblIcono, 0, 0);
            layout.Controls.Add(lblTitulo, 0, 1);
            layout.Controls.Add(lblDescripcion, 0, 2);
            layout.Controls.Add(boton, 0, 3);
            tarjeta.Controls.Add(layout);

            return tarjeta;
        }

        private void AbrirModulo(Func<Form> crear)
        {
            if (_moduloAbierto is { IsDisposed: false })
            {
                if (_moduloAbierto.WindowState == FormWindowState.Minimized)
                {
                    _moduloAbierto.WindowState = FormWindowState.Normal;
                }

                _moduloAbierto.Activate();
                return;
            }

            Form modulo = crear();
            _moduloAbierto = modulo;
            modulo.FormClosed += (s, e) =>
            {
                _moduloAbierto = null;
                Show();
                Activate();
            };

            Hide();
            modulo.Show();
        }

        private void BtnImagenes_Click(object? sender, EventArgs e) => AbrirModulo(() => new FrmImagen());

        private void BtnVideo_Click(object? sender, EventArgs e) => AbrirModulo(() => new FrmVideo());

        private void BtnReconoce2_Click(object? sender, EventArgs e) => AbrirModulo(() => new FrmReconoce2());

        private void btnExamen1_Click(object? sender, EventArgs e) => AbrirModulo(() => new frmExamen1());

        private void FrmMenu_Load(object? sender, EventArgs e)
        {
        }
    }
}
