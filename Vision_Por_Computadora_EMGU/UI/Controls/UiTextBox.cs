using System;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Vision_Por_Computadora_EMGU.UI;

namespace Vision_Por_Computadora_EMGU.UI.Controls
{
    /// <summary>
    /// Campo de texto redondeado: un control exterior dibuja el borde y un
    /// <see cref="TextBox"/> interior gestiona la edición (placeholder nativo).
    /// </summary>
    public class UiTextBox : Control
    {
        private const int EmSetCueBanner = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private readonly TextBox _inner;
        private bool _focused;
        private string _placeholder = string.Empty;
        private string _icon = string.Empty;

        public UiTextBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Height = 40;
            Padding = new Padding(12, 0, 12, 0);
            TabStop = false;

            _inner = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = Theme.Cuerpo,
                ForeColor = Theme.Texto,
                BackColor = Theme.Superficie,
                TabStop = true
            };
            _inner.GotFocus += (s, e) => { _focused = true; Invalidate(); };
            _inner.LostFocus += (s, e) => { _focused = false; Invalidate(); };
            _inner.TextChanged += (s, e) => { OnTextChanged(EventArgs.Empty); Invalidate(); };
            _inner.KeyPress += (s, e) => OnKeyPress(e);
            _inner.KeyDown += (s, e) => OnKeyDown(e);
            _inner.KeyUp += (s, e) => OnKeyUp(e);
            _inner.HandleCreated += (s, e) => AplicarPlaceholder();
            Controls.Add(_inner);
            LayoutInner();
        }

        public TextBox Inner => _inner;

        public string PlaceholderText
        {
            get => _placeholder;
            set { _placeholder = value ?? string.Empty; AplicarPlaceholder(); }
        }

        public string IconGlyph
        {
            get => _icon;
            set { _icon = value ?? string.Empty; LayoutInner(); Invalidate(); }
        }

        [AllowNull]
        public override string Text
        {
            get => _inner.Text;
            set => _inner.Text = value ?? string.Empty;
        }

        public char PasswordChar
        {
            get => _inner.PasswordChar;
            set => _inner.PasswordChar = value;
        }

        public bool ReadOnly
        {
            get => _inner.ReadOnly;
            set
            {
                _inner.ReadOnly = value;
                _inner.TabStop = !value;
                ActualizarColores();
                Invalidate();
            }
        }

        public int MaxLength
        {
            get => _inner.MaxLength;
            set => _inner.MaxLength = value;
        }

        public void Clear() => _inner.Clear();

        public void SelectAll() => _inner.SelectAll();

        public new bool Focus() => _inner.Focus();

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutInner();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            if (_inner != null)
            {
                _inner.Font = Font;
                LayoutInner();
            }
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            if (_inner != null)
            {
                _inner.Enabled = Enabled;
            }

            ActualizarColores();
            Invalidate();
        }

        private void ActualizarColores()
        {
            bool inactivo = !Enabled || ReadOnly;
            _inner.BackColor = inactivo ? Theme.SuperficieMenta : Theme.Superficie;
            _inner.ForeColor = inactivo ? Theme.TextoSecundario : Theme.Texto;
        }

        private void LayoutInner()
        {
            if (_inner == null)
            {
                return;
            }

            int left = Padding.Left + (_icon.Length > 0 ? 24 : 0);
            int width = Width - left - Padding.Right;
            if (width < 10)
            {
                width = 10;
            }

            _inner.SetBounds(left, (Height - _inner.PreferredHeight) / 2, width, _inner.PreferredHeight);
        }

        private void AplicarPlaceholder()
        {
            if (_inner != null && _inner.IsHandleCreated)
            {
                SendMessage(_inner.Handle, EmSetCueBanner, new IntPtr(1), _placeholder);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            bool inactivo = !Enabled || ReadOnly;
            Color fill = inactivo ? Theme.SuperficieMenta : Theme.Superficie;
            Color border = _focused ? Theme.Primario : Theme.Borde;

            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Ui.RoundedRect(bounds, Theme.RadioCampo))
            {
                using (SolidBrush brush = new SolidBrush(fill))
                {
                    e.Graphics.FillPath(brush, path);
                }

                using Pen pen = new Pen(border, _focused ? 1.6f : 1f);
                e.Graphics.DrawPath(pen, path);
            }

            if (_icon.Length > 0)
            {
                TextRenderer.DrawText(e.Graphics, _icon, Theme.Icono,
                    new Rectangle(10, 0, 18, Height), _focused ? Theme.Primario : Theme.TextoTenue,
                    TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter);
            }
        }
    }
}
