using Emgu.CV;
using Emgu.CV.CvEnum;
using System;
using System.Drawing;
using System.Windows.Forms;
using Vision_Por_Computadora_EMGU.UI;
using Vision_Por_Computadora_EMGU.UI.Controls;

namespace Vision_Por_Computadora_EMGU
{
    public partial class frmExamen1 : UiPage
    {
        private PictureBox pbImagen = null!;
        private Emgu.CV.UI.ImageBox IBImagen = null!;
        private UiButton btnCargar = null!;
        private UiButton btnConvertir = null!;
        private UiButton btnCerrar = null!;
        private UiCheckBox CBMostrar = null!;
        private string _rutaImagenActual = "";

        public frmExamen1()
        {
            InitializeComponent();
            ConstruirInterfaz();
        }

        private void ConstruirInterfaz()
        {
            SetHeader("Examen 1er parcial",
                "Carga una imagen, muéstrala y conviértela a escala de grises");

            TableLayoutPanel raiz = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 1,
                RowCount = 3,
                Margin = new Padding(0)
            };
            raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            TableLayoutPanel previsualizaciones = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 12)
            };
            previsualizaciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            previsualizaciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            previsualizaciones.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pbImagen = new PictureBox();
            IBImagen = new Emgu.CV.UI.ImageBox();

            previsualizaciones.Controls.Add(
                CrearTarjeta("Imagen original", Ui.MarcoImagen(pbImagen)), 0, 0);
            previsualizaciones.Controls.Add(
                CrearTarjeta("Imagen convertida", Ui.MarcoImagen(IBImagen)), 1, 0);

            CBMostrar = new UiCheckBox
            {
                Text = "Mostrar imagen convertida",
                Width = 320,
                TabIndex = 0,
                Margin = new Padding(0, 0, 0, 12)
            };
            CBMostrar.CheckedChanged += CBMostrar_CheckedChanged;

            FlowLayoutPanel acciones = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                AutoSize = true,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };

            btnCerrar = CrearBoton("Cerrar", Icons.Cancelar, UiButtonKind.Danger, 3);
            btnCerrar.Click += btnCerrar_Click;
            btnConvertir = CrearBoton("Convertir a grises", Icons.Refrescar, UiButtonKind.Accent, 2);
            btnConvertir.Click += btnConvertir_Click;
            btnCargar = CrearBoton("Cargar imagen", Icons.Carpeta, UiButtonKind.Primary, 1);
            btnCargar.Click += btnCargar_Click;

            acciones.Controls.Add(btnCerrar);
            acciones.Controls.Add(btnConvertir);
            acciones.Controls.Add(btnCargar);

            raiz.Controls.Add(previsualizaciones, 0, 0);
            raiz.Controls.Add(CBMostrar, 0, 1);
            raiz.Controls.Add(acciones, 0, 2);
            Content.Controls.Add(raiz);
        }

        private static UiCard CrearTarjeta(string titulo, Control contenido)
        {
            UiCard tarjeta = new UiCard
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 14, 0),
                Padding = new Padding(16, 14, 16, 14)
            };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 1,
                RowCount = 2
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Label lblTitulo = new Label
            {
                Text = titulo,
                Font = Theme.Seccion,
                ForeColor = Theme.Texto,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 8)
            };

            layout.Controls.Add(lblTitulo, 0, 0);
            layout.Controls.Add(contenido, 0, 1);
            tarjeta.Controls.Add(layout);
            return tarjeta;
        }

        private static UiButton CrearBoton(string texto, string icono, UiButtonKind kind, int tabIndex)
        {
            return new UiButton
            {
                Kind = kind,
                Text = texto,
                IconGlyph = icono,
                Size = new Size(180, 42),
                Margin = new Padding(10, 0, 0, 0),
                TabIndex = tabIndex
            };
        }

        private void btnCargar_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog ofd = new();
            ofd.Title = "Selecciona una imagen";
            ofd.Filter = "Image Files | *.jpg;*.jpeg;*.png;*.bmp";
            ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                _rutaImagenActual = ofd.FileName;
                pbImagen.Image = Image.FromFile(ofd.FileName);
            }
        }

        private void btnCerrar_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void CBMostrar_CheckedChanged(object? sender, EventArgs e)
        {
            if (CBMostrar.Checked)
            {
                if (string.IsNullOrEmpty(_rutaImagenActual))
                {
                    MessageBox.Show("Por favor, carga una imagen primero.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    CBMostrar.Checked = false;
                    return;
                }

                Mat imagen = CvInvoke.Imread(_rutaImagenActual, ImreadModes.ColorBgr);
                IBImagen.Image = imagen;
            }
            else
            {
                if (IBImagen.Image != null)
                {
                    IBImagen.Image.Dispose();
                    IBImagen.Image = null;
                }
            }
        }

        private void btnConvertir_Click(object? sender, EventArgs e)
        {
            if (IBImagen.Image == null) return;

            Mat currentImage = IBImagen.Image as Mat;
            if (currentImage == null || currentImage.IsEmpty) return;
            if (currentImage.NumberOfChannels == 1)
            {
                MessageBox.Show("La imagen ya está en escala de grises.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Mat gray = new();
            try
            {
                CvInvoke.CvtColor(currentImage, gray, ColorConversion.Bgr2Gray);
                var oldImage = IBImagen.Image;
                IBImagen.Image = gray;
                if (oldImage != null && oldImage != currentImage)
                {
                    oldImage.Dispose();
                }
            }
            catch (Exception ex)
            {
                gray?.Dispose();
                MessageBox.Show($"Error al convertir la imagen: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
