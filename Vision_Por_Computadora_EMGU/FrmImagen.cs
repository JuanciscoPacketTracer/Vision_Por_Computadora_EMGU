using Emgu.CV;
using Emgu.CV.CvEnum;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Vision_Por_Computadora_EMGU.UI;
using Vision_Por_Computadora_EMGU.UI.Controls;

namespace Vision_Por_Computadora_EMGU
{
    public partial class FrmImagen : UiPage
    {
        Mat _imagenOriginal;
        Mat _imagenActual;
        List<Rectangle> faces = [];
        List<Rectangle> eyes = [];
        CascadeClassifier face;
        CascadeClassifier eye;
        CascadeClassifier eyeWithGlasses;
        readonly List<string> _imagenes = [];
        int _indiceImagenActual = -1;

        private UiTextBox TbPath = null!;
        private UiButton BtnCargar = null!;
        private UiButton BtnGrises = null!;
        private UiButton BtnHSV = null!;
        private UiButton BtnYCrCb = null!;
        private UiButton BtnBGR = null!;
        private UiButton BtnReconocer = null!;
        private UiButton BtnPrev = null!;
        private UiButton BtnNext = null!;
        private UiButton BtnCerrar = null!;
        private Emgu.CV.UI.ImageBox IBImagen = null!;
        private Emgu.CV.UI.ImageBox IBRostro = null!;
        private Label LblInfo = null!;
        private Label LblInfo2 = null!;
        private UiBadge LblImg = null!;

        public FrmImagen()
        {
            InitializeComponent();
            ConstruirInterfaz();
        }

