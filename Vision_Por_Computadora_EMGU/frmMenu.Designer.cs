#nullable enable
using System.Drawing;
using System.Windows.Forms;
using Vision_Por_Computadora_EMGU.UI;
using Vision_Por_Computadora_EMGU.UI.Controls;

namespace Vision_Por_Computadora_EMGU
{
    partial class FrmMenu
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Theme.Fondo;
            ClientSize = new Size(1120, 720);
            Font = Theme.Cuerpo;
            Margin = new Padding(0);
            MinimumSize = new Size(980, 640);
            Name = "FrmMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Visión por Computadora · Panel de prácticas";
            Load += FrmMenu_Load;
            ResumeLayout(false);
        }
    }
}
