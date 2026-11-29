namespace ChatClient
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblSunucu = new Label();
            txtSunucu = new TextBox();
            lblPort = new Label();
            nudPort = new NumericUpDown();
            lblKullanici = new Label();
            txtKullanici = new TextBox();
            btnBaglan = new Button();
            btnKes = new Button();
            lblDurum = new Label();
            rtbMesajlar = new RichTextBox();
            lblCevrimici = new Label();
            lstKullanicilar = new ListBox();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            btnGecmisKaydet = new Button();
            lblIpucu = new Label();
            SuspendLayout();
            // 
            // lblSunucu
            // 
            lblSunucu.AutoSize = true;
            lblSunucu.Location = new Point(12, 17);
            lblSunucu.Name = "lblSunucu";
            lblSunucu.Text = "Sunucu:";
            // 
            // txtSunucu
            // 
            txtSunucu.Location = new Point(68, 14);
            txtSunucu.Name = "txtSunucu";
            txtSunucu.Size = new Size(120, 23);
            txtSunucu.TabIndex = 0;
            txtSunucu.Text = "127.0.0.1";
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(200, 17);
            lblPort.Name = "lblPort";
            lblPort.Text = "Port:";
            // 
            // nudPort
            // 
            nudPort.Location = new Point(238, 14);
            nudPort.Maximum = 65535;
            nudPort.Minimum = 1024;
            nudPort.Name = "nudPort";
            nudPort.Size = new Size(70, 23);
            nudPort.TabIndex = 1;
            nudPort.Value = 5000;
            // 
            // lblKullanici
            // 
            lblKullanici.AutoSize = true;
            lblKullanici.Location = new Point(320, 17);
            lblKullanici.Name = "lblKullanici";
            lblKullanici.Text = "Kullanıcı adı:";
            // 
            // txtKullanici
            // 
            txtKullanici.Location = new Point(410, 14);
            txtKullanici.Name = "txtKullanici";
            txtKullanici.Size = new Size(120, 23);
            txtKullanici.TabIndex = 2;
            // 
            // btnBaglan
            // 
            btnBaglan.Location = new Point(540, 12);
            btnBaglan.Name = "btnBaglan";
            btnBaglan.Size = new Size(90, 28);
            btnBaglan.TabIndex = 3;
            btnBaglan.Text = "Bağlan";
            btnBaglan.UseVisualStyleBackColor = true;
            // 
            // btnKes
            // 
            btnKes.Location = new Point(636, 12);
            btnKes.Name = "btnKes";
            btnKes.Size = new Size(120, 28);
            btnKes.TabIndex = 4;
            btnKes.Text = "Bağlantıyı Kes";
            btnKes.UseVisualStyleBackColor = true;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDurum.ForeColor = Color.Gray;
            lblDurum.Location = new Point(12, 50);
            lblDurum.Name = "lblDurum";
            lblDurum.Text = "■ Bağlı değil";
            // 
            // rtbMesajlar
            // 
            rtbMesajlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbMesajlar.BackColor = Color.White;
            rtbMesajlar.Font = new Font("Segoe UI", 10F);
            rtbMesajlar.Location = new Point(12, 78);
            rtbMesajlar.Name = "rtbMesajlar";
            rtbMesajlar.ReadOnly = true;
            rtbMesajlar.Size = new Size(610, 400);
            rtbMesajlar.TabIndex = 10;
            rtbMesajlar.TabStop = false;
            rtbMesajlar.Text = "";
            // 
            // lblCevrimici
            // 
            lblCevrimici.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCevrimici.AutoSize = true;
            lblCevrimici.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCevrimici.Location = new Point(634, 58);
            lblCevrimici.Name = "lblCevrimici";
            lblCevrimici.Text = "Çevrimiçi kullanıcılar:";
            // 
            // lstKullanicilar
            // 
            lstKullanicilar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            lstKullanicilar.IntegralHeight = false;
            lstKullanicilar.Location = new Point(634, 78);
            lstKullanicilar.Name = "lstKullanicilar";
            lstKullanicilar.Size = new Size(174, 400);
            lstKullanicilar.TabIndex = 11;
            lstKullanicilar.TabStop = false;
            // 
            // txtMesaj
            // 
            txtMesaj.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtMesaj.Location = new Point(12, 490);
            txtMesaj.Name = "txtMesaj";
            txtMesaj.Size = new Size(610, 23);
            txtMesaj.TabIndex = 5;
            // 
            // btnGonder
            // 
            btnGonder.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnGonder.Location = new Point(634, 488);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(70, 27);
            btnGonder.TabIndex = 6;
            btnGonder.Text = "Gönder";
            btnGonder.UseVisualStyleBackColor = true;
            // 
            // btnGecmisKaydet
            // 
            btnGecmisKaydet.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnGecmisKaydet.Location = new Point(708, 488);
            btnGecmisKaydet.Name = "btnGecmisKaydet";
            btnGecmisKaydet.Size = new Size(100, 27);
            btnGecmisKaydet.TabIndex = 7;
            btnGecmisKaydet.Text = "Geçmişi Kaydet";
            btnGecmisKaydet.UseVisualStyleBackColor = true;
            // 
            // lblIpucu
            // 
            lblIpucu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblIpucu.AutoSize = true;
            lblIpucu.ForeColor = Color.DimGray;
            lblIpucu.Location = new Point(12, 522);
            lblIpucu.Name = "lblIpucu";
            lblIpucu.Text = "İpucu: Özel mesaj için \"@kullaniciadi mesaj\" yazın veya listeden kullanıcıya çift tıklayın.";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 550);
            Controls.Add(lblSunucu);
            Controls.Add(txtSunucu);
            Controls.Add(lblPort);
            Controls.Add(nudPort);
            Controls.Add(lblKullanici);
            Controls.Add(txtKullanici);
            Controls.Add(btnBaglan);
            Controls.Add(btnKes);
            Controls.Add(lblDurum);
            Controls.Add(rtbMesajlar);
            Controls.Add(lblCevrimici);
            Controls.Add(lstKullanicilar);
            Controls.Add(txtMesaj);
            Controls.Add(btnGonder);
            Controls.Add(btnGecmisKaydet);
            Controls.Add(lblIpucu);
            MinimumSize = new Size(700, 450);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chat İstemcisi";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSunucu;
        private TextBox txtSunucu;
        private Label lblPort;
        private NumericUpDown nudPort;
        private Label lblKullanici;
        private TextBox txtKullanici;
        private Button btnBaglan;
        private Button btnKes;
        private Label lblDurum;
        private RichTextBox rtbMesajlar;
        private Label lblCevrimici;
        private ListBox lstKullanicilar;
        private TextBox txtMesaj;
        private Button btnGonder;
        private Button btnGecmisKaydet;
        private Label lblIpucu;
    }
}