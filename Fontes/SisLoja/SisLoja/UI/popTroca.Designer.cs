namespace SisLoja.UI
{
    partial class popTroca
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
            pSkin = new Panel();
            lbltextopgto = new Label();
            lblParcelado = new Label();
            lblDebito = new Label();
            lblCredito = new Label();
            lblPix = new Label();
            lblDinheiro = new Label();
            pbPix = new PictureBox();
            pSkin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbPix).BeginInit();
            SuspendLayout();
            // 
            // pSkin
            // 
            pSkin.BackColor = Color.FromArgb(37, 77, 113);
            pSkin.Controls.Add(lbltextopgto);
            pSkin.Controls.Add(lblParcelado);
            pSkin.Controls.Add(lblDebito);
            pSkin.Controls.Add(lblCredito);
            pSkin.Controls.Add(lblPix);
            pSkin.Controls.Add(lblDinheiro);
            pSkin.Controls.Add(pbPix);
            pSkin.Dock = DockStyle.Fill;
            pSkin.Location = new Point(0, 0);
            pSkin.Name = "pSkin";
            pSkin.Size = new Size(448, 278);
            pSkin.TabIndex = 0;
            // 
            // lbltextopgto
            // 
            lbltextopgto.AutoSize = true;
            lbltextopgto.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            lbltextopgto.ForeColor = Color.White;
            lbltextopgto.Location = new Point(65, 9);
            lbltextopgto.Name = "lbltextopgto";
            lbltextopgto.Size = new Size(203, 30);
            lbltextopgto.TabIndex = 55;
            lbltextopgto.Text = "Valor sem descontos";
            lbltextopgto.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblParcelado
            // 
            lblParcelado.AutoSize = true;
            lblParcelado.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblParcelado.ForeColor = Color.White;
            lblParcelado.Location = new Point(63, 178);
            lblParcelado.Name = "lblParcelado";
            lblParcelado.Size = new Size(207, 30);
            lblParcelado.TabIndex = 23;
            lblParcelado.Text = "4 - Crédito Parcelado";
            lblParcelado.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblDebito
            // 
            lblDebito.AutoSize = true;
            lblDebito.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblDebito.ForeColor = Color.White;
            lblDebito.Location = new Point(63, 217);
            lblDebito.Name = "lblDebito";
            lblDebito.Size = new Size(106, 30);
            lblDebito.TabIndex = 22;
            lblDebito.Text = "5 - Débito";
            lblDebito.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblCredito
            // 
            lblCredito.AutoSize = true;
            lblCredito.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblCredito.ForeColor = Color.White;
            lblCredito.Location = new Point(63, 137);
            lblCredito.Name = "lblCredito";
            lblCredito.Size = new Size(179, 30);
            lblCredito.TabIndex = 21;
            lblCredito.Text = "3 - Crédito a Vista";
            lblCredito.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblPix
            // 
            lblPix.AutoSize = true;
            lblPix.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblPix.ForeColor = Color.White;
            lblPix.Location = new Point(63, 98);
            lblPix.Name = "lblPix";
            lblPix.Size = new Size(71, 30);
            lblPix.TabIndex = 20;
            lblPix.Text = "2 - Pix";
            lblPix.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblDinheiro
            // 
            lblDinheiro.AutoSize = true;
            lblDinheiro.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblDinheiro.ForeColor = Color.White;
            lblDinheiro.Location = new Point(63, 61);
            lblDinheiro.Name = "lblDinheiro";
            lblDinheiro.Size = new Size(123, 30);
            lblDinheiro.TabIndex = 19;
            lblDinheiro.Text = "1 - Dinheiro";
            lblDinheiro.TextAlign = ContentAlignment.TopCenter;
            // 
            // pbPix
            // 
            pbPix.Location = new Point(132, 50);
            pbPix.Name = "pbPix";
            pbPix.Size = new Size(180, 180);
            pbPix.SizeMode = PictureBoxSizeMode.Zoom;
            pbPix.TabIndex = 54;
            pbPix.TabStop = false;
            pbPix.Visible = false;
            // 
            // popTroca
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(448, 278);
            Controls.Add(pSkin);
            FormBorderStyle = FormBorderStyle.None;
            Name = "popTroca";
            StateActive.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom | Krypton.Toolkit.PaletteDrawBorders.Left | Krypton.Toolkit.PaletteDrawBorders.Right;
            StateActive.Border.Rounding = 25F;
            FormClosed += popTroca_FormClosed;
            KeyDown += popTroca_KeyDown;
            pSkin.ResumeLayout(false);
            pSkin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbPix).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pSkin;
        private Label lblParcelado;
        private Label lblDebito;
        private Label lblCredito;
        private Label lblPix;
        private Label lblDinheiro;
        public PictureBox pbPix;
        public Label lbltextopgto;
    }
}