        private void ConstruirInterfaz()
        {
            SetHeader("Transformación de imágenes",
                "Carga una imagen, cambia su modelo de color y detecta rostros y ojos");

            TableLayoutPanel raiz = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 2,
                RowCount = 2,
                Margin = new Padding(0)
            };
            raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320F));
            raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            TbPath = new UiTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                IconGlyph = Icons.Carpeta,
                PlaceholderText = "Ruta de la imagen",
                Margin = new Padding(0, 0, 16, 12)
            };
            raiz.Controls.Add(TbPath, 0, 0);

            TableLayoutPanel previews = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0, 0, 16, 0)
            };
            previews.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            previews.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            previews.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            previews.Controls.Add(CrearTarjetaPreview("Imagen original", out IBImagen, out LblInfo), 0, 0);
            previews.Controls.Add(CrearTarjetaPreview("Rostros y ojos detectados", out IBRostro, out LblInfo2), 1, 0);
            raiz.Controls.Add(previews, 0, 1);

            LblInfo.Text = "Carga una imagen para ver sus dimensiones";
            LblInfo2.Text = "Sin detecciones todavía";

            UiCard acciones = ConstruirPanelAcciones();
            raiz.Controls.Add(acciones, 1, 0);
            raiz.SetRowSpan(acciones, 2);

            Content.Controls.Add(raiz);
        }

        private static UiCard CrearTarjetaPreview(string titulo, out Emgu.CV.UI.ImageBox imagen, out Label info)
        {
            UiCard tarjeta = new UiCard
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 14, 0),
                Padding = new Padding(16, 14, 16, 12)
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
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));

            Label lblTitulo = new Label
            {
                Text = titulo,
                Font = Theme.Seccion,
                ForeColor = Theme.Texto,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 8)
            };

            imagen = new Emgu.CV.UI.ImageBox();
            Panel marco = Ui.MarcoImagen(imagen);

            info = new Label
            {
                Text = string.Empty,
                Font = Theme.Pequena,
                ForeColor = Theme.TextoSecundario,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0, 6, 0, 0)
            };

            layout.Controls.Add(lblTitulo, 0, 0);
            layout.Controls.Add(marco, 0, 1);
            layout.Controls.Add(info, 0, 2);
            tarjeta.Controls.Add(layout);

            return tarjeta;
        }

        private UiCard ConstruirPanelAcciones()
        {
            UiCard tarjeta = new UiCard
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(18, 16, 18, 16)
            };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 1,
                RowCount = 13
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int i = 0; i < 13; i++)
            {
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            layout.RowStyles[11] = new RowStyle(SizeType.Percent, 100F);

            Label tituloAcciones = Ui.Etiqueta("Acciones");
            layout.Controls.Add(tituloAcciones, 0, 0);

            BtnCargar = CrearBotonAccion("Cargar imagen", Icons.Carpeta, UiButtonKind.Primary);
            BtnCargar.Click += BtnCargar_Click;
            layout.Controls.Add(BtnCargar, 0, 1);

            layout.Controls.Add(Ui.Etiqueta("Modelo de color"), 0, 2);

            BtnGrises = CrearBotonAccion("Grises", string.Empty, UiButtonKind.Outline);
            BtnGrises.Click += BtnGrises_Click;
            layout.Controls.Add(BtnGrises, 0, 3);

            BtnHSV = CrearBotonAccion("HSV", string.Empty, UiButtonKind.Outline);
            BtnHSV.Click += BtnHSV_Click;
            layout.Controls.Add(BtnHSV, 0, 4);

            BtnYCrCb = CrearBotonAccion("YCrCb", string.Empty, UiButtonKind.Outline);
            BtnYCrCb.Click += BtnYCrCb_Click;
            layout.Controls.Add(BtnYCrCb, 0, 5);

            BtnBGR = CrearBotonAccion("Volver a BGR", Icons.Refrescar, UiButtonKind.Ghost);
            BtnBGR.Click += BtnBGR_Click;
            layout.Controls.Add(BtnBGR, 0, 6);

            layout.Controls.Add(Ui.Etiqueta("Detección"), 0, 7);

            BtnReconocer = CrearBotonAccion("Detectar rostros", Icons.Rostro, UiButtonKind.Accent);
            BtnReconocer.Click += BtnReconocer_Click;
            layout.Controls.Add(BtnReconocer, 0, 8);

            layout.Controls.Add(Ui.Etiqueta("Navegación"), 0, 9);

            TableLayoutPanel navegacion = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 34,
                BackColor = Color.Transparent,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0, 2, 0, 0)
            };
            navegacion.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            navegacion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            navegacion.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            navegacion.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));

            BtnPrev = new UiButton
            {
                Kind = UiButtonKind.Outline,
                IconGlyph = Icons.Izquierda,
                Size = new Size(40, 32),
                Margin = new Padding(0),
                TabIndex = 0
            };
            BtnPrev.Click += BtnPrev_Click;

            LblImg = new UiBadge
            {
                Text = "Sin imagen",
                Dock = DockStyle.Fill,
                Margin = new Padding(6, 3, 6, 3)
            };

            BtnNext = new UiButton
            {
                Kind = UiButtonKind.Outline,
                IconGlyph = Icons.Derecha,
                Size = new Size(40, 32),
                Margin = new Padding(0),
                TabIndex = 1
            };
            BtnNext.Click += BtnNext_Click;

            navegacion.Controls.Add(BtnPrev, 0, 0);
            navegacion.Controls.Add(LblImg, 1, 0);
            navegacion.Controls.Add(BtnNext, 2, 0);
            layout.Controls.Add(navegacion, 0, 10);

            Label informacion = new Label
            {
                Text = "Formatos admitidos: JPG, PNG y BMP.\nLos clasificadores se cargan desde la carpeta data\\.",
                Font = Theme.Pequena,
                ForeColor = Theme.TextoTenue,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft,
                Margin = new Padding(0, 8, 0, 8)
            };
            layout.Controls.Add(informacion, 0, 11);

            BtnCerrar = CrearBotonAccion("Cerrar", Icons.Cancelar, UiButtonKind.Danger);
            BtnCerrar.Click += BtnCerrar_Click;
            BtnCerrar.Anchor = AnchorStyles.Bottom;
            layout.Controls.Add(BtnCerrar, 0, 12);

            tarjeta.Controls.Add(layout);
            return tarjeta;
        }

        private static UiButton CrearBotonAccion(string texto, string icono, UiButtonKind kind)
        {
            return new UiButton
            {
                Kind = kind,
                Text = texto,
                IconGlyph = icono,
                Dock = DockStyle.Top,
                Height = 40,
                Margin = new Padding(0, 4, 0, 0)
            };
        }

        private void MostrarInformacion()
        {
            if (_imagenActual == null) return;
            LblInfo.Text = string.Format(
                "Filas de pixeles: {0} Columnas de pixeles: {1} Canales de color: {2}",
                _imagenActual.Rows,
                _imagenActual.Cols,
                _imagenActual.NumberOfChannels);
        }
        private void ActualizarVista()
        {
            if (_imagenActual == null) return;

            IBImagen.Image = _imagenActual;
            MostrarInformacion();
        }
        private void CargarImagenDesdeRuta(string ruta)
        {
            _imagenOriginal = CvInvoke.Imread(ruta, ImreadModes.ColorBgr);
            _imagenActual = _imagenOriginal.Clone();
            IBImagen.Image = _imagenActual;
            IBRostro.Image = _imagenActual;
            IBRostro.Visible = false;
            TbPath.Text = ruta;
            LblImg.Text = $"{Path.GetFileName(ruta)} ({_indiceImagenActual + 1}/{_imagenes.Count})";
            MostrarInformacion();
            BtnReconocer.Visible = true;
        }

        

        private void BtnCargar_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog ofd = new();
            ofd.Title = "Selecciona una imagen";
            ofd.Filter = "Image Files | *.jpg;*.jpeg;*.png;*.bmp";
            ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                _indiceImagenActual = -1;
                CargarImagenDesdeRuta(ofd.FileName);
                LblImg.Text = Path.GetFileName(ofd.FileName);
            }
        }
        private void CargarImagenPorIndice(int indice)
        {
            if (_imagenes.Count == 0) return;
            if (indice < 0 || indice >= _imagenes.Count) return;

            _indiceImagenActual = indice;
            CargarImagenDesdeRuta(_imagenes[_indiceImagenActual]);
        }

        private void BtnGrises_Click(object? sender, EventArgs e)
        {
            if (_imagenOriginal == null) return;
            Mat gray = new();
            CvInvoke.CvtColor(_imagenOriginal, gray, ColorConversion.Bgr2Gray);
            _imagenActual = gray;
            ActualizarVista();
        }

        private void BtnHSV_Click(object? sender, EventArgs e)
        {
            if (_imagenActual == null) return;
            _imagenActual = _imagenOriginal.Clone();
            Mat hsv = new();
            CvInvoke.CvtColor(_imagenActual, hsv, ColorConversion.Bgr2Hsv);
            _imagenActual = hsv;
            ActualizarVista();
        }

        private void BtnYCrCb_Click(object? sender, EventArgs e)
        {
            if (_imagenActual == null) return;
            _imagenActual = _imagenOriginal.Clone();
            Mat ycrcb = new();
            CvInvoke.CvtColor(_imagenActual, ycrcb, ColorConversion.Bgr2YCrCb);
            _imagenActual = ycrcb;
            ActualizarVista();
        }

        private void BtnBGR_Click(object? sender, EventArgs e)
        {
            if (_imagenOriginal == null) return;
            _imagenActual = _imagenOriginal.Clone();
            ActualizarVista();
        }

        private void BtnCerrar_Click(object? sender, EventArgs e)
        {
            var img = IBImagen.Image;
            IBImagen.Image = null;
            img?.Dispose();
            this.Close();
        }

        private static string GetCascadePath(string fileName)
        {
            string[] possiblePaths =
            [
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", fileName),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "data", fileName),
            ];

            foreach (var path in possiblePaths)
            {
                string fullPath = Path.GetFullPath(path);
                if (File.Exists(fullPath))
                {
                    return fullPath;
                }
            }

            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", fileName);
        }

        private void InitializeCascadeClassifiers()
        {
            try
            {
                string facePath = GetCascadePath("haarcascade_frontalface_alt.xml");
                string eyePath = GetCascadePath("haarcascade_eye.xml");
                string eyeGlassesPath = GetCascadePath("haarcascade_eye_tree_eyeglasses.xml");

                if (!File.Exists(facePath))
                {
                    MessageBox.Show($"Archivo no encontrado: {facePath}\n\nPor favor, descarga haarcascade_frontalface_alt.xml desde:\nhttps://github.com/opencv/opencv/tree/master/data/haarcascades\ny colócalo en la carpeta 'data' del proyecto.",
                        "Error de configuración", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!File.Exists(eyePath))
                {
                    MessageBox.Show($"Archivo no encontrado: {eyePath}\n\nPor favor, descarga haarcascade_eye.xml desde:\nhttps://github.com/opencv/opencv/tree/master/data/haarcascades\ny colócalo en la carpeta 'data' del proyecto.",
                        "Error de configuración", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!File.Exists(eyeGlassesPath))
                {
                    MessageBox.Show($"Archivo no encontrado: {eyeGlassesPath}\n\nPor favor, descarga haarcascade_eye_tree_eyeglasses.xml desde:\nhttps://github.com/opencv/opencv/tree/master/data/haarcascades\ny colócalo en la carpeta 'data' del proyecto.",
                        "Error de configuración", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                face = new CascadeClassifier(facePath);
                eye = new CascadeClassifier(eyePath);
                eyeWithGlasses = new CascadeClassifier(eyeGlassesPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al inicializar clasificadores: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmImagen_Load(object? sender, EventArgs e)
        {
            InitializeCascadeClassifiers();
            IBRostro.Visible = false;
            BtnReconocer.Visible = false;

            const string rutaFotos = @"C:\FOTOS";
            _imagenes.Clear();

            if (Directory.Exists(rutaFotos))
            {
                _imagenes.AddRange(Directory.GetFiles(rutaFotos, "*.JPG"));
                _imagenes.Sort(StringComparer.OrdinalIgnoreCase);
            }

            if (_imagenes.Count > 0)
            {
                CargarImagenPorIndice(0);
                BtnPrev.Enabled = true;
                BtnNext.Enabled = true;
            }
            else
            {
                LblImg.Text = "Sin imágenes en C:\\FOTOS";
                BtnPrev.Enabled = false;
                BtnNext.Enabled = false;
            }
        }
        private void BtnReconocer_Click(object? sender, EventArgs e)
        {
            if (_imagenOriginal == null)
            {
                MessageBox.Show("Por favor, carga una imagen primero.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (face == null || eye == null || eyeWithGlasses == null)
            {
                MessageBox.Show("No se pudieron inicializar los clasificadores. Verifica los archivos XML en la carpeta data.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int totalEyes = 0;
                int peopleWithGlasses = 0;

                Mat grayImage = new();
                if (_imagenOriginal.NumberOfChannels == 3)
                {
                    CvInvoke.CvtColor(_imagenOriginal, grayImage, ColorConversion.Bgr2Gray);
                }
                else
                {
                    grayImage = _imagenOriginal.Clone();
                }

                faces = [.. face.DetectMultiScale(grayImage, 1.2, 10)];
                Mat resultImage = _imagenOriginal.Clone();
                foreach (Rectangle faceRect in faces)
                {
                    CvInvoke.Rectangle(resultImage, faceRect, new Emgu.CV.Structure.MCvScalar(255, 0, 0), 2);
                    using Mat faceROI = new(grayImage, faceRect);

                    Rectangle[] eyesNormal = eye.DetectMultiScale(faceROI, 1.2, 10);
                    Rectangle[] eyesGlasses = eyeWithGlasses.DetectMultiScale(faceROI, 1.1, 8);

                    bool hasGlasses = eyesGlasses.Length > 0;
                    if (hasGlasses) peopleWithGlasses++;

                    Rectangle[] eyesToDraw = eyesNormal.Length >= eyesGlasses.Length ? eyesNormal : eyesGlasses;
                    eyes = [.. eyesToDraw];
                    totalEyes += eyesToDraw.Length;

                    foreach (Rectangle eyeRect in eyesToDraw)
                    {
                        Rectangle adjustedEyeRect = new(
                            faceRect.X + eyeRect.X,
                            faceRect.Y + eyeRect.Y,
                            eyeRect.Width,
                            eyeRect.Height);
                        CvInvoke.Rectangle(resultImage, adjustedEyeRect, new Emgu.CV.Structure.MCvScalar(0, 255, 0), 2);
                    }
                }
                IBRostro.Visible = true;
                IBRostro.Image = resultImage;
                LblInfo2.Text = $"Rostros detectados: {faces.Count} | Ojos detectados: {totalEyes}";
                grayImage.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error durante el reconocimiento de rostros: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPrev_Click(object? sender, EventArgs e)
        {
            if (_imagenes.Count == 0) return;
            int nuevoIndice = _indiceImagenActual <= 0 ? _imagenes.Count - 1 : _indiceImagenActual - 1;
            CargarImagenPorIndice(nuevoIndice);
        }

        private void BtnNext_Click(object? sender, EventArgs e)
        {
            if (_imagenes.Count == 0) return;
            int nuevoIndice = _indiceImagenActual >= _imagenes.Count - 1 ? 0 : _indiceImagenActual + 1;
            CargarImagenPorIndice(nuevoIndice);
        }
    }
}
