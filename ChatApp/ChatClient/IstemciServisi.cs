using System.Net.Sockets;
using System.Text;

namespace ChatClient
{
    // Sunucuya bağlanan, mesaj gönderen ve gelen mesajları olay olarak bildiren istemci
    public class IstemciServisi
    {
        private TcpClient? tcp;
        private StreamReader? okuyucu;
        private StreamWriter? yazici;

        public bool Bagli => tcp != null;
        public string KullaniciAdi { get; private set; } = "";

        public event Action<string, string, string>? MesajGeldi;              // saat, gönderen, metin
        public event Action<string, string, string, string>? OzelMesajGeldi;  // saat, gönderen, alıcı, metin
        public event Action<string, string>? SistemMesajiGeldi;               // saat, metin
        public event Action<string[]>? KullaniciListesiGeldi;
        public event Action<string>? BaglantiKesildi;                         // sebep

        // Sunucuya bağlanır; bağlanamazsa hata fırlatır (formda yakalanır)
        public async Task BaglanAsync(string sunucu, int port, string kullaniciAdi)
        {
            try
            {
                tcp = new TcpClient();
                using var zamanAsimi = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                await tcp.ConnectAsync(sunucu, port, zamanAsimi.Token);

                var akis = tcp.GetStream();
                okuyucu = new StreamReader(akis, Encoding.UTF8);
                yazici = new StreamWriter(akis, new UTF8Encoding(false)) { AutoFlush = true };
                KullaniciAdi = kullaniciAdi;

                yazici.WriteLine($"KULLANICI|{kullaniciAdi}");
            }
            catch
            {
                Temizle();
                throw;
            }

            _ = DinleAsync();
        }

        // Sunucudan gelen satırları arka planda (async) okur
        private async Task DinleAsync()
        {
            var buBaglanti = tcp;
            var r = okuyucu;
            string sebep = "Sunucu bağlantıyı kapattı.";

            try
            {
                while (r != null)
                {
                    string? satir = await r.ReadLineAsync();
                    if (satir == null) break;
                    SatiriIsle(satir);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException)
            {
                sebep = "Sunucu ile bağlantı koptu.";
            }

            // Bağlantıyı kullanıcı kendisi kesmediyse forma bildir
            if (tcp != null && tcp == buBaglanti)
            {
                Temizle();
                BaglantiKesildi?.Invoke(sebep);
            }
        }

        // Protokol: MESAJ|saat|gönderen|metin  OZEL|saat|gönderen|alıcı|metin
        //           SISTEM|saat|metin          LISTE|ad1,ad2,...
        private void SatiriIsle(string satir)
        {
            string tur = satir.Split('|', 2)[0];
            switch (tur)
            {
                case "MESAJ":
                    {
                        var p = satir.Split('|', 4);
                        if (p.Length == 4) MesajGeldi?.Invoke(p[1], p[2], p[3]);
                        break;
                    }
                case "OZEL":
                    {
                        var p = satir.Split('|', 5);
                        if (p.Length == 5) OzelMesajGeldi?.Invoke(p[1], p[2], p[3], p[4]);
                        break;
                    }
                case "SISTEM":
                    {
                        var p = satir.Split('|', 3);
                        if (p.Length == 3) SistemMesajiGeldi?.Invoke(p[1], p[2]);
                        break;
                    }
                case "LISTE":
                    {
                        var p = satir.Split('|', 2);
                        string[] adlar = p.Length == 2 && p[1] != "" ? p[1].Split(',') : Array.Empty<string>();
                        KullaniciListesiGeldi?.Invoke(adlar);
                        break;
                    }
            }
        }

        public void MesajGonder(string metin)
        {
            if (yazici == null)
                throw new InvalidOperationException("Sunucuya bağlı değilsiniz.");
            yazici.WriteLine($"MESAJ|{metin}");
        }

        public void BaglantiyiKes()
        {
            try
            {
                yazici?.WriteLine("CIKIS|");
            }
            catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException)
            {
                // Bağlantı zaten kopmuş olabilir
            }
            Temizle();
        }

        private void Temizle()
        {
            try { tcp?.Close(); } catch (Exception) { }
            tcp = null;
            okuyucu = null;
            yazici = null;
        }
    }
}
