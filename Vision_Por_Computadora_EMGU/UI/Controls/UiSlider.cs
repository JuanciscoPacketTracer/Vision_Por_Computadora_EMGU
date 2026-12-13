using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Vision_Por_Computadora_EMGU.UI;

namespace Vision_Por_Computadora_EMGU.UI.Controls
{
    /// <summary>Deslizador horizontal dibujado por la aplicación.</summary>
    public class UiSlider : Control
    {
        private int _minimum;
        private int _maximum = 100;
        private int _value = 50;
        private bool _dragging;
        private bool _hover;

        public UiSlider()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Height = 26;
            TabStop = true;
            Cursor = Cursors.Hand;
        }

        public int Minimum
        {
            get => _minimum;
            set
            {
                _minimum = value;
                if (_maximum < _minimum) _maximum = _minimum;
                Value = _value;
                Invalidate();
            }
        }

        public int Maximum
        {
            get => _maximum;
            set
            {
                _maximum = value < _minimum ? _minimum : value;
                Value = _value;
                Invalidate();
            }
        }

        public int Value
        {
            get => _value;
            set
            {
                int nuevo = Math.Clamp(value, _minimum, _maximum);
                if (nuevo == _value) return;
                _value = nuevo;
                Invalidate();
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public event EventHandler? ValueChanged;

        private const int Margen = 10;
        private const int Diametro = 14;

        private float Proporcion
        {
            get
            {
                int rango = _maximum - _minimum;
                return rango <= 0 ? 0f : (float)(_value - _minimum) / rango;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int ancho = Width - Margen * 2;
            int centro = Height / 2;
            Rectangle pista = new Rectangle(Margen, centro - 2, ancho, 4);
            using (GraphicsPath path = Ui.RoundedRect(pista, 2))
            using (SolidBrush brush = new SolidBrush(Theme.Borde))
            {
                e.Graphics.FillPath(brush, path);
            }

            int x = Margen + (int)(ancho * Proporcion);
            Rectangle avance = new Rectangle(Margen, centro - 2, Math.Max(2, x - Margen), 4);
            using (GraphicsPath path = Ui.RoundedRect(avance, 2))
            using (SolidBrush brush = new SolidBrush(Theme.Primario))
            {
                e.Graphics.FillPath(brush, path);
            }

            Rectangle pulgar = new Rectangle(x - Diametro / 2, centro - Diametro / 2, Diametro, Diametro);
            Color relleno = Enabled ? (_dragging || _hover ? Theme.PrimarioHover : Theme.Primario) : Theme.TextoTenue;
            using (SolidBrush brush = new SolidBrush(relleno))
            {
                e.Graphics.FillEllipse(brush, pulgar);
            }

            using Pen borde = new Pen(Color.White, 2f);
            e.Graphics.DrawEllipse(borde, pulgar);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (!Enabled) return;
            Focus();
            _dragging = true;
            ActualizarDesdeMouse(e.X);
            Capture = true;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_dragging)
            {
                ActualizarDesdeMouse(e.X);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _dragging = false;
            Capture = false;
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            switch (e.KeyCode)
            {
                case Keys.Left:
                    Value -= 1;
                    e.Handled = true;
                    break;
                case Keys.Right:
                    Value += 1;
                    e.Handled = true;
                    break;
                case Keys.Home:
                    Value = _minimum;
                    e.Handled = true;
                    break;
                case Keys.End:
                    Value = _maximum;
                    e.Handled = true;
                    break;
            }
        }

        private void ActualizarDesdeMouse(int x)
        {
            int ancho = Math.Max(1, Width - Margen * 2);
            float proporcion = Math.Clamp((x - Margen) / (float)ancho, 0f, 1f);
            Value = _minimum + (int)Math.Round(proporcion * (_maximum - _minimum));
        }
    }
}
