using System.Net;
using System.Net.Sockets;

namespace ChatServer
{
    public partial class Form1 : Form
    {
        private readonly SunucuServisi sunucu = new SunucuServisi();

        public Form1()
        {
            InitializeComponent();

            sunucu.Bilgi += mesaj => UIGuncelle(() => LogEkle(mesaj));
            sunucu.IstemciListesiDegisti += () => UIGuncelle(IstemciListesiniYenile);

            btnBaslat.Click += BtnBaslat_Click;
            btnDurdur.Click += (s, e) => { sunucu.Durdur(); DurumuGuncelle(); };
            FormClosing += (s, e) => sunucu.Durdur();

            lblAdres.Text = "Bu bilgisayarın IP adres(ler)i: " + YerelIpAdresleri() +
                            "   (aynı bilgisayarda test için 127.0.0.1)";
            DurumuGuncelle();
        }

        private void BtnBaslat_Click(object? sender, EventArgs e)
        {
            try
            {
                sunucu.Baslat((int)nudPort.Value);
            }
            catch (SocketException ex)
            {
                MessageBox.Show("Sunucu başlatılamadı. Port başka bir program tarafından kullanılıyor olabilir.\n\n" +
                                "Ayrıntı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            DurumuGuncelle();
        }

        private void DurumuGuncelle()
        {
            bool calisiyor = sunucu.Calisiyor;
            lblDurum.Text = calisiyor ? $"● Çalışıyor (port {sunucu.Port})" : "■ Durduruldu";
            lblDurum.ForeColor = calisiyor ? Color.Green : Color.Gray;
            btnBaslat.Enabled = !calisiyor;
            btnDurdur.Enabled = calisiyor;
            nudPort.Enabled = !calisiyor;
        }

        private void IstemciListesiniYenile()
        {
            lstIstemciler.Items.Clear();
            foreach (var istemci in sunucu.Istemciler)
                lstIstemciler.Items.Add(istemci);
            lblIstemciler.Text = $"Bağlı istemciler ({sunucu.Istemciler.Count}):";
        }

        private void LogEkle(string mesaj)
        {
            lstLog.Items.Add($"[{DateTime.Now:HH:mm:ss}] {mesaj}");
            lstLog.TopIndex = lstLog.Items.Count - 1;
        }

        // Ağdaki diğer bilgisayarların bağlanabileceği IPv4 adresleri
        private static string YerelIpAdresleri()
        {
            try
            {
                var adresler = Dns.GetHostEntry(Dns.GetHostName()).AddressList
                    .Where(a => a.AddressFamily == AddressFamily.InterNetwork)
                    .Select(a => a.ToString());
                string sonuc = string.Join(", ", adresler);
                return sonuc == "" ? "bulunamadı" : sonuc;
            }
            catch (SocketException)
            {
                return "bulunamadı";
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