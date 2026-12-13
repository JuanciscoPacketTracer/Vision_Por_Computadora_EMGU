using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Vision_Por_Computadora_EMGU.UI;
using Vision_Por_Computadora_EMGU.UI.Controls;

namespace Vision_Por_Computadora_EMGU
{
    public partial class FrmVideo : UiPage
    {
        private Emgu.CV.UI.ImageBox IBVideo = null!;
        private UiButton BtnFlipH = null!;
        private UiButton BtnFlipV = null!;
        private UiButton BtnCerrar = null!;
        private UiButton BtnCargar = null!;
        private UiButton BtnReconocer = null!;
        private UiButton btnCargarArchivo = null!;
        private RadioButton RBGris = null!;
        private RadioButton RBColor = null!;
        private UiSlider SBBrillo = null!;
        private UiSlider SBContraste = null!;
        private UiSlider SBNitidez = null!;
        private UiBadge LblValueBrillo = null!;
        private UiBadge LblValueContraste = null!;
        private UiBadge LblValueNitidez = null!;

        public FrmVideo()
        {
            InitializeComponent();
            ConstruirInterfaz();
        }

        private VideoCapture? captureVideo;
        private Thread? captureThread;
        private readonly object _paramsLock = new();
        private int _brightness = 0;
        private double _contrast = 1.0;
        private double _sharpness = 0.0;
        private volatile bool _running = false;
        private readonly object _imgLock = new();
        private bool _flipHorizontal = false;
        private bool _flipVertical = false;
        private bool _faceRecognitionEnabled = false;
        private CascadeClassifier? _faceCascade;
        private CascadeClassifier? _eyeCascade;

