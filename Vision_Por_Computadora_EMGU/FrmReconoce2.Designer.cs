namespace Vision_Por_Computadora_EMGU
{
    partial class FrmReconoce2 : Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            IBMedia = new Emgu.CV.UI.ImageBox();
            IBRostro = new Emgu.CV.UI.ImageBox();
            BtnFoto = new Button();
            BtnVideo = new Button();
            BtnCerrar = new Button();
            BtnLeft = new Button();
            BtnRight = new Button();
            RbCarros = new RadioButton();
            RbGatos = new RadioButton();
            RbPersonas = new RadioButton();
            dataGridView1 = new DataGridView();
            IBAlmacenada = new Emgu.CV.UI.ImageBox();
            BtnGuardar = new Button();
            TbNombre = new TextBox();
            lblNombre = new Label();
            LblFecha = new Label();
            label2 = new Label();
            TbFecha = new TextBox();
            TbHora = new TextBox();
            BtnArchivoVideo = new Button();
            BtnPausa = new Button();
            lblcount = new Label();
            label1 = new Label();
            TbEmail = new TextBox();
            BtnEmail = new Button();
            ((System.ComponentModel.ISupportInitialize)IBMedia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)IBRostro).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)IBAlmacenada).BeginInit();
            SuspendLayout();
            // 
            // IBMedia
            // 
            IBMedia.BorderStyle = BorderStyle.Fixed3D;
            IBMedia.Location = new Point(12, 12);
            IBMedia.Name = "IBMedia";
            IBMedia.Size = new Size(400, 300);
            IBMedia.SizeMode = PictureBoxSizeMode.StretchImage;
            IBMedia.TabIndex = 0;
            IBMedia.TabStop = false;
            // 
            // IBRostro
            // 
            IBRostro.BorderStyle = BorderStyle.Fixed3D;
            IBRostro.Location = new Point(464, 12);
            IBRostro.Name = "IBRostro";
            IBRostro.Size = new Size(200, 150);
            IBRostro.SizeMode = PictureBoxSizeMode.StretchImage;
            IBRostro.TabIndex = 1;
            IBRostro.TabStop = false;
            // 
            // BtnFoto
            // 
            BtnFoto.Location = new Point(321, 386);
            BtnFoto.Name = "BtnFoto";
            BtnFoto.Size = new Size(126, 50);
            BtnFoto.TabIndex = 2;
            BtnFoto.Text = "Cargar Foto";
            BtnFoto.UseVisualStyleBackColor = true;
            BtnFoto.Click += BtnFoto_Click;
            // 
            // BtnVideo
            // 
            BtnVideo.Location = new Point(12, 458);
            BtnVideo.Name = "BtnVideo";
            BtnVideo.Size = new Size(150, 50);
            BtnVideo.TabIndex = 3;
            BtnVideo.Text = "Cargar Webcam";
            BtnVideo.UseVisualStyleBackColor = true;
            BtnVideo.Click += BtnVideo_Click;
            // 
            // BtnCerrar
            // 
            BtnCerrar.Location = new Point(979, 561);
            BtnCerrar.Name = "BtnCerrar";
            BtnCerrar.Size = new Size(150, 50);
            BtnCerrar.TabIndex = 4;
            BtnCerrar.Text = "Cerrar";
            BtnCerrar.UseVisualStyleBackColor = true;
            BtnCerrar.Click += BtnCerrar_Click;
            // 
            // BtnLeft
            // 
            BtnLeft.Location = new Point(464, 168);
            BtnLeft.Name = "BtnLeft";
            BtnLeft.Size = new Size(200, 40);
            BtnLeft.TabIndex = 5;
            BtnLeft.Text = "◄ Anterior";
            BtnLeft.UseVisualStyleBackColor = true;
            BtnLeft.Click += BtnLeft_Click;
            // 
            // BtnRight
            // 
            BtnRight.Location = new Point(464, 226);
            BtnRight.Name = "BtnRight";
            BtnRight.Size = new Size(200, 40);
            BtnRight.TabIndex = 6;
            BtnRight.Text = "Siguiente ►";
            BtnRight.UseVisualStyleBackColor = true;
            BtnRight.Click += BtnRight_Click;
            // 
            // RbCarros
            // 
            RbCarros.AutoSize = true;
            RbCarros.Location = new Point(12, 325);
            RbCarros.Name = "RbCarros";
            RbCarros.Size = new Size(59, 19);
            RbCarros.TabIndex = 7;
            RbCarros.TabStop = true;
            RbCarros.Text = "Carros";
            RbCarros.UseVisualStyleBackColor = true;
            RbCarros.CheckedChanged += RecognitionMode_CheckedChanged;
            // 
            // RbGatos
            // 
            RbGatos.AutoSize = true;
            RbGatos.Location = new Point(12, 350);
            RbGatos.Name = "RbGatos";
            RbGatos.Size = new Size(55, 19);
            RbGatos.TabIndex = 8;
            RbGatos.TabStop = true;
            RbGatos.Text = "Gatos";
            RbGatos.UseVisualStyleBackColor = true;
            RbGatos.CheckedChanged += RecognitionMode_CheckedChanged;
            // 
            // RbPersonas
            // 
            RbPersonas.AutoSize = true;
            RbPersonas.Checked = true;
            RbPersonas.Location = new Point(12, 375);
            RbPersonas.Name = "RbPersonas";
            RbPersonas.Size = new Size(72, 19);
            RbPersonas.TabIndex = 9;
            RbPersonas.TabStop = true;
            RbPersonas.Text = "Personas";
            RbPersonas.UseVisualStyleBackColor = true;
            RbPersonas.CheckedChanged += RecognitionMode_CheckedChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(688, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(441, 357);
            dataGridView1.TabIndex = 10;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // IBAlmacenada
            // 
            IBAlmacenada.BorderStyle = BorderStyle.Fixed3D;
            IBAlmacenada.Location = new Point(464, 286);
            IBAlmacenada.Name = "IBAlmacenada";
            IBAlmacenada.Size = new Size(200, 150);
            IBAlmacenada.SizeMode = PictureBoxSizeMode.StretchImage;
            IBAlmacenada.TabIndex = 11;
            IBAlmacenada.TabStop = false;
            // 
            // BtnGuardar
            // 
            BtnGuardar.Location = new Point(778, 561);
            BtnGuardar.Name = "BtnGuardar";
            BtnGuardar.Size = new Size(150, 50);
            BtnGuardar.TabIndex = 12;
            BtnGuardar.Text = "Guardar";
            BtnGuardar.UseVisualStyleBackColor = true;
            BtnGuardar.Click += BtnGuardar_Click;
            // 
            // TbNombre
            // 
            TbNombre.Font = new Font("Segoe UI", 12F);
            TbNombre.Location = new Point(861, 407);
            TbNombre.Name = "TbNombre";
            TbNombre.Size = new Size(268, 29);
            TbNombre.TabIndex = 13;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 12F);
            lblNombre.Location = new Point(778, 407);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(68, 21);
            lblNombre.TabIndex = 14;
            lblNombre.Text = "Nombre";
            // 
            // LblFecha
            // 
            LblFecha.AutoSize = true;
            LblFecha.Font = new Font("Segoe UI", 12F);
            LblFecha.Location = new Point(778, 458);
            LblFecha.Name = "LblFecha";
            LblFecha.RightToLeft = RightToLeft.No;
            LblFecha.Size = new Size(50, 21);
            LblFecha.TabIndex = 15;
            LblFecha.Text = "Fecha";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(778, 510);
            label2.Name = "label2";
            label2.Size = new Size(44, 21);
            label2.TabIndex = 16;
            label2.Text = "Hora";
            // 
            // TbFecha
            // 
            TbFecha.Font = new Font("Segoe UI", 12F);
            TbFecha.Location = new Point(861, 458);
            TbFecha.Name = "TbFecha";
            TbFecha.ReadOnly = true;
            TbFecha.Size = new Size(268, 29);
            TbFecha.TabIndex = 17;
            // 
            // TbHora
            // 
            TbHora.Font = new Font("Segoe UI", 12F);
            TbHora.Location = new Point(861, 507);
            TbHora.Name = "TbHora";
            TbHora.ReadOnly = true;
            TbHora.Size = new Size(268, 29);
            TbHora.TabIndex = 18;
            // 
            // BtnArchivoVideo
            // 
            BtnArchivoVideo.Location = new Point(12, 550);
            BtnArchivoVideo.Name = "BtnArchivoVideo";
            BtnArchivoVideo.Size = new Size(150, 50);
            BtnArchivoVideo.TabIndex = 19;
            BtnArchivoVideo.Text = "Cargar Archivo de Video";
            BtnArchivoVideo.UseVisualStyleBackColor = true;
            BtnArchivoVideo.Click += BtnArchivoVideo_Click;
            // 
            // BtnPausa
            // 
            BtnPausa.Enabled = false;
            BtnPausa.Location = new Point(130, 319);
            BtnPausa.Name = "BtnPausa";
            BtnPausa.Size = new Size(136, 50);
            BtnPausa.TabIndex = 21;
            BtnPausa.Text = "Pausar";
            BtnPausa.UseVisualStyleBackColor = true;
            BtnPausa.Click += BtnPausa_Click;
            // 
            // lblcount
            // 
            lblcount.AutoSize = true;
            lblcount.Location = new Point(464, 350);
            lblcount.Name = "lblcount";
            lblcount.Size = new Size(0, 15);
            lblcount.TabIndex = 22;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(292, 476);
            label1.Name = "label1";
            label1.Size = new Size(48, 21);
            label1.TabIndex = 24;
            label1.Text = "Email";
            // 
            // TbEmail
            // 
            TbEmail.Font = new Font("Segoe UI", 12F);
            TbEmail.Location = new Point(396, 468);
            TbEmail.Name = "TbEmail";
            TbEmail.Size = new Size(268, 29);
            TbEmail.TabIndex = 23;
            // 
            // BtnEmail
            // 
            BtnEmail.Location = new Point(514, 526);
            BtnEmail.Name = "BtnEmail";
            BtnEmail.Size = new Size(150, 50);
            BtnEmail.TabIndex = 25;
            BtnEmail.Text = "Guardar";
            BtnEmail.UseVisualStyleBackColor = true;
            BtnEmail.Click += BtnEmail_Click;
            // 
            // FrmReconoce2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1141, 623);
            Controls.Add(BtnEmail);
            Controls.Add(label1);
            Controls.Add(TbEmail);
            Controls.Add(lblcount);
            Controls.Add(TbHora);
            Controls.Add(TbFecha);
            Controls.Add(label2);
            Controls.Add(LblFecha);
            Controls.Add(lblNombre);
            Controls.Add(TbNombre);
            Controls.Add(BtnGuardar);
            Controls.Add(IBAlmacenada);
            Controls.Add(dataGridView1);
            Controls.Add(RbPersonas);
            Controls.Add(RbGatos);
            Controls.Add(RbCarros);
            Controls.Add(BtnRight);
            Controls.Add(BtnLeft);
            Controls.Add(BtnCerrar);
            Controls.Add(BtnPausa);
            Controls.Add(BtnArchivoVideo);
            Controls.Add(BtnVideo);
            Controls.Add(BtnFoto);
            Controls.Add(IBRostro);
            Controls.Add(IBMedia);
            Name = "FrmReconoce2";
            Text = "Reconocimiento de Rostros";
            FormClosing += FrmReconoce2_FormClosing;
            Load += FrmReconoce2_Load;
            ((System.ComponentModel.ISupportInitialize)IBMedia).EndInit();
            ((System.ComponentModel.ISupportInitialize)IBRostro).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)IBAlmacenada).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Emgu.CV.UI.ImageBox IBMedia;
        private Emgu.CV.UI.ImageBox IBRostro;
        private Button BtnFoto;
        private Button BtnVideo;
        private Button BtnCerrar;
        private Button BtnLeft;
        private Button BtnRight;
        private RadioButton RbCarros;
        private RadioButton RbGatos;
        private RadioButton RbPersonas;
        private DataGridView dataGridView1;
        private Emgu.CV.UI.ImageBox IBAlmacenada;
        private Button BtnGuardar;
        private TextBox TbNombre;
        private Label lblNombre;
        private Label LblFecha;
        private Label label2;
        private TextBox TbFecha;
        private TextBox TbHora;
        private Button BtnArchivoVideo;
        private Button BtnPausa;
        private Label lblcount;
        private Label label1;
        private TextBox TbEmail;
        private Button BtnEmail;
    }
}
