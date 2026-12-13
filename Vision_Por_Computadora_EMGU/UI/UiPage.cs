using System.Drawing;
using System.Windows.Forms;
using Vision_Por_Computadora_EMGU.UI.Controls;

namespace Vision_Por_Computadora_EMGU.UI
{
    /// <summary>
    /// Formulario base de las páginas internas: cabecera con botón de regreso,
    /// título, subtítulo, acciones a la derecha y área de contenido.
    /// </summary>
    public class UiPage : Form
    {
        public Panel HeaderPanel { get; }

        public Panel Content { get; }

        public FlowLayoutPanel HeaderActions { get; }

        public UiButton BackButton { get; }

        public Label TitleLabel { get; }

        public Label SubtitleLabel { get; }

        public UiPage()
        {
            Text = "Visión por Computadora";
            BackColor = Theme.Fondo;
            Font = Theme.Cuerpo;
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            ClientSize = new Size(1180, 730);
            MinimumSize = new Size(1000, 640);
            KeyPreview = true;
            DoubleBuffered = true;

            HeaderPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 92,
                BackColor = Theme.Fondo,
                Padding = new Padding(24, 14, 24, 6)
            };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 3,
                RowCount = 1
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            BackButton = new UiButton
            {
                Kind = UiButtonKind.Ghost,
                Text = "Menú",
                IconGlyph = Icons.Volver,
                Size = new Size(96, 38),
                Margin = new Padding(0, 8, 18, 0),
                Anchor = AnchorStyles.Left,
                TabIndex = 0
            };
            BackButton.Click += (s, e) => Close();

            Panel titlePanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };

            TitleLabel = Ui.Texto(string.Empty, Theme.Titulo, Theme.Texto);
            TitleLabel.Location = new Point(0, 2);

            SubtitleLabel = Ui.Texto(string.Empty, Theme.Cuerpo, Theme.TextoSecundario);
            SubtitleLabel.Location = new Point(2, 38);

            titlePanel.Controls.Add(SubtitleLabel);
            titlePanel.Controls.Add(TitleLabel);

            HeaderActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                AutoSize = true,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 8, 0, 0)
            };

            layout.Controls.Add(BackButton, 0, 0);
            layout.Controls.Add(titlePanel, 1, 0);
            layout.Controls.Add(HeaderActions, 2, 0);
            HeaderPanel.Controls.Add(layout);

            Content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Fondo,
                Padding = new Padding(24, 6, 24, 22)
            };

            Controls.Add(Content);
            Controls.Add(HeaderPanel);
        }

        /// <summary>Establece el título y el subtítulo de la página.</summary>
        public void SetHeader(string title, string subtitle)
        {
            TitleLabel.Text = title;
            SubtitleLabel.Text = subtitle;
            Text = title;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && !e.Handled && ActiveControl is not UiTextBox)
            {
                Close();
                e.Handled = true;
            }

            base.OnKeyDown(e);
        }
    }
}
