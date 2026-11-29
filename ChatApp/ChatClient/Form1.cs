using System.Net.Sockets;

namespace ChatClient
{
    public partial class Form1 : Form
    {
        private readonly IstemciServisi istemci = new IstemciServisi();

        public Form1()
        {
            InitializeComponent();

            // Sunucudan gelen olaylar
            istemci.MesajGeldi += (saat, gonderen, metin) => UIGuncelle(() =>
                MesajYaz($"[{saat}] {gonderen}: {metin}",
                         gonderen == istemci.KullaniciAdi ? Color.RoyalBlue : Color.Black));

            istemci.OzelMesajGeldi += (saat, gonderen, alici, metin) => UIGuncelle(() =>
                MesajYaz($"[{saat}] (özel) {gonderen} → {alici}: {metin}", Color.DarkMagenta));

            istemci.SistemMesajiGeldi += (saat, metin) => UIGuncelle(() =>
                MesajYaz($"[{saat}] * {metin}", Color.Gray));

            istemci.KullaniciListesiGeldi += adlar => UIGuncelle(() =>
            {
                lstKullanicilar.Items.Clear();
                lstKullanicilar.Items.AddRange(adlar);
                lblCevrimici.Text = $"Çevrimiçi kullanıcılar ({adlar.Length}):";
            });

            istemci.BaglantiKesildi += sebep => UIGuncelle(() =>
            {
                MesajYaz($"[{DateTime.Now:HH:mm:ss}] * {sebep}", Color.Firebrick);
                DurumuGuncelle();
                MessageBox.Show(sebep, "Bağlantı kesildi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            });

            // Arayüz olayları
            btnBaglan.Click += BtnBaglan_Click;
            btnKes.Click += BtnKes_Click;
            btnGonder.Click += (s, e) => MesajiGonder();
            btnGecmisKaydet.Click += BtnGecmisKaydet_Click;
            txtMesaj.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;   // "bip" sesini engelle
                    MesajiGonder();
                }
            };
            lstKullanicilar.DoubleClick += (s, e) =>
            {
                if (lstKullanicilar.SelectedItem is string ad)
                {
                    txtMesaj.Text = $"@{ad} ";
                    txtMesaj.Focus();
                    txtMesaj.SelectionStart = txtMesaj.Text.Length;
                }
            };
            FormClosing += (s, e) => { if (istemci.Bagli) istemci.BaglantiyiKes(); };

            DurumuGuncelle();
        }

        private async void BtnBaglan_Click(object? sender, EventArgs e)
        {
            string ad = txtKullanici.Text.Trim();
            if (ad == "" || ad.Contains('|') || ad.Contains(',') || ad.Contains(' '))
            {
                MessageBox.Show("Geçerli bir kullanıcı adı girin (boşluk, | ve , kullanmayın).", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKullanici.Focus();
                return;
            }

            btnBaglan.Enabled = false;
            lblDurum.Text = "… Bağlanıyor";
            lblDurum.ForeColor = Color.DarkOrange;

            try
            {
                await istemci.BaglanAsync(txtSunucu.Text.Trim(), (int)nudPort.Value, ad);
                MesajYaz($"[{DateTime.Now:HH:mm:ss}] * Sunucuya bağlanıldı.", Color.Green);
            }
            catch (Exception ex) when (ex is SocketException || ex is OperationCanceledException ||
                                       ex is IOException || ex is ArgumentException)
            {
                MessageBox.Show("Sunucuya bağlanılamadı.\n\nSunucunun çalıştığından ve adres/port bilgisinin " +
                                "doğru olduğundan emin olun.\n\nAyrıntı: " + ex.Message,
                                "Bağlantı hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            DurumuGuncelle();
            if (istemci.Bagli) txtMesaj.Focus();
        }

        private void BtnKes_Click(object? sender, EventArgs e)
        {
            istemci.BaglantiyiKes();
            MesajYaz($"[{DateTime.Now:HH:mm:ss}] * Bağlantı kesildi.", Color.Gray);
            DurumuGuncelle();
        }

        private void MesajiGonder()
        {
            string metin = txtMesaj.Text.Trim();
            if (metin == "") return;

            if (!istemci.Bagli)
            {
                MessageBox.Show("Önce sunucuya bağlanın.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                istemci.MesajGonder(metin);
                txtMesaj.Clear();
            }
            catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException ||
                                       ex is InvalidOperationException)
            {
                MessageBox.Show("Mesaj gönderilemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            txtMesaj.Focus();
        }

        // İsteğe bağlı: mesaj geçmişini .txt dosyasına kaydet
        private void BtnGecmisKaydet_Click(object? sender, EventArgs e)
        {
            if (rtbMesajlar.TextLength == 0)
            {
                MessageBox.Show("Kaydedilecek mesaj yok.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "Metin dosyası (*.txt)|*.txt",
                FileName = $"sohbet_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                File.WriteAllText(dialog.FileName, rtbMesajlar.Text);
                MessageBox.Show("Sohbet geçmişi kaydedildi.", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya yazılamadı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Mesaj kutusuna renkli satır ekler
        private void MesajYaz(string satir, Color renk)
        {
            rtbMesajlar.SelectionStart = rtbMesajlar.TextLength;
            rtbMesajlar.SelectionLength = 0;
            rtbMesajlar.SelectionColor = renk;
            rtbMesajlar.AppendText(satir + Environment.NewLine);
            rtbMesajlar.SelectionColor = rtbMesajlar.ForeColor;
            rtbMesajlar.ScrollToCaret();
        }

        private void DurumuGuncelle()
        {
            bool bagli = istemci.Bagli;
            lblDurum.Text = bagli ? $"● Bağlı ({istemci.KullaniciAdi})" : "■ Bağlı değil";
            lblDurum.ForeColor = bagli ? Color.Green : Color.Gray;

            btnBaglan.Enabled = !bagli;
            btnKes.Enabled = bagli;
            btnGonder.Enabled = bagli;
            txtMesaj.Enabled = bagli;
            txtSunucu.Enabled = !bagli;
            nudPort.Enabled = !bagli;
            txtKullanici.Enabled = !bagli;

            Text = bagli ? $"Chat İstemcisi — {istemci.KullaniciAdi}" : "Chat İstemcisi";
            if (!bagli)
            {
                lstKullanicilar.Items.Clear();
                lblCevrimici.Text = "Çevrimiçi kullanıcılar:";
            }
        }

        // Olaylar arka plandan gelirse arayüzü güvenli şekilde güncelle
        private void UIGuncelle(Action islem)
        {
            if (IsDisposed) return;
            if (InvokeRequired) BeginInvoke(islem);
            else islem();
        }
    }
}