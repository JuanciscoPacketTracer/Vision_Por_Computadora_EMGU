using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using Vision_Por_Computadora_EMGU.UI;
using Vision_Por_Computadora_EMGU.UI.Controls;

namespace Vision_Por_Computadora_EMGU
{
    public partial class FrmReconoce2 : UiPage
    {
        /// <summary>
        /// Cadena de conexión tomada de la configuración (appsettings.local.json o variables de entorno).
        /// Nunca se escribe en el código fuente.
        /// </summary>
        private static string ConnectionString => AppConfig.MySql.ConnectionString;

        private static bool _avisoConfiguracionMostrado;

        /// <summary>
        /// Silencia los avisos modales de base de datos durante las capturas y pruebas
        /// de interfaz. En producción siempre debe permanecer en <c>false</c>.
        /// </summary>
        public static bool Silencioso { get; set; }

        private enum RecognitionMode
        {
            Personas,
            Carros,
            Gatos
        }

        private Mat? _imagenOriginal;
        private Mat? _imagenActual;
        private VideoCapture? _captureVideo;
        private Thread? _captureThread;
        private volatile bool _running;

        private VideoCapture? _videoCapture;
        private Thread? _videoThread;
        private volatile bool _videoPlaybackRunning;
        private volatile bool _isPaused;
        private readonly object _pauseLock = new();
        private readonly object _paramsLock = new();
        private readonly object _imgLock = new();
        private readonly object _facesLock = new();

        private RecognitionMode _recognitionMode = RecognitionMode.Personas;
        private CascadeClassifier? _faceDetector;
        private CascadeClassifier? _eyeDetector;

        private readonly List<Mat> _detectedFaces = new();
        private int _currentFaceIndex;

        private int _selectedRostroId = -1;
        private string? _selectedRostroNombre;
        private DateTime? _selectedRostroFecha;

        private Emgu.CV.UI.ImageBox IBMedia = null!;
        private Emgu.CV.UI.ImageBox IBRostro = null!;
        private Emgu.CV.UI.ImageBox IBAlmacenada = null!;
        private DataGridView dataGridView1 = null!;
        private UiButton BtnFoto = null!;
        private UiButton BtnVideo = null!;
        private UiButton BtnArchivoVideo = null!;
        private UiButton BtnPausa = null!;
        private UiButton BtnLeft = null!;
        private UiButton BtnRight = null!;
        private UiButton BtnGuardar = null!;
        private UiButton BtnEmail = null!;
        private UiButton BtnCerrar = null!;
        private RadioButton RbPersonas = null!;
        private RadioButton RbGatos = null!;
        private RadioButton RbCarros = null!;
        private UiTextBox TbNombre = null!;
        private UiTextBox TbFecha = null!;
        private UiTextBox TbHora = null!;
        private UiTextBox TbEmail = null!;
        private UiBadge lblcount = null!;

        public FrmReconoce2()
        {
            InitializeComponent();
            _recognitionMode = RecognitionMode.Personas;
            ConstruirInterfaz();
        }