        private void ConstruirInterfaz()
        {
            SetHeader("Reconocimiento por video",
                "Activa la webcam o abre un archivo y ajusta la imagen en vivo");

            TableLayoutPanel raiz = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0)
            };
            raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 330F));
            raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            raiz.Controls.Add(CrearTarjetaVideo(), 0, 0);
            raiz.Controls.Add(CrearTarjetaControles(), 1, 0);
            Content.Controls.Add(raiz);
        }

        private UiCard CrearTarjetaVideo()
        {
            UiCard tarjeta = new UiCard
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 16, 0),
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

            Label titulo = new Label
            {
                Text = "Vista en vivo",
                Font = Theme.Seccion,
                ForeColor = Theme.Texto,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 8)
            };

            layout.Controls.Add(titulo, 0, 0);

            IBVideo = new Emgu.CV.UI.ImageBox();
            layout.Controls.Add(Ui.MarcoImagen(IBVideo), 0, 1);
            tarjeta.Controls.Add(layout);

            return tarjeta;
        }

        private UiCard CrearTarjetaControles()
        {
            UiCard tarjeta = new UiCard
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(16, 14, 16, 14)
            };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 1,
                RowCount = 19
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int i = 0; i < 19; i++)
            {
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            layout.RowStyles[17] = new RowStyle(SizeType.Percent, 100F);

            layout.Controls.Add(EtiquetaSeccion("Controles"), 0, 0);
            layout.Controls.Add(EtiquetaSeccion("Fuente"), 0, 1);

            BtnCargar = CrearBotonControles("Activar webcam", Icons.Camara, UiButtonKind.Primary);
            BtnCargar.Click += BtnCargar_Click;
            layout.Controls.Add(BtnCargar, 0, 2);

            btnCargarArchivo = CrearBotonControles("Abrir video", Icons.Carpeta, UiButtonKind.Outline);
            btnCargarArchivo.Click += btnCargarArchivo_Click;
            layout.Controls.Add(btnCargarArchivo, 0, 3);

            layout.Controls.Add(EtiquetaSeccion("Vista"), 0, 4);

            FlowLayoutPanel vista = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoSize = true,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 2, 0, 6)
            };

            RBColor = new RadioButton { Text = "Color", TabIndex = 0 };
            RBGris = new RadioButton { Text = "Grises", TabIndex = 1 };
            Ui.EstilizarRadioComoBoton(RBColor);
            Ui.EstilizarRadioComoBoton(RBGris);
            vista.Controls.Add(RBColor);
            vista.Controls.Add(RBGris);
            layout.Controls.Add(vista, 0, 5);

            layout.Controls.Add(EtiquetaSeccion("Ajustes"), 0, 6);

            SBBrillo = new UiSlider { Minimum = 0, Maximum = 100, Value = 50, TabIndex = 2, Dock = DockStyle.Top };
            SBContraste = new UiSlider { Minimum = 0, Maximum = 100, Value = 50, TabIndex = 3, Dock = DockStyle.Top };
            SBNitidez = new UiSlider { Minimum = 0, Maximum = 100, Value = 0, TabIndex = 4, Dock = DockStyle.Top };

            LblValueBrillo = new UiBadge { Text = "50%", Size = new Size(52, 22), Margin = new Padding(0, 0, 0, 2) };
            LblValueContraste = new UiBadge { Text = "50%", Size = new Size(52, 22), Margin = new Padding(0, 0, 0, 2) };
            LblValueNitidez = new UiBadge { Text = "0%", Size = new Size(52, 22), Margin = new Padding(0, 0, 0, 2) };

            layout.Controls.Add(CrearFilaAjuste("Brillo", LblValueBrillo), 0, 7);
            layout.Controls.Add(SBBrillo, 0, 8);
            layout.Controls.Add(CrearFilaAjuste("Contraste", LblValueContraste), 0, 9);
            layout.Controls.Add(SBContraste, 0, 10);
            layout.Controls.Add(CrearFilaAjuste("Nitidez", LblValueNitidez), 0, 11);
            layout.Controls.Add(SBNitidez, 0, 12);

            layout.Controls.Add(EtiquetaSeccion("Acciones"), 0, 13);

            BtnFlipH = CrearBotonControles("Voltear horizontal", Icons.Izquierda, UiButtonKind.Outline);
            BtnFlipH.Click += BtnFlipH_Click;
            layout.Controls.Add(BtnFlipH, 0, 14);

            BtnFlipV = CrearBotonControles("Voltear vertical", Icons.Abajo, UiButtonKind.Outline);
            BtnFlipV.Click += BtnFlipV_Click;
            layout.Controls.Add(BtnFlipV, 0, 15);

            BtnReconocer = CrearBotonControles("Detectar rostros", Icons.Rostro, UiButtonKind.Accent);
            BtnReconocer.Click += BtnReconocer_Click;
            layout.Controls.Add(BtnReconocer, 0, 16);

            BtnCerrar = CrearBotonControles("Cerrar", Icons.Cancelar, UiButtonKind.Danger);
            BtnCerrar.Click += BtnCerrar_Click;
            layout.Controls.Add(BtnCerrar, 0, 18);

            SBBrillo.ValueChanged += SBBrillo_Scroll;
            SBContraste.ValueChanged += SBContraste_Scroll;
            SBNitidez.ValueChanged += SBNitidez_Scroll;

            tarjeta.Controls.Add(layout);
            return tarjeta;
        }

        private static Control CrearFilaAjuste(string texto, UiBadge valor)
        {
            TableLayoutPanel fila = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.Transparent,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0, 6, 0, 2)
            };
            fila.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            fila.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
            fila.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Label etiqueta = new Label
            {
                Text = texto,
                Font = Theme.Cuerpo,
                ForeColor = Theme.TextoSecundario,
                AutoSize = true,
                Margin = new Padding(0, 3, 0, 0)
            };

            valor.Anchor = AnchorStyles.Right;
            fila.Controls.Add(etiqueta, 0, 0);
            fila.Controls.Add(valor, 1, 0);
            return fila;
        }

        private static Label EtiquetaSeccion(string texto)
        {
            Label etiqueta = Ui.Etiqueta(texto);
            etiqueta.Margin = new Padding(0, 10, 0, 2);
            return etiqueta;
        }

        private static UiButton CrearBotonControles(string texto, string icono, UiButtonKind kind)
        {
            return new UiButton
            {
                Kind = kind,
                Text = texto,
                IconGlyph = icono,
                Dock = DockStyle.Top,
                Height = 38,
                Margin = new Padding(0, 3, 0, 0)
            };
        }

        private void DisplayWebCam()
        {
            ConvolutionKernelF kernelSharpen = new(new float[,]
    {
        { 0f, -1f,  0f },
        { -1f, 5f, -1f },
        { 0f, -1f,  0f }
    });

            while (_running && captureVideo != null)
            {
                try
                {
                    using (Mat frame = captureVideo.QueryFrame())
                    {
                        if (frame == null || frame.IsEmpty)
                        {
                            Thread.Sleep(10);
                            continue;
                        }

                        int b; double c; double n; bool flipH; bool flipV; bool detectFaces;
                        lock (_paramsLock)
                        {
                            b = _brightness;
                            c = _contrast;
                            n = _sharpness;
                            flipH = _flipHorizontal;
                            flipV = _flipVertical;
                            detectFaces = _faceRecognitionEnabled;
                        }

                        using Mat adjusted = new();
                        using Mat flipped = new();
                        using Mat resized = new();
                        frame.ConvertTo(adjusted, frame.Depth, c, b);

                        // Apply flip transformations
                        Mat flipTarget = adjusted;
                        if (flipH || flipV)
                        {
                            flipTarget = flipped;
                            if (flipH && flipV)
                            {
                                CvInvoke.Flip(adjusted, flipTarget, FlipType.Both);
                            }
                            else if (flipH)
                            {
                                CvInvoke.Flip(adjusted, flipTarget, FlipType.Horizontal);
                            }
                            else
                            {
                                CvInvoke.Flip(adjusted, flipTarget, FlipType.Vertical);
                            }
                        }

                        int passes = (int)Math.Round(n * 3.0); // 0..3
                        for (int i = 0; i < passes; i++)
                            CvInvoke.Filter2D(flipTarget, flipTarget, kernelSharpen, new Point(-1, -1));

                        if (detectFaces && _faceCascade != null && _eyeCascade != null)
                        {
                            using Mat gray = new();
                            CvInvoke.CvtColor(flipTarget, gray, ColorConversion.Bgr2Gray);
                            CvInvoke.EqualizeHist(gray, gray);

                            Rectangle[] faces = _faceCascade.DetectMultiScale(gray, 1.1, 6, new Size(60, 60));
                            foreach (var faceRect in faces)
                            {
                                CvInvoke.Rectangle(flipTarget, faceRect, new MCvScalar(255, 0, 0), 2);

                                using Mat faceRoi = new(gray, faceRect);
                                Rectangle[] eyes = _eyeCascade.DetectMultiScale(faceRoi, 1.1, 8, new Size(18, 18));
                                foreach (var eyeRect in eyes)
                                {
                                    Rectangle adjustedEyeRect = new(
                                        faceRect.X + eyeRect.X,
                                        faceRect.Y + eyeRect.Y,
                                        eyeRect.Width,
                                        eyeRect.Height);
                                    CvInvoke.Rectangle(flipTarget, adjustedEyeRect, new MCvScalar(0, 255, 0), 2);
                                }
                            }
                        }

                        CvInvoke.Resize(flipTarget, resized, IBVideo.Size);

                        Mat displayMat = null;
                        if (RBColor.Checked)
                        {
                            displayMat = resized.Clone();
                        }
                        else
                        {
                            displayMat = new Mat();
                            CvInvoke.CvtColor(resized, displayMat, ColorConversion.Bgr2Gray);
                        }

                        if (IBVideo.IsHandleCreated)
                        {
                            IBVideo.BeginInvoke((MethodInvoker)delegate
                            {
                                lock (_imgLock)
                                {
                                    var old = IBVideo.Image;
                                    IBVideo.Image = displayMat;
                                    if (old != null && old is Mat oldMat) oldMat.Dispose();
                                }
                            });
                        }
                        else
                        {
                            displayMat?.Dispose();
                        }
                    }

                    Thread.Sleep(30);
                }
                catch
                {
                    Thread.Sleep(50);
                }
            }
        }
        private void BtnCargar_Click(object? sender, EventArgs e)
        {
            if (_running) return;
            captureVideo = new VideoCapture();

            if (!captureVideo.IsOpened)
            {
                MessageBox.Show("No se pudo abrir la cámara.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                captureVideo?.Dispose();
                captureVideo = null;
                return;
            }

            _running = true;
            captureThread = new Thread(DisplayWebCam)
            {
                IsBackground = true
            };
            captureThread.Start();
        }

        private void BtnFlipH_Click(object? sender, EventArgs e)
        {
            if (captureVideo == null || !captureVideo.IsOpened)
            {
                MessageBox.Show("Por favor, carga un video primero.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lock (_paramsLock)
            {
                _flipHorizontal = !_flipHorizontal;
            }
        }

        private void BtnFlipV_Click(object? sender, EventArgs e)
        {
            if (captureVideo == null || !captureVideo.IsOpened)
            {
                MessageBox.Show("Por favor, carga un video primero.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lock (_paramsLock)
            {
                _flipVertical = !_flipVertical;
            }
        }
        private void StopCapture()
        {
            _running = false;

            if (captureThread != null)
            {
                try { captureThread.Join(500); }
                catch { }
                captureThread = null;
            }

            if (captureVideo != null)
            {
                try { captureVideo.Dispose(); }
                catch { }
                captureVideo = null;
            }
            lock (_imgLock)
            {
                if (IBVideo.Image != null)
                {
                    try
                    {
                        if (IBVideo.Image is Mat mat)
                        {
                            mat.Dispose();
                        }
                        IBVideo.Image = null;
                    }
                    catch { }
                }
            }
        }
        private void BtnCerrar_Click(object? sender, EventArgs e)
        {
            StopCapture();
            this.Close();
        }

        private void SBBrillo_Scroll(object? sender, EventArgs e)
        {
            int b = (SBBrillo.Value - 50) * 2;
            lock (_paramsLock) _brightness = b;

            LblValueBrillo.Text = SBBrillo.Value + "%";
        }

        private void SBContraste_Scroll(object? sender, EventArgs e)
        {
            double c = SBContraste.Value / 50.0;
            lock (_paramsLock) _contrast = c;

            LblValueContraste.Text = SBContraste.Value + "%";
        }

        private void SBNitidez_Scroll(object? sender, EventArgs e)
        {
            double n = SBNitidez.Value / 100.0;
            lock (_paramsLock) _sharpness = n;
            LblValueNitidez.Text = SBNitidez.Value + "%";
        }

        private void FrmVideo_FormClosing(object? sender, FormClosingEventArgs e)
        {
            StopCapture();
            StopVideoPlayback();
        }

        private void FrmVideo_Load(object? sender, EventArgs e)
        {
            RBColor.Checked = true;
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

        private bool EnsureFaceCascadeLoaded()
        {
            if (_faceCascade != null && _eyeCascade != null) return true;

            string facePath = GetCascadePath("haarcascade_frontalface_alt.xml");
            string eyePath = GetCascadePath("haarcascade_eye.xml");

            if (!File.Exists(facePath))
            {
                MessageBox.Show($"Archivo no encontrado: {facePath}\n\nPor favor, descarga haarcascade_frontalface_alt.xml desde:\nhttps://github.com/opencv/opencv/tree/master/data/haarcascades\ny colócalo en la carpeta 'data' del proyecto.",
                    "Error de configuración", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!File.Exists(eyePath))
            {
                MessageBox.Show($"Archivo no encontrado: {eyePath}\n\nPor favor, descarga haarcascade_eye.xml desde:\nhttps://github.com/opencv/opencv/tree/master/data/haarcascades\ny colócalo en la carpeta 'data' del proyecto.",
                    "Error de configuración", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                _faceCascade ??= new CascadeClassifier(facePath);
                _eyeCascade ??= new CascadeClassifier(eyePath);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al inicializar clasificadores: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void BtnReconocer_Click(object? sender, EventArgs e)
        {
            if (captureVideo == null || !captureVideo.IsOpened || !_running)
            {
                MessageBox.Show("Por favor, carga un video primero.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lock (_paramsLock)
            {
                if (!_faceRecognitionEnabled)
                {
                    if (!EnsureFaceCascadeLoaded()) return;
                    _faceRecognitionEnabled = true;
                    BtnReconocer.Text = "Detener detección";
                    BtnReconocer.IconGlyph = Icons.Pausa;
                }
                else
                {
                    _faceRecognitionEnabled = false;
                    BtnReconocer.Text = "Detectar rostros";
                    BtnReconocer.IconGlyph = Icons.Rostro;
                }
            }
        }

        private VideoCapture? _videoCapture;
        private Thread? _videoThread;
        private volatile bool _videoPlaybackRunning = false;

        private void btnCargarArchivo_Click(object? sender, EventArgs e)
        {
            if (_videoPlaybackRunning) return;

            OpenFileDialog pof = new();
            pof.Title = "Selecciona un video";
            pof.Filter = "Video Files | *.mp4;*.avi;*.mov;*.mkv";

            if (pof.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _videoCapture = new VideoCapture(pof.FileName);

                    if (!_videoCapture.IsOpened)
                    {
                        MessageBox.Show("No se pudo abrir el video.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        _videoCapture?.Dispose();
                        _videoCapture = null;
                        return;
                    }

                    _videoPlaybackRunning = true;
                    _videoThread = new Thread(DisplayWebCam2)
                    {
                        IsBackground = true
                    };
                    _videoThread.Start();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al cargar el video: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    _videoCapture?.Dispose();
                    _videoCapture = null;
                }
            }
        }

        private void DisplayWebCam2()
        {
            while (_videoPlaybackRunning && _videoCapture != null && _videoCapture.IsOpened)
            {
                try
                {
                    using (Mat frame = _videoCapture.QueryFrame())
                    {
                        if (frame == null || frame.IsEmpty)
                        {
                            break;
                        }
                        using (Mat resized = new())
                        {
                            CvInvoke.Resize(frame, resized, IBVideo.Size);
                            Mat displayMat = resized.Clone();
                            if (IBVideo.IsHandleCreated)
                            {
                                IBVideo.BeginInvoke((MethodInvoker)delegate
                                {
                                    lock (_imgLock)
                                    {
                                        var old = IBVideo.Image;
                                        IBVideo.Image = displayMat;
                                        if (old != null && old is Mat oldMat) oldMat.Dispose();
                                    }
                                });
                            }
                            else
                            {
                                displayMat?.Dispose();
                            }
                        }
                    }

                    Thread.Sleep(25);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error durante la reproducción: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
                }
            }

            StopVideoPlayback();
        }

        private void StopVideoPlayback()
        {
            _videoPlaybackRunning = false;

            if (_videoThread != null)
            {
                try { _videoThread.Join(500); }
                catch { }
                _videoThread = null;
            }

            if (_videoCapture != null)
            {
                try { _videoCapture.Dispose(); }
                catch { }
                _videoCapture = null;
            }

            lock (_imgLock)
            {
                if (IBVideo.Image != null)
                {
                    try
                    {
                        if (IBVideo.Image is Mat mat)
                        {
                            mat.Dispose();
                        }
                        IBVideo.Image = null;
                    }
                    catch { }
                }
            }
        }
    }
}
