using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Vision_Por_Computadora_EMGU.UI;

namespace Vision_Por_Computadora_EMGU.UI.Controls
{
    public enum UiButtonKind
    {
        Primary,
        Accent,
        Outline,
        Ghost,
        Danger,
        Nav,
        Icon
    }

    /// <summary>
    /// Botón dibujado por la aplicación: esquinas redondeadas, icono MDL2 y estados
    /// normal / hover / presionado / enfocado / deshabilitado / activo.
    /// </summary>
    public class UiButton : Button
    {
        private bool _hover;
        private bool _pressed;
        private bool _active;
        private UiButtonKind _kind = UiButtonKind.Primary;
        private string _icon = string.Empty;
        private bool _alignLeft;
        private bool _bigIcon;
        private int _radius = Theme.RadioBoton;

        public UiButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = Theme.CuerpoBold;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            Cursor = Cursors.Hand;
            Height = 40;
            TabStop = true;
        }

        public UiButtonKind Kind
        {
            get => _kind;
            set { _kind = value; Invalidate(); }
        }

        /// <summary>Glifo de Segoe MDL2 Assets que precede al texto.</summary>
        public string IconGlyph
        {
            get => _icon;
            set { _icon = value ?? string.Empty; Invalidate(); }
        }

        /// <summary>Marca el botón como seleccionado (navegación).</summary>
        public bool Active
        {
            get => _active;
            set { _active = value; Invalidate(); }
        }

        /// <summary>Alinea icono y texto a la izquierda (barra lateral).</summary>
        public bool AlinearIzquierda
        {
            get => _alignLeft;
            set { _alignLeft = value; Invalidate(); }
        }

        public bool IconoGrande
        {
            get => _bigIcon;
            set { _bigIcon = value; Invalidate(); }
        }

        public int CornerRadius
        {
            get => _radius;
            set { _radius = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Resolver(out Color fill, out Color text, out Color border);

            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Ui.RoundedRect(bounds, _radius))
            {
                using (SolidBrush brush = new SolidBrush(fill))
                {
                    e.Graphics.FillPath(brush, path);
                }

                if (border != Color.Transparent)
                {
                    using Pen pen = new Pen(border, 1f);
                    e.Graphics.DrawPath(pen, path);
                }
            }

            Font iconFont = _bigIcon ? Theme.IconoGrande : Theme.Icono;
            bool hasIcon = _icon.Length > 0;
            bool hasText = !string.IsNullOrEmpty(Text);

            Size iconSize = hasIcon
                ? TextRenderer.MeasureText(_icon, iconFont, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding)
                : Size.Empty;
            Size textSize = hasText
                ? TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding)
                : Size.Empty;

            int gap = hasIcon && hasText ? 9 : 0;
            int x = _alignLeft
                ? Padding.Left + 4
                : (Width - (iconSize.Width + gap + textSize.Width)) / 2;

            if (hasIcon)
            {
                TextRenderer.DrawText(e.Graphics, _icon, iconFont,
                    new Point(x, (Height - iconSize.Height) / 2), text,
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
                x += iconSize.Width + gap;
            }

            if (hasText)
            {
                TextRenderer.DrawText(e.Graphics, Text, Font,
                    new Point(x, (Height - textSize.Height) / 2), text,
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            }

            if (Focused && ShowFocusCues)
            {
                Rectangle focusRect = new Rectangle(3, 3, Width - 7, Height - 7);
                using GraphicsPath path = Ui.RoundedRect(focusRect, Math.Max(4, _radius - 3));
                using Pen pen = new Pen(Color.FromArgb(160, Theme.TealProfundo), 1f)
                {
                    DashStyle = DashStyle.Dot
                };
                e.Graphics.DrawPath(pen, path);
            }
        }

        private void Resolver(out Color fill, out Color text, out Color border)
        {
            border = Color.Transparent;

            switch (_kind)
            {
                case UiButtonKind.Accent:
                    fill = _pressed ? Theme.TealOscuro : _hover ? Theme.Menta : Theme.MentaClaro;
                    text = Theme.TealOscuro;
                    break;

                case UiButtonKind.Outline:
                    fill = _pressed ? Theme.SuperficieMenta : _hover ? Theme.SuperficieMenta : Theme.Superficie;
                    text = Theme.TealOscuro;
                    border = Theme.BordeFuerte;
                    break;

                case UiButtonKind.Ghost:
                    fill = _hover ? Theme.SuperficieMenta : Color.Transparent;
                    text = Theme.TextoSecundario;
                    break;

                case UiButtonKind.Danger:
                    fill = _hover || _pressed ? Color.FromArgb(0xF3, 0xD6, 0xD3) : Theme.PeligroSuave;
                    text = Theme.Peligro;
                    break;

                case UiButtonKind.Nav:
                    fill = _active ? Theme.SidebarActivo : _hover ? Theme.SidebarHover : Color.Transparent;
                    text = _active || _hover ? Color.White : Theme.TextoSobreOscuro;
                    break;

                case UiButtonKind.Icon:
                    fill = _hover ? Theme.SuperficieMenta : Color.Transparent;
                    text = Theme.TextoSecundario;
                    break;

                default:
                    fill = _pressed ? Theme.PrimarioPresionado : _hover ? Theme.PrimarioHover : Theme.Primario;
                    text = Theme.TextoSobrePrimario;
                    break;
            }

            if (!Enabled)
            {
                fill = Theme.Fondo;
                text = Theme.TextoTenue;
                border = Theme.Borde;
            }
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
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
            _pressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            _pressed = true;
            Invalidate();
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _pressed = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Invalidate();
            base.OnEnabledChanged(e);
        }
    }
}
