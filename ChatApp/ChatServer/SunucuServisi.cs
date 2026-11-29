using System.Net;
using System.Net.Sockets;

namespace ChatServer
{
    // TcpListener ile bağlantıları kabul eden ve mesajları dağıtan sunucu
    public class SunucuServisi
    {
        private TcpListener? dinleyici;
        private readonly List<BagliIstemci> istemciler = new List<BagliIstemci>();

        public IReadOnlyList<BagliIstemci> Istemciler => istemciler;
        public bool Calisiyor { get; private set; }
        public int Port { get; private set; }

        public event Action<string>? Bilgi;                 // Olay günlüğü mesajları
        public event Action? IstemciListesiDegisti;

        // Port kullanımdaysa SocketException fırlatır (formda yakalanır)
        public void Baslat(int port)
        {
            dinleyici = new TcpListener(IPAddress.Any, port);
            dinleyici.Start();
            Port = port;
            Calisiyor = true;
            Bilgi?.Invoke($"Sunucu {port} portunda başlatıldı.");
            _ = BaglantilariKabulEtAsync();
        }

        public void Durdur()
        {
            if (!Calisiyor) return;
            Calisiyor = false;

            HerkeseGonder(Protokol.Sistem("Sunucu kapatıldı."));
            foreach (var istemci in istemciler.ToList())
                istemci.Kapat();
            istemciler.Clear();

            dinleyici?.Stop();
            dinleyici = null;
            IstemciListesiDegisti?.Invoke();
            Bilgi?.Invoke("Sunucu durduruldu.");
        }

        // Yeni bağlantıları asenkron olarak bekler
        private async Task BaglantilariKabulEtAsync()
        {
            while (Calisiyor && dinleyici != null)
            {
                TcpClient tcp;
                try
                {
                    tcp = await dinleyici.AcceptTcpClientAsync();
                }
                catch (Exception)
                {
                    break;   // Sunucu durdurulduğunda bekleme sona erer
                }
                _ = IstemciyiDinleAsync(new BagliIstemci(tcp));
            }
        }

        // Tek bir istemciden gelen satırları okur
        private async Task IstemciyiDinleAsync(BagliIstemci istemci)
        {
            try
            {
                // İlk satır kullanıcı adı olmalı: KULLANICI|ad
                var (tur, ad) = Protokol.Coz(await istemci.Okuyucu.ReadLineAsync());
                if (tur != "KULLANICI" || string.IsNullOrWhiteSpace(ad))
                {
                    istemci.Kapat();
                    return;
                }

                if (istemciler.Any(i => i.KullaniciAdi.Equals(ad, StringComparison.OrdinalIgnoreCase)))
                {
                    istemci.Gonder(Protokol.Sistem($"'{ad}' kullanıcı adı kullanımda. Başka bir ad deneyin."));
                    istemci.Kapat();
                    Bilgi?.Invoke($"{istemci.Adres} reddedildi: '{ad}' adı kullanımda.");
                    return;
                }

                istemci.KullaniciAdi = ad;
                istemciler.Add(istemci);
                Bilgi?.Invoke($"{ad} bağlandı ({istemci.Adres}).");
                IstemciListesiDegisti?.Invoke();
                HerkeseGonder(Protokol.Sistem($"{ad} sohbete katıldı."));
                KullaniciListesiniGonder();

                while (true)
                {
                    string? satir = await istemci.Okuyucu.ReadLineAsync();
                    if (satir == null) break;   // Bağlantı kapandı

                    var (t, metin) = Protokol.Coz(satir);
                    if (t == "CIKIS") break;
                    if (t == "MESAJ" && !string.IsNullOrWhiteSpace(metin))
                        MesajiIsle(istemci, metin);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException)
            {
                // İstemci beklenmedik şekilde koptu
            }
            finally
            {
                if (istemciler.Remove(istemci))
                {
                    Bilgi?.Invoke($"{istemci.KullaniciAdi} ayrıldı.");
                    IstemciListesiDegisti?.Invoke();
                    HerkeseGonder(Protokol.Sistem($"{istemci.KullaniciAdi} sohbetten ayrıldı."));
                    KullaniciListesiniGonder();
                }
                istemci.Kapat();
            }
        }

        // Normal mesajı herkese, "@ad mesaj" biçimindekini yalnızca o kişiye gönderir
        private void MesajiIsle(BagliIstemci gonderen, string metin)
        {
            if (metin.StartsWith('@'))
            {
                int bosluk = metin.IndexOf(' ');
                if (bosluk > 1)
                {
                    string hedefAd = metin[1..bosluk];
                    string ozelMetin = metin[(bosluk + 1)..];
                    var hedef = istemciler.FirstOrDefault(i =>
                        i.KullaniciAdi.Equals(hedefAd, StringComparison.OrdinalIgnoreCase));

                    if (hedef == null)
                    {
                        gonderen.Gonder(Protokol.Sistem($"'{hedefAd}' adlı kullanıcı bulunamadı."));
                        return;
                    }

                    string satir = Protokol.Ozel(gonderen.KullaniciAdi, hedef.KullaniciAdi, ozelMetin);
                    hedef.Gonder(satir);
                    if (hedef != gonderen) gonderen.Gonder(satir);
                    Bilgi?.Invoke($"(özel) {gonderen.KullaniciAdi} → {hedef.KullaniciAdi}");
                    return;
                }
            }

            Bilgi?.Invoke($"{gonderen.KullaniciAdi}: {metin}");
            HerkeseGonder(Protokol.Mesaj(gonderen.KullaniciAdi, metin));
        }

        private void HerkeseGonder(string satir)
        {
            foreach (var istemci in istemciler.ToList())
                istemci.Gonder(satir);
        }

        private void KullaniciListesiniGonder() =>
            HerkeseGonder(Protokol.Liste(istemciler.Select(i => i.KullaniciAdi)));
    }
}