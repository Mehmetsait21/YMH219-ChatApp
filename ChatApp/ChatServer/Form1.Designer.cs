namespace ChatServer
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
            lblPort = new Label();
            nudPort = new NumericUpDown();
            btnBaslat = new Button();
            btnDurdur = new Button();
            lblDurum = new Label();
            lblAdres = new Label();
            lblIstemciler = new Label();
            lstIstemciler = new ListBox();
            lblLog = new Label();
            lstLog = new ListBox();
            SuspendLayout();
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(12, 18);
            lblPort.Name = "lblPort";
            lblPort.Text = "Port:";
            // 
            // nudPort
            // 
            nudPort.Location = new Point(50, 15);
            nudPort.Maximum = 65535;
            nudPort.Minimum = 1024;
            nudPort.Name = "nudPort";
            nudPort.Size = new Size(80, 23);
            nudPort.TabIndex = 0;
            nudPort.Value = 5000;
            // 
            // btnBaslat
            // 
            btnBaslat.Location = new Point(145, 12);
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new Size(130, 30);
            btnBaslat.TabIndex = 1;
            btnBaslat.Text = "Sunucuyu Başlat";
            btnBaslat.UseVisualStyleBackColor = true;
            // 
            // btnDurdur
            // 
            btnDurdur.Location = new Point(281, 12);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(100, 30);
            btnDurdur.TabIndex = 2;
            btnDurdur.Text = "Durdur";
            btnDurdur.UseVisualStyleBackColor = true;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDurum.ForeColor = Color.Gray;
            lblDurum.Location = new Point(395, 16);
            lblDurum.Name = "lblDurum";
            lblDurum.Text = "■ Durduruldu";
            // 
            // lblAdres
            // 
            lblAdres.AutoSize = true;
            lblAdres.ForeColor = Color.DimGray;
            lblAdres.Location = new Point(12, 52);
            lblAdres.Name = "lblAdres";
            lblAdres.Text = "Bu bilgisayarın IP adres(ler)i:";
            // 
            // lblIstemciler
            // 
            lblIstemciler.AutoSize = true;
            lblIstemciler.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblIstemciler.Location = new Point(12, 80);
            lblIstemciler.Name = "lblIstemciler";
            lblIstemciler.Text = "Bağlı istemciler (0):";
            // 
            // lstIstemciler
            // 
            lstIstemciler.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lstIstemciler.IntegralHeight = false;
            lstIstemciler.Location = new Point(12, 100);
            lstIstemciler.Name = "lstIstemciler";
            lstIstemciler.Size = new Size(676, 130);
            lstIstemciler.TabIndex = 3;
            // 
            // lblLog
            // 
            lblLog.AutoSize = true;
            lblLog.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLog.Location = new Point(12, 240);
            lblLog.Name = "lblLog";
            lblLog.Text = "Olay günlüğü:";
            // 
            // lstLog
            // 
            lstLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstLog.Font = new Font("Consolas", 9.5F);
            lstLog.HorizontalScrollbar = true;
            lstLog.IntegralHeight = false;
            lstLog.Location = new Point(12, 260);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(676, 228);
            lstLog.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 500);
            Controls.Add(lblPort);
            Controls.Add(nudPort);
            Controls.Add(btnBaslat);
            Controls.Add(btnDurdur);
            Controls.Add(lblDurum);
            Controls.Add(lblAdres);
            Controls.Add(lblIstemciler);
            Controls.Add(lstIstemciler);
            Controls.Add(lblLog);
            Controls.Add(lstLog);
            MinimumSize = new Size(560, 400);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chat Sunucusu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPort;
        private NumericUpDown nudPort;
        private Button btnBaslat;
        private Button btnDurdur;
        private Label lblDurum;
        private Label lblAdres;
        private Label lblIstemciler;
        private ListBox lstIstemciler;
        private Label lblLog;
        private ListBox lstLog;
    }
}