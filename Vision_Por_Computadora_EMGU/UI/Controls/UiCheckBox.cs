using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Vision_Por_Computadora_EMGU.UI;

namespace Vision_Por_Computadora_EMGU.UI.Controls
{
    /// <summary>Casilla de verificación dibujada por la aplicación.</summary>
    public class UiCheckBox : CheckBox
    {
        private bool _hover;

        public UiCheckBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = Theme.Cuerpo;
            ForeColor = Theme.Texto;
            AutoSize = false;
            Height = 26;
            Cursor = Cursors.Hand;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            const int box = 18;
            Rectangle r = new Rectangle(0, (Height - box) / 2, box, box);
            Color fill = Checked ? Theme.Primario : _hover ? Theme.SuperficieMenta : Theme.Superficie;
            Color border = Checked ? Theme.Primario : Theme.BordeFuerte;

            using (GraphicsPath path = Ui.RoundedRect(r, 5))
            {
                using (SolidBrush brush = new SolidBrush(fill))
                {
                    e.Graphics.FillPath(brush, path);
                }

                using Pen pen = new Pen(border, 1.2f);
                e.Graphics.DrawPath(pen, path);
            }

            if (Checked)
            {
                TextRenderer.DrawText(e.Graphics, Icons.Aceptar, Theme.IconoPequeno, r, Color.White,
                    TextFormatFlags.NoPadding | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            TextRenderer.DrawText(e.Graphics, Text, Font,
                new Rectangle(box + 8, 0, Width - box - 8, Height),
                Enabled ? ForeColor : Theme.TextoTenue,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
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

        protected override void OnCheckedChanged(EventArgs e)
        {
            Invalidate();
            base.OnCheckedChanged(e);
        }
    }
}
