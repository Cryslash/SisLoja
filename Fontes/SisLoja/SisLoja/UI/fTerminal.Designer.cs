namespace SisLoja.UI
{
    partial class fTerminal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fTerminal));
            cbDevice = new ComboBox();
            label1 = new Label();
            pbVideo = new PictureBox();
            tbResult = new TextBox();
            timer = new System.Windows.Forms.Timer(components);
            lblNome = new Label();
            lblModelo = new Label();
            pbImgProd = new PictureBox();
            lblTitle = new Label();
            pTitle = new Panel();
            lblCor = new Label();
            lblPreco = new Label();
            pNumeros = new Panel();
            ((System.ComponentModel.ISupportInitialize)pbVideo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbImgProd).BeginInit();
            pTitle.SuspendLayout();
            SuspendLayout();
            // 
            // cbDevice
            // 
            cbDevice.FormattingEnabled = true;
            cbDevice.Location = new Point(830, 327);
            cbDevice.Name = "cbDevice";
            cbDevice.Size = new Size(101, 23);
            cbDevice.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(830, 309);
            label1.Name = "label1";
            label1.Size = new Size(65, 15);
            label1.TabIndex = 1;
            label1.Text = "Dispositivo";
            label1.Visible = false;
            // 
            // pbVideo
            // 
            pbVideo.Location = new Point(744, 79);
            pbVideo.Name = "pbVideo";
            pbVideo.Size = new Size(175, 211);
            pbVideo.SizeMode = PictureBoxSizeMode.Zoom;
            pbVideo.TabIndex = 2;
            pbVideo.TabStop = false;
            // 
            // tbResult
            // 
            tbResult.Location = new Point(736, 327);
            tbResult.Name = "tbResult";
            tbResult.Size = new Size(88, 23);
            tbResult.TabIndex = 4;
            tbResult.Visible = false;
            // 
            // timer
            // 
            timer.Interval = 2000;
            timer.Tick += timer_Tick;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblNome.ForeColor = Color.White;
            lblNome.Location = new Point(254, 100);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(128, 50);
            lblNome.TabIndex = 5;
            lblNome.Text = "Nome";
            // 
            // lblModelo
            // 
            lblModelo.AutoSize = true;
            lblModelo.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblModelo.ForeColor = Color.White;
            lblModelo.Location = new Point(254, 170);
            lblModelo.Name = "lblModelo";
            lblModelo.Size = new Size(157, 50);
            lblModelo.TabIndex = 6;
            lblModelo.Text = "Modelo";
            // 
            // pbImgProd
            // 
            pbImgProd.Image = (Image)resources.GetObject("pbImgProd.Image");
            pbImgProd.InitialImage = (Image)resources.GetObject("pbImgProd.InitialImage");
            pbImgProd.Location = new Point(12, 79);
            pbImgProd.Name = "pbImgProd";
            pbImgProd.Size = new Size(224, 224);
            pbImgProd.SizeMode = PictureBoxSizeMode.Zoom;
            pbImgProd.TabIndex = 9;
            pbImgProd.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 30.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(15, 5);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(904, 55);
            lblTitle.TabIndex = 10;
            lblTitle.Text = "Aponte o QrCode e veja as opções disponíveis\r\n";
            // 
            // pTitle
            // 
            pTitle.BackColor = Color.FromArgb(72, 71, 87);
            pTitle.Controls.Add(lblTitle);
            pTitle.Dock = DockStyle.Top;
            pTitle.Location = new Point(0, 0);
            pTitle.Name = "pTitle";
            pTitle.Size = new Size(931, 70);
            pTitle.TabIndex = 9;
            // 
            // lblCor
            // 
            lblCor.AutoSize = true;
            lblCor.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            lblCor.ForeColor = Color.White;
            lblCor.Location = new Point(12, 318);
            lblCor.Name = "lblCor";
            lblCor.Size = new Size(504, 32);
            lblCor.TabIndex = 10;
            lblCor.Text = "Disponíveis nas seguintes cores e números";
            // 
            // lblPreco
            // 
            lblPreco.AutoSize = true;
            lblPreco.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblPreco.ForeColor = Color.White;
            lblPreco.Location = new Point(254, 240);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(121, 50);
            lblPreco.TabIndex = 11;
            lblPreco.Text = "Preço";
            // 
            // pNumeros
            // 
            pNumeros.Dock = DockStyle.Bottom;
            pNumeros.Location = new Point(0, 358);
            pNumeros.Name = "pNumeros";
            pNumeros.Size = new Size(931, 231);
            pNumeros.TabIndex = 12;
            // 
            // fTerminal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(931, 589);
            Controls.Add(lblCor);
            Controls.Add(pNumeros);
            Controls.Add(lblPreco);
            Controls.Add(pTitle);
            Controls.Add(pbImgProd);
            Controls.Add(lblModelo);
            Controls.Add(lblNome);
            Controls.Add(tbResult);
            Controls.Add(pbVideo);
            Controls.Add(label1);
            Controls.Add(cbDevice);
            Name = "fTerminal";
            Text = "fTerminal";
            FormClosing += fTerminal_FormClosing;
            Load += fTerminal_Load;
            ((System.ComponentModel.ISupportInitialize)pbVideo).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbImgProd).EndInit();
            pTitle.ResumeLayout(false);
            pTitle.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbDevice;
        private Label label1;
        private PictureBox pbVideo;
        private TextBox tbResult;
        private System.Windows.Forms.Timer timer;
        private Label lblNome;
        private Label lblModelo;
        private PictureBox pbImgProd;
        private Label lblTitle;
        private Panel pTitle;
        private Label lblCor;
        private Label label4;
        private Label label7;
        private Label lblPreco;
        private Panel pNumeros;
    }
}