        private void ConstruirInterfaz()
        {
            SetHeader("Reconocimiento de rostros",
                "Detecta personas, gatos o placas; guarda el registro y envíalo por correo");

            TableLayoutPanel raiz = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0)
            };
            raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 288F));
            raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 408F));
            raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            raiz.Controls.Add(CrearTarjetaMedia(), 0, 0);
            raiz.Controls.Add(CrearColumnaRostros(), 1, 0);
            raiz.Controls.Add(CrearTarjetaRegistros(), 2, 0);
            Content.Controls.Add(raiz);
        }

        private UiCard CrearTarjetaMedia()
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
                RowCount = 4
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Label titulo = new Label
            {
                Text = "Cámara o video",
                Font = Theme.Seccion,
                ForeColor = Theme.Texto,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 8)
            };

            IBMedia = new Emgu.CV.UI.ImageBox();
            Panel marco = Ui.MarcoImagen(IBMedia);

            FlowLayoutPanel modos = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoSize = true,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 10, 0, 4)
            };

            RbPersonas = new RadioButton { Text = "Personas", TabIndex = 1 };
            RbGatos = new RadioButton { Text = "Gatos", TabIndex = 2 };
            RbCarros = new RadioButton { Text = "Carros", TabIndex = 3 };
            Ui.EstilizarRadioComoBoton(RbPersonas);
            Ui.EstilizarRadioComoBoton(RbGatos);
            Ui.EstilizarRadioComoBoton(RbCarros);
            RbPersonas.Size = new Size(96, 32);
            RbGatos.Size = new Size(96, 32);
            RbCarros.Size = new Size(96, 32);

            RbPersonas.Checked = true;
            RbPersonas.CheckedChanged += RecognitionMode_CheckedChanged;
            RbGatos.CheckedChanged += RecognitionMode_CheckedChanged;
            RbCarros.CheckedChanged += RecognitionMode_CheckedChanged;

            modos.Controls.Add(RbPersonas);
            modos.Controls.Add(RbGatos);
            modos.Controls.Add(RbCarros);

            FlowLayoutPanel acciones = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoSize = true,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 6, 0, 0)
            };

            BtnFoto = CrearBoton("Cargar foto", Icons.Imagen, UiButtonKind.Outline, 4, 116);
            BtnFoto.Click += BtnFoto_Click;

            BtnVideo = CrearBoton("Webcam", Icons.Camara, UiButtonKind.Primary, 5, 108);
            BtnVideo.Click += BtnVideo_Click;

            BtnArchivoVideo = CrearBoton("Video", Icons.Video, UiButtonKind.Outline, 6, 96);
            BtnArchivoVideo.Click += BtnArchivoVideo_Click;

            BtnPausa = CrearBoton("Pausar", Icons.Pausa, UiButtonKind.Accent, 7, 104);
            BtnPausa.Enabled = false;
            BtnPausa.Click += BtnPausa_Click;

            acciones.Controls.Add(BtnFoto);
            acciones.Controls.Add(BtnVideo);
            acciones.Controls.Add(BtnArchivoVideo);
            acciones.Controls.Add(BtnPausa);

            layout.Controls.Add(titulo, 0, 0);
            layout.Controls.Add(marco, 0, 1);
            layout.Controls.Add(modos, 0, 2);
            layout.Controls.Add(acciones, 0, 3);
            tarjeta.Controls.Add(layout);
            return tarjeta;
        }

        private Control CrearColumnaRostros()
        {
            TableLayoutPanel columna = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0)
            };
            columna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            columna.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            columna.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));

            columna.Controls.Add(CrearTarjetaRostroDetectado(), 0, 0);
            columna.Controls.Add(CrearTarjetaRostroAlmacenado(), 0, 1);
            return columna;
        }

        private UiCard CrearTarjetaRostroDetectado()
        {
            UiCard tarjeta = new UiCard
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 16, 12),
                Padding = new Padding(14, 12, 14, 12)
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

            Label titulo = new Label
            {
                Text = "Rostro detectado",
                Font = Theme.Seccion,
                ForeColor = Theme.Texto,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 6)
            };

            IBRostro = new Emgu.CV.UI.ImageBox();
            Panel marco = Ui.MarcoImagen(IBRostro);

            TableLayoutPanel navegacion = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 30,
                BackColor = Color.Transparent,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0, 8, 0, 0)
            };
            navegacion.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 36F));
            navegacion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            navegacion.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 36F));
            navegacion.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));

            BtnLeft = new UiButton
            {
                Kind = UiButtonKind.Outline,
                IconGlyph = Icons.Izquierda,
                Size = new Size(34, 28),
                Margin = new Padding(0),
                TabIndex = 8
            };
            BtnLeft.Click += BtnLeft_Click;

            lblcount = new UiBadge
            {
                Text = "0/0",
                Dock = DockStyle.Fill,
                Margin = new Padding(5, 2, 5, 2)
            };

            BtnRight = new UiButton
            {
                Kind = UiButtonKind.Outline,
                IconGlyph = Icons.Derecha,
                Size = new Size(34, 28),
                Margin = new Padding(0),
                TabIndex = 9
            };
            BtnRight.Click += BtnRight_Click;

            navegacion.Controls.Add(BtnLeft, 0, 0);
            navegacion.Controls.Add(lblcount, 1, 0);
            navegacion.Controls.Add(BtnRight, 2, 0);

            layout.Controls.Add(titulo, 0, 0);
            layout.Controls.Add(marco, 0, 1);
            layout.Controls.Add(navegacion, 0, 2);
            tarjeta.Controls.Add(layout);
            return tarjeta;
        }

        private UiCard CrearTarjetaRostroAlmacenado()
        {
            UiCard tarjeta = new UiCard
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 16, 0),
                Padding = new Padding(14, 12, 14, 12)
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

            Label titulo = new Label
            {
                Text = "Rostro almacenado",
                Font = Theme.Seccion,
                ForeColor = Theme.Texto,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 6)
            };

            IBAlmacenada = new Emgu.CV.UI.ImageBox();
            Panel marco = Ui.MarcoImagen(IBAlmacenada);

            Label ayuda = new Label
            {
                Text = "Selecciona un registro de la tabla",
                Font = Theme.Pequena,
                ForeColor = Theme.TextoTenue,
                AutoSize = true,
                Margin = new Padding(0, 6, 0, 0)
            };

            layout.Controls.Add(titulo, 0, 0);
            layout.Controls.Add(marco, 0, 1);
            layout.Controls.Add(ayuda, 0, 2);
            tarjeta.Controls.Add(layout);
            return tarjeta;
        }

        private UiCard CrearTarjetaRegistros()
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
                RowCount = 9
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int i = 0; i < 9; i++)
            {
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            layout.RowStyles[1] = new RowStyle(SizeType.Percent, 100F);

            Label titulo = new Label
            {
                Text = "Registros guardados",
                Font = Theme.Seccion,
                ForeColor = Theme.Texto,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 6)
            };

            dataGridView1 = new DataGridView
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 2, 0, 10),
                TabIndex = 10
            };
            Ui.EstilizarGrid(dataGridView1);
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;

            TbNombre = new UiTextBox
            {
                PlaceholderText = "Nombre de la persona",
                TabIndex = 11
            };

            TbFecha = new UiTextBox
            {
                ReadOnly = true,
                TabIndex = 12
            };

            TbHora = new UiTextBox
            {
                ReadOnly = true,
                TabIndex = 13
            };

            TbEmail = new UiTextBox
            {
                PlaceholderText = "correo@ejemplo.com",
                IconGlyph = Icons.Email,
                TabIndex = 14
            };

            TableLayoutPanel acciones = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.Transparent,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0, 8, 0, 0)
            };
            acciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            acciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            acciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
            acciones.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            BtnGuardar = CrearBoton("Guardar", Icons.Guardar, UiButtonKind.Primary, 15, 0);
            BtnGuardar.Dock = DockStyle.Fill;
            BtnGuardar.Margin = new Padding(0, 0, 6, 0);
            BtnGuardar.Click += BtnGuardar_Click;

            BtnEmail = CrearBoton("Enviar correo", Icons.Email, UiButtonKind.Accent, 16, 0);
            BtnEmail.Dock = DockStyle.Fill;
            BtnEmail.Margin = new Padding(0, 0, 6, 0);
            BtnEmail.Click += BtnEmail_Click;

            BtnCerrar = CrearBoton("Cerrar", Icons.Cancelar, UiButtonKind.Danger, 17, 0);
            BtnCerrar.Dock = DockStyle.Fill;
            BtnCerrar.Margin = new Padding(0);
            BtnCerrar.Click += BtnCerrar_Click;

            acciones.Controls.Add(BtnGuardar, 0, 0);
            acciones.Controls.Add(BtnEmail, 1, 0);
            acciones.Controls.Add(BtnCerrar, 2, 0);

            layout.Controls.Add(titulo, 0, 0);
            layout.Controls.Add(dataGridView1, 0, 1);
            layout.Controls.Add(CrearFilaCampo("Nombre", TbNombre), 0, 2);
            layout.Controls.Add(CrearFilaCampo("Fecha", TbFecha), 0, 3);
            layout.Controls.Add(CrearFilaCampo("Hora", TbHora), 0, 4);
            layout.Controls.Add(CrearFilaCampo("Correo", TbEmail), 0, 5);
            layout.Controls.Add(acciones, 0, 7);
            tarjeta.Controls.Add(layout);
            return tarjeta;
        }

        private static Control CrearFilaCampo(string etiqueta, Control campo)
        {
            TableLayoutPanel fila = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.Transparent,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0, 2, 0, 2)
            };
            fila.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 62F));
            fila.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            fila.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Label lbl = new Label
            {
                Text = etiqueta,
                Font = Theme.Cuerpo,
                ForeColor = Theme.TextoSecundario,
                AutoSize = true,
                Margin = new Padding(0, 10, 0, 0)
            };

            campo.Dock = DockStyle.Fill;
            campo.Margin = new Padding(0);
            fila.Controls.Add(lbl, 0, 0);
            fila.Controls.Add(campo, 1, 0);
            return fila;
        }

        private static UiButton CrearBoton(string texto, string icono, UiButtonKind kind, int tabIndex, int ancho)
        {
            return new UiButton
            {
                Kind = kind,
                Text = texto,
                IconGlyph = icono,
                Size = ancho > 0 ? new Size(ancho, 36) : new Size(120, 36),
                Margin = new Padding(0, 0, 8, 0),
                TabIndex = tabIndex
            };
        }


        private void FrmReconoce2_Load(object? sender, EventArgs e)
        {
            LoadRostrosGrid();
            LoadDetectors(_recognitionMode);
        }

        private void BtnCerrar_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void FrmReconoce2_FormClosing(object? sender, FormClosingEventArgs e)
        {
            StopWebCam();
            StopVideoPlayback();
            ClearImageBoxes();
            ClearDetectedFaces();
            ResetDetectors();
            _imagenOriginal?.Dispose();
            _imagenActual?.Dispose();
        }

        private void BtnFoto_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog ofd = new();
            ofd.Title = "Selecciona una imagen";
            ofd.Filter = "Image Files | *.jpg;*.jpeg;*.png;*.bmp";
            ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                LoadImageFromFile(ofd.FileName);
            }
        }

        private void BtnVideo_Click(object? sender, EventArgs e)
        {
            if (_running) return;

            StopVideoPlayback();
            ClearImageBoxes();
            ClearDetectedFaces();

            RecognitionMode mode;
            lock (_paramsLock)
            {
                mode = _recognitionMode;
            }

            if (!LoadDetectors(mode)) return;

            _captureVideo?.Dispose();
            _captureVideo = new VideoCapture(0);
            if (!_captureVideo.IsOpened)
            {
                MessageBox.Show("No se pudo abrir la cámara.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _captureVideo?.Dispose();
                _captureVideo = null;
                return;
            }

            _running = true;
            _isPaused = false;
            SetPauseButtonState(true, "Pausar");

            _captureThread = new Thread(ProcessWebCam) { IsBackground = true };
            _captureThread.Start();
        }

        private void BtnArchivoVideo_Click(object? sender, EventArgs e)
        {
            if (_videoPlaybackRunning) return;

            StopWebCam();
            ClearImageBoxes();
            ClearDetectedFaces();

            using OpenFileDialog ofd = new();
            ofd.Title = "Selecciona un video";
            ofd.Filter = "Video Files | *.mp4;*.avi;*.mov;*.mkv";

            if (ofd.ShowDialog() != DialogResult.OK) return;

            RecognitionMode mode;
            lock (_paramsLock)
            {
                mode = _recognitionMode;
            }

            if (!LoadDetectors(mode)) return;

            _videoCapture?.Dispose();
            _videoCapture = new VideoCapture(ofd.FileName);
            if (!_videoCapture.IsOpened)
            {
                MessageBox.Show("No se pudo abrir el video.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _videoCapture?.Dispose();
                _videoCapture = null;
                return;
            }

            _videoPlaybackRunning = true;
            _isPaused = false;
            SetPauseButtonState(true, "Pausar");

            _videoThread = new Thread(ProcessVideoFile) { IsBackground = true };
            _videoThread.Start();
        }

        private void BtnPausa_Click(object? sender, EventArgs e)
        {
            if (!_running && !_videoPlaybackRunning) return;

            lock (_pauseLock)
            {
                _isPaused = !_isPaused;
            }

            SetPauseButtonState(true, _isPaused ? "Reanudar" : "Pausar");
        }

        private void RecognitionMode_CheckedChanged(object? sender, EventArgs e)
        {
            RecognitionMode selectedMode = RbCarros.Checked
                ? RecognitionMode.Carros
                : RbGatos.Checked
                    ? RecognitionMode.Gatos
                    : RecognitionMode.Personas;

            lock (_paramsLock)
            {
                _recognitionMode = selectedMode;
            }

            LoadDetectors(selectedMode);
        }

        private void BtnLeft_Click(object? sender, EventArgs e)
        {
            lock (_facesLock)
            {
                if (_currentFaceIndex > 0)
                {
                    _currentFaceIndex--;
                }
            }

            DisplayCurrentFace();
            UpdateFaceNavigationUI();
        }

        private void BtnRight_Click(object? sender, EventArgs e)
        {
            lock (_facesLock)
            {
                if (_currentFaceIndex < _detectedFaces.Count - 1)
                {
                    _currentFaceIndex++;
                }
            }

            DisplayCurrentFace();
            UpdateFaceNavigationUI();
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (!AppConfig.MySql.IsConfigured)
            {
                MostrarAvisoMySqlNoConfigurado();
                return;
            }

            DateTime now = DateTime.Now;
            TbFecha.Text = now.ToString("yyyy-MM-dd");
            TbHora.Text = now.ToString("HH:mm:ss");

            string nombre = TbNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Ingrese un nombre antes de guardar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            byte[]? imagenBytes = GetImageBytesFromImageBox(IBRostro);
            if (imagenBytes == null || imagenBytes.Length == 0)
            {
                MessageBox.Show("No hay una imagen visible en IBRostro para guardar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using MySqlConnection connection = new(ConnectionString);
                using MySqlCommand command = new("INSERT INTO Rostros (NombreRostro, FechaRostro, HoraRostro, ImagenRostro) VALUES (@Nombre, @Fecha, @Hora, @Imagen)", connection);
                command.Parameters.Add("@Nombre", MySqlDbType.VarChar).Value = nombre;
                command.Parameters.Add("@Fecha", MySqlDbType.Date).Value = now.Date;
                command.Parameters.Add("@Hora", MySqlDbType.Time).Value = now.TimeOfDay;
                command.Parameters.Add("@Imagen", MySqlDbType.LongBlob).Value = imagenBytes;
                connection.Open();
                command.ExecuteNonQuery();
                LoadRostrosGrid();

                MessageBox.Show("Registro guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el registro: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnEmail_Click(object? sender, EventArgs e)
        {
            if (!AppConfig.Email.IsConfigured)
            {
                MessageBox.Show(
                    "El envío de correo no está configurado.\n\n" +
                    $"Defina Email:SenderEmail y Email:SenderAppPassword en:\n{AppConfig.LocalConfigPath}\n\n" +
                    $"o use las variables de entorno {AppConfig.EnvironmentPrefix}Email__SenderEmail y " +
                    $"{AppConfig.EnvironmentPrefix}Email__SenderAppPassword.",
                    "Configuración de correo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string email = TbEmail.Text.Trim();
            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Ingrese un correo electrónico antes de enviar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show("El correo electrónico no es válido.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            byte[]? imagenBytes = GetImageBytesFromImageBox(IBAlmacenada);
            if (imagenBytes == null || imagenBytes.Length == 0)
            {
                MessageBox.Show("No hay una imagen visible en IBAlmacenada para enviar. Selecciona un registro de la tabla.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_selectedRostroId == -1)
            {
                MessageBox.Show("No hay un registro seleccionado. Haz clic en una fila de la tabla.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DateTime now = DateTime.Now;
                string imageName = $"{_selectedRostroNombre ?? "Imagen"}_{now:yyyyMMdd_HHmmss}.png";
                string additionalInfo = $"\n\nID: {_selectedRostroId}\nNombre: {_selectedRostroNombre}\nFecha: {_selectedRostroFecha:dd/MM/yyyy}";

                EmailService emailService = new();

                BtnEmail.Enabled = false;
                try
                {
                    await emailService.SendCapturedImageEmailAsyncToCustomEmail(imagenBytes, imageName, now, email, additionalInfo);
                }
                finally
                {
                    if (!IsDisposed)
                    {
                        BtnEmail.Enabled = true;
                    }
                }

                MessageBox.Show("Correo enviado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al enviar correo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Aviso único al usuario cuando falta la cadena de conexión de MySQL.
        /// </summary>
        private static void MostrarAvisoMySqlNoConfigurado()
        {
            if (Silencioso)
            {
                return;
            }

            MessageBox.Show(
                "La base de datos no está configurada.\n\n" +
                $"Defina MySql:ConnectionString en:\n{AppConfig.LocalConfigPath}\n\n" +
                $"o use la variable de entorno {AppConfig.EnvironmentPrefix}MySql__ConnectionString.",
                "Configuración de MySQL", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void dataGridView1_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            if (row.Cells["Id"]?.Value == null) return;

            if (!int.TryParse(row.Cells["Id"]?.Value?.ToString(), out int idRostro)) return;

            _selectedRostroId = idRostro;
            _selectedRostroNombre = row.Cells["Nombre"]?.Value?.ToString();
            _selectedRostroFecha = DateTime.TryParse(row.Cells["Fecha"]?.Value?.ToString(), out DateTime fecha) ? fecha : null;

            LoadStoredImageIntoAlmacenada(idRostro);
        }

        private void LoadImageFromFile(string ruta)
        {
            try
            {
                StopWebCam();
                StopVideoPlayback();
                ClearImageBoxes();
                ClearDetectedFaces();

                _imagenOriginal?.Dispose();
                _imagenActual?.Dispose();

                _imagenOriginal = CvInvoke.Imread(ruta, ImreadModes.ColorBgr);
                if (_imagenOriginal == null || _imagenOriginal.IsEmpty)
                {
                    MessageBox.Show("No se pudo cargar la imagen.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _imagenActual = _imagenOriginal.Clone();
                IBMedia.Image = _imagenActual;

                PerformDetectionOnImage(_imagenOriginal);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar imagen: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PerformDetectionOnImage(Mat image)
        {
            if (image == null || image.IsEmpty) return;

            try
            {
                RecognitionMode mode;
                lock (_paramsLock)
                {
                    mode = _recognitionMode;
                }

                if (!LoadDetectors(mode)) return;

                Rectangle[] detections = DetectObjects(image, mode);
                if (detections.Length == 0)
                {
                    MessageBox.Show($"No se detectaron {GetModeName(mode)} en la imagen.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearDetectedFaces();
                    UpdateFaceNavigationUI();
                    return;
                }

                lock (_facesLock)
                {
                    foreach (var rect in detections)
                    {
                        if (IsRectValid(image, rect))
                        {
                            using Mat roi = new(image, rect);
                            _detectedFaces.Add(roi.Clone());
                        }
                    }
                    _currentFaceIndex = 0;
                }

                UpdateFaceNavigationUI();
                DisplayCurrentFace();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al detectar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ProcessWebCam()
        {
            while (_running && _captureVideo != null)
            {
                while (_isPaused && _running)
                {
                    Thread.Sleep(100);
                }

                try
                {
                    using Mat frame = _captureVideo.QueryFrame();
                    if (frame == null || frame.IsEmpty)
                    {
                        Thread.Sleep(10);
                        continue;
                    }

                    RecognitionMode mode;
                    lock (_paramsLock)
                    {
                        mode = _recognitionMode;
                    }

                    Mat displayMat = frame.Clone();
                    if (IBMedia != null && IBMedia.Size.Width > 0 && IBMedia.Size.Height > 0)
                    {
                        CvInvoke.Resize(displayMat, displayMat, IBMedia.Size);
                    }

                    DrawDetections(displayMat, mode);
                    ShowFrameOnMedia(displayMat);

                    Thread.Sleep(30);
                }
                catch
                {
                    Thread.Sleep(50);
                }
            }
        }

        private void ProcessVideoFile()
        {
            while (_videoPlaybackRunning && _videoCapture != null && _videoCapture.IsOpened)
            {
                while (_isPaused && _videoPlaybackRunning)
                {
                    Thread.Sleep(100);
                }

                try
                {
                    using Mat frame = _videoCapture.QueryFrame();
                    if (frame == null || frame.IsEmpty)
                    {
                        break;
                    }

                    RecognitionMode mode;
                    lock (_paramsLock)
                    {
                        mode = _recognitionMode;
                    }

                    Mat displayMat = frame.Clone();
                    if (IBMedia != null && IBMedia.Size.Width > 0 && IBMedia.Size.Height > 0)
                    {
                        CvInvoke.Resize(displayMat, displayMat, IBMedia.Size);
                    }

                    DrawDetections(displayMat, mode);
                    ShowFrameOnMedia(displayMat);

                    Thread.Sleep(30);
                }
                catch
                {
                    Thread.Sleep(50);
                }
            }

            StopVideoPlayback();
        }

        private void DrawDetections(Mat image, RecognitionMode mode)
        {
            if (image == null || image.IsEmpty) return;

            try
            {
                Rectangle[] detections = DetectObjects(image, mode);

                lock (_facesLock)
                {
                    foreach (var face in _detectedFaces)
                    {
                        face?.Dispose();
                    }
                    _detectedFaces.Clear();
                    _currentFaceIndex = 0;

                    foreach (var rect in detections)
                    {
                        if (IsRectValid(image, rect))
                        {
                            using Mat roi = new(image, rect);
                            _detectedFaces.Add(roi.Clone());
                        }
                    }
                }

                MCvScalar color = GetColorForMode(mode);

                foreach (var rect in detections)
                {
                    if (IsRectValid(image, rect))
                    {
                        CvInvoke.Rectangle(image, rect, color, 2);

                        if (mode == RecognitionMode.Personas && _eyeDetector != null)
                        {
                            try
                            {
                                using Mat faceRoi = new(image, rect);
                                using Mat grayFace = new();
                                CvInvoke.CvtColor(faceRoi, grayFace, ColorConversion.Bgr2Gray);
                                var eyes = _eyeDetector.DetectMultiScale(grayFace, 1.1, 4, new Size(15, 15));
                                foreach (var eye in eyes)
                                {
                                    Rectangle eyeRect = new(rect.X + eye.X, rect.Y + eye.Y, eye.Width, eye.Height);
                                    CvInvoke.Rectangle(image, eyeRect, new MCvScalar(255, 0, 0), 2);
                                }
                            }
                            catch { }
                        }
                    }
                }

                UpdateFaceNavigationUI();
                DisplayCurrentFace();
            }
            catch { }
        }

        private Rectangle[] DetectObjects(Mat image, RecognitionMode mode)
        {
            if (_faceDetector == null) return Array.Empty<Rectangle>();

            try
            {
                using Mat gray = new();
                CvInvoke.CvtColor(image, gray, ColorConversion.Bgr2Gray);
                CvInvoke.EqualizeHist(gray, gray);

                return _faceDetector.DetectMultiScale(gray, 1.1, 4, new Size(30, 30));
            }
            catch
            {
                return Array.Empty<Rectangle>();
            }
        }

        private bool LoadDetectors(RecognitionMode mode)
        {
            try
            {
                ResetDetectors();

                string facePath = mode switch
                {
                    RecognitionMode.Personas => FindCascadeFile("haarcascade_frontalface_alt.xml"),
                    RecognitionMode.Gatos => FindCascadeFile("haarcascade_frontalcatface_extended.xml") ?? FindCascadeFile("haarcascade_frontalcatface.xml"),
                    RecognitionMode.Carros => FindCascadeFile("cars.xml") ?? FindCascadeFile("haarcascade_licence_plate_rus_16stages.xml"),
                    _ => null
                };

                if (string.IsNullOrEmpty(facePath) || !File.Exists(facePath))
                {
                    MessageBox.Show($"No se encontró clasificador para {GetModeName(mode)}.", "Error de configuración", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                _faceDetector = new CascadeClassifier(facePath);
                if (_faceDetector == null)
                {
                    MessageBox.Show($"No se pudo cargar el clasificador para {GetModeName(mode)}.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    _faceDetector = null;
                    return false;
                }

                if (mode == RecognitionMode.Personas)
                {
                    string eyePath = FindCascadeFile("haarcascade_eye.xml");
                    if (!string.IsNullOrEmpty(eyePath) && File.Exists(eyePath))
                    {
                        _eyeDetector = new CascadeClassifier(eyePath);
                        if (_eyeDetector == null)
                        {
                            _eyeDetector = null;
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar detectores: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private string? FindCascadeFile(string fileName)
        {
            string[] paths =
            {
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", fileName),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "data", fileName),
            };

            foreach (string path in paths)
            {
                string fullPath = Path.GetFullPath(path);
                if (File.Exists(fullPath))
                {
                    return fullPath;
                }
            }

            return null;
        }

        private static MCvScalar GetColorForMode(RecognitionMode mode)
        {
            return mode switch
            {
                RecognitionMode.Personas => new MCvScalar(0, 255, 0),
                RecognitionMode.Gatos => new MCvScalar(255, 165, 0),
                RecognitionMode.Carros => new MCvScalar(0, 0, 255),
                _ => new MCvScalar(255, 255, 255)
            };
        }

        private static string GetModeName(RecognitionMode mode)
        {
            return mode switch
            {
                RecognitionMode.Personas => "personas",
                RecognitionMode.Carros => "carros",
                _ => "gatos"
            };
        }

        private static bool IsRectValid(Mat image, Rectangle rect)
        {
            return rect.Width > 0 && rect.Height > 0 && rect.X >= 0 && rect.Y >= 0 &&
                   rect.Right <= image.Width && rect.Bottom <= image.Height;
        }

        private void ResetDetectors()
        {
            _faceDetector?.Dispose();
            _eyeDetector?.Dispose();
            _faceDetector = null;
            _eyeDetector = null;
        }

        private void ClearImageBoxes()
        {
            lock (_imgLock)
            {
                if (IBMedia?.Image is Mat matMedia)
                {
                    matMedia.Dispose();
                }
                if (IBMedia != null)
                {
                    IBMedia.Image = null;
                }

                if (IBRostro?.Image is Mat matFace)
                {
                    matFace.Dispose();
                }
                if (IBRostro != null)
                {
                    IBRostro.Image = null;
                }

                if (IBAlmacenada?.Image is Mat matStored)
                {
                    matStored.Dispose();
                }
                if (IBAlmacenada != null)
                {
                    IBAlmacenada.Image = null;
                }
            }
        }

        private void ClearDetectedFaces()
        {
            lock (_facesLock)
            {
                foreach (Mat face in _detectedFaces)
                {
                    face?.Dispose();
                }
                _detectedFaces.Clear();
                _currentFaceIndex = 0;
            }

            UpdateFaceNavigationUI();
        }

        private void LoadRostrosGrid()
        {
            if (!AppConfig.MySql.IsConfigured)
            {
                dataGridView1.DataSource = null;
                if (!_avisoConfiguracionMostrado)
                {
                    _avisoConfiguracionMostrado = true;
                    MostrarAvisoMySqlNoConfigurado();
                }
                return;
            }

            try
            {
                using MySqlConnection connection = new(ConnectionString);
                using MySqlDataAdapter adapter = new("SELECT IdRostro AS Id, NombreRostro AS Nombre, HoraRostro AS Hora, FechaRostro AS Fecha FROM Rostros ORDER BY IdRostro DESC", connection);
                DataTable table = new();
                adapter.Fill(table);
                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.DataSource = table;
            }
            catch (Exception ex)
            {
                if (!Silencioso)
                {
                    MessageBox.Show($"Error al cargar los rostros: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static byte[]? GetImageBytesFromImageBox(Emgu.CV.UI.ImageBox imageBox)
        {
            if (imageBox == null || imageBox.Image is not Mat mat || mat.IsEmpty)
            {
                return null;
            }

            using VectorOfByte buffer = new();
            CvInvoke.Imencode(".png", mat, buffer);
            return buffer.ToArray();
        }

        private void LoadStoredImageIntoAlmacenada(int idRostro)
        {
            if (!AppConfig.MySql.IsConfigured)
            {
                MostrarAvisoMySqlNoConfigurado();
                return;
            }

            try
            {
                using MySqlConnection connection = new(ConnectionString);
                using MySqlCommand command = new("SELECT ImagenRostro FROM Rostros WHERE IdRostro = @Id", connection);
                command.Parameters.Add("@Id", MySqlDbType.Int32).Value = idRostro;
                connection.Open();
                object? result = command.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                {
                    MessageBox.Show("No se encontró la imagen almacenada.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                byte[] imageBytes = (byte[])result;
                Mat imageMat = new();
                CvInvoke.Imdecode(imageBytes, ImreadModes.AnyColor, imageMat);
                if (imageMat.IsEmpty)
                {
                    imageMat.Dispose();
                    MessageBox.Show("No se pudo convertir la imagen almacenada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                lock (_imgLock)
                {
                    if (IBAlmacenada?.Image is Mat oldMat)
                    {
                        oldMat.Dispose();
                    }
                    if (IBAlmacenada != null)
                    {
                        IBAlmacenada.Image = imageMat;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar la imagen almacenada: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayCurrentFace()
        {
            Mat? clonedFace = null;

            lock (_facesLock)
            {
                if (_detectedFaces.Count == 0) return;
                if (_currentFaceIndex < 0 || _currentFaceIndex >= _detectedFaces.Count)
                {
                    _currentFaceIndex = 0;
                }
                clonedFace = _detectedFaces[_currentFaceIndex].Clone();
            }

            if (IBRostro != null && IBRostro.IsHandleCreated)
            {
                IBRostro.BeginInvoke((MethodInvoker)delegate
                {
                    lock (_imgLock)
                    {
                        if (IBRostro.Image is Mat oldMat)
                        {
                            oldMat.Dispose();
                        }
                        IBRostro.Image = clonedFace;
                    }
                });
            }
            else
            {
                clonedFace?.Dispose();
            }
        }

        private void UpdateFaceNavigationUI()
        {
            if (!IsHandleCreated) return;

            int faceCount;
            int currentIndex;
            lock (_facesLock)
            {
                faceCount = _detectedFaces.Count;
                currentIndex = _currentFaceIndex;
            }

            if (InvokeRequired)
            {
                BeginInvoke((MethodInvoker)delegate
                {
                    UpdateNavigationControls(faceCount, currentIndex);
                });
            }
            else
            {
                UpdateNavigationControls(faceCount, currentIndex);
            }
        }

        private void UpdateNavigationControls(int faceCount, int currentIndex)
        {
            if (BtnLeft != null)
            {
                BtnLeft.Enabled = faceCount > 0 && currentIndex > 0;
            }
            if (BtnRight != null)
            {
                BtnRight.Enabled = faceCount > 0 && currentIndex < faceCount - 1;
            }
            if (lblcount != null)
            {
                lblcount.Text = faceCount > 0 ? $"{currentIndex + 1}/{faceCount}" : "0/0";
            }
        }

        private void ShowFrameOnMedia(Mat displayMat)
        {
            if (displayMat == null || displayMat.IsEmpty) return;

            if (IBMedia != null && IBMedia.IsHandleCreated)
            {
                Mat frameToShow = displayMat.Clone();
                IBMedia.BeginInvoke((MethodInvoker)delegate
                {
                    lock (_imgLock)
                    {
                        if (IBMedia.Image is Mat old)
                        {
                            old.Dispose();
                        }
                        IBMedia.Image = frameToShow;
                    }
                });
            }
        }

        private void StopWebCam()
        {
            _running = false;
            _isPaused = false;

            if (_captureThread != null)
            {
                try { _captureThread.Join(500); } catch { }
                _captureThread = null;
            }

            if (_captureVideo != null)
            {
                try { _captureVideo.Dispose(); } catch { }
                _captureVideo = null;
            }

            SetPauseButtonState(false, "Pausar");
        }

        private void StopVideoPlayback()
        {
            _videoPlaybackRunning = false;
            _isPaused = false;

            if (_videoThread != null)
            {
                try { _videoThread.Join(500); } catch { }
                _videoThread = null;
            }

            if (_videoCapture != null)
            {
                try { _videoCapture.Dispose(); } catch { }
                _videoCapture = null;
            }

            SetPauseButtonState(false, "Pausar");
        }

        private void SetPauseButtonState(bool enabled, string text)
        {
            if (BtnPausa == null) return;

            if (InvokeRequired)
            {
                BeginInvoke((MethodInvoker)delegate
                {
                    BtnPausa.Enabled = enabled;
                    BtnPausa.Text = text;
                });
            }
            else
            {
                BtnPausa.Enabled = enabled;
                BtnPausa.Text = text;
            }
        }
    }
}
