using System.Net.Sockets;
using System.Text;

namespace ChatServer
{
    // Sunucuya bağlı tek bir istemciyi temsil eder
    public class BagliIstemci
    {
        public TcpClient Tcp { get; }
        public StreamReader Okuyucu { get; }
        public StreamWriter Yazici { get; }
        public string KullaniciAdi { get; set; } = "";
        public string Adres { get; }
        public DateTime BaglanmaZamani { get; } = DateTime.Now;

        public BagliIstemci(TcpClient tcp)
        {
            Tcp = tcp;
            var akis = tcp.GetStream();
            Okuyucu = new StreamReader(akis, Encoding.UTF8);
            Yazici = new StreamWriter(akis, new UTF8Encoding(false)) { AutoFlush = true };
            Adres = tcp.Client.RemoteEndPoint?.ToString() ?? "bilinmiyor";
        }

        // İstemciye bir satır gönderir; bağlantı kopmuşsa sessizce geçer
        public void Gonder(string satir)
        {
            try
            {
                Yazici.WriteLine(satir);
            }
            catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException)
            {
                // Bağlantı kopmuş; dinleme döngüsü istemciyi listeden çıkaracak
            }
        }

        public void Kapat()
        {
            try { Tcp.Close(); } catch (Exception) { }
        }

        // Sunucu ekranındaki listede görünecek bilgi
        public override string ToString() =>
            $"{KullaniciAdi}   |   {Adres}   |   bağlanma: {BaglanmaZamani:HH:mm:ss}";
    }
}