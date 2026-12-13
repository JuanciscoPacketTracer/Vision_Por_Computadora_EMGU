using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Vision_Por_Computadora_EMGU.UI;

namespace Vision_Por_Computadora_EMGU.UI.Controls
{
    /// <summary>Tarjeta con esquinas redondeadas usada como superficie de contenido.</summary>
    public class UiCard : Panel
    {
        private int _cornerRadius = Theme.RadioTarjeta;
        private Color _fillColor = Theme.Superficie;
        private Color _borderColor = Theme.Borde;

        public UiCard()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Fondo;
            Padding = new Padding(18);
        }

        public int CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = value; Invalidate(); }
        }

        public Color FillColor
        {
            get => _fillColor;
            set { _fillColor = value; Invalidate(); }
        }

        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(BackColor);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            using GraphicsPath path = Ui.RoundedRect(bounds, _cornerRadius);
            using (SolidBrush brush = new SolidBrush(_fillColor))
            {
                e.Graphics.FillPath(brush, path);
            }

            using Pen pen = new Pen(_borderColor, 1f);
            e.Graphics.DrawPath(pen, path);
        }
    }
}
