using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;
using Emgu.CV.UI;

namespace Vision_Por_Computadora_EMGU.UI
{
    /// <summary>
    /// Utilidades de dibujo y fábricas de controles compartidas por toda la interfaz.
    /// </summary>
    public static class Ui
    {
        /// <summary>Construye un rectángulo redondeado.</summary>
        public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            int d = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            if (d <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>Activa el doble buffer en controles que no lo exponen públicamente.</summary>
        public static void DoubleBuffer(Control control)
        {
            PropertyInfo? property = typeof(Control).GetProperty(
                "DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            property?.SetValue(control, true, null);
        }

        /// <summary>Crea una etiqueta consistente con el tema.</summary>
        public static Label Texto(string text, Font font, Color color, bool autoSize = true)
        {
            return new Label
            {
                AutoSize = autoSize,
                Text = text,
                Font = font,
                ForeColor = color,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };
        }

        public static Label Titulo(string text) => Texto(text, Theme.Titulo, Theme.Texto);
        public static Label TituloGrande(string text) => Texto(text, Theme.TituloGrande, Theme.Texto);
        public static Label Subtitulo(string text) => Texto(text, Theme.Cuerpo, Theme.TextoSecundario);
        public static Label Seccion(string text) => Texto(text, Theme.Seccion, Theme.Texto);

        public static Label Etiqueta(string text) => Texto(text.ToUpperInvariant(), Theme.Etiqueta, Theme.TextoSecundario);

        /// <summary>
        /// Envuelve un <see cref="ImageBox"/> de Emgu en un marco con borde redondeado
        /// y fondo oscuro para que la imagen destaque.
        /// </summary>
        public static Panel MarcoImagen(ImageBox imageBox, bool fondoOscuro = true, int radio = 12)
        {
            imageBox.Dock = DockStyle.Fill;
            imageBox.SizeMode = PictureBoxSizeMode.Zoom;
            imageBox.BorderStyle = BorderStyle.None;
            imageBox.BackColor = fondoOscuro ? Theme.TealProfundo : Theme.SuperficieMenta;
            imageBox.TabStop = false;
            return EnvolverEnMarco(imageBox, radio);
        }

        private static Panel EnvolverEnMarco(Control contenido, int radio)
        {
            Panel marco = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Superficie,
                Padding = new Padding(6),
                Margin = new Padding(0)
            };

            contenido.Dock = DockStyle.Fill;
            marco.Controls.Add(contenido);
            marco.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle r = new Rectangle(0, 0, marco.Width - 1, marco.Height - 1);
                using GraphicsPath path = RoundedRect(r, radio);
                using Pen pen = new Pen(Theme.BordeFuerte, 1f);
                e.Graphics.DrawPath(pen, path);
            };

            return marco;
        }

        /// <summary>
        /// Envuelve un <see cref="PictureBox"/> en un marco con borde redondeado.
        /// </summary>
        public static Panel MarcoImagen(PictureBox pictureBox, bool fondoOscuro = true, int radio = 12)
        {
            pictureBox.Dock = DockStyle.Fill;
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox.BorderStyle = BorderStyle.None;
            pictureBox.BackColor = fondoOscuro ? Theme.TealProfundo : Theme.SuperficieMenta;
            pictureBox.TabStop = false;
            return EnvolverEnMarco(pictureBox, radio);
        }

        /// <summary>Convierte un <see cref="RadioButton"/> en un botón segmentado del tema.</summary>
        public static void EstilizarRadioComoBoton(RadioButton radio)
        {
            radio.Appearance = Appearance.Button;
            radio.AutoSize = false;
            radio.Size = new Size(130, 34);
            radio.TextAlign = ContentAlignment.MiddleCenter;
            radio.Font = Theme.CuerpoBold;
            radio.Cursor = Cursors.Hand;
            radio.FlatStyle = FlatStyle.Flat;
            radio.FlatAppearance.BorderSize = 1;
            radio.FlatAppearance.BorderColor = Theme.BordeFuerte;
            radio.FlatAppearance.CheckedBackColor = Theme.Primario;
            radio.Margin = new Padding(0, 0, 8, 0);

            void Aplicar()
            {
                radio.BackColor = radio.Checked ? Theme.Primario : Theme.Superficie;
                radio.ForeColor = radio.Checked ? Color.White : Theme.TealOscuro;
                radio.FlatAppearance.MouseOverBackColor = radio.Checked ? Theme.PrimarioHover : Theme.SuperficieMenta;
            }

            radio.CheckedChanged += (s, e) => Aplicar();
            Aplicar();
        }

        /// <summary>Aplica el tema a una tabla de datos.</summary>
        public static void EstilizarGrid(DataGridView grid)
        {
            DoubleBuffer(grid);
            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = Theme.Superficie;
            grid.GridColor = Theme.Borde;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.SuperficieMenta;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextoSecundario;
            grid.ColumnHeadersDefaultCellStyle.Font = Theme.Etiqueta;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            grid.DefaultCellStyle.BackColor = Theme.Superficie;
            grid.DefaultCellStyle.ForeColor = Theme.Texto;
            grid.DefaultCellStyle.Font = Theme.Cuerpo;
            grid.DefaultCellStyle.SelectionBackColor = Theme.MentaClaro;
            grid.DefaultCellStyle.SelectionForeColor = Theme.Texto;
            grid.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Theme.Fondo;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = Theme.Texto;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 36;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
        }

        /// <summary>Línea horizontal separadora.</summary>
        public static Panel Separador()
        {
            return new Panel
            {
                Height = 1,
                Dock = DockStyle.Top,
                BackColor = Theme.Borde,
                Margin = new Padding(0, 4, 0, 8)
            };
        }

        /// <summary>
        /// Configura un formulario con escala 96 ppp y tipografía del tema.
        /// </summary>
        public static void PrepararFormulario(Form form, string titulo, Size clientSize)
        {
            form.Text = titulo;
            form.BackColor = Theme.Fondo;
            form.Font = Theme.Cuerpo;
            form.AutoScaleMode = AutoScaleMode.Dpi;
            form.AutoScaleDimensions = new SizeF(96F, 96F);
            form.ClientSize = clientSize;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.MinimumSize = new Size(Math.Max(640, clientSize.Width / 2), Math.Max(480, clientSize.Height / 2));
            DoubleBuffer(form);
        }
    }
}
