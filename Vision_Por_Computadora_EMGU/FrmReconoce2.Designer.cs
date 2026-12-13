#nullable enable
using System.Drawing;
using System.Windows.Forms;
using Vision_Por_Computadora_EMGU.UI;

namespace Vision_Por_Computadora_EMGU
{
    partial class FrmReconoce2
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
            ClientSize = new Size(1280, 780);
            Name = "FrmReconoce2";
            Text = "Reconocimiento de rostros";
            FormClosing += FrmReconoce2_FormClosing;
            Load += FrmReconoce2_Load;
            ResumeLayout(false);
        }
    }
}
