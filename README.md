# İstemci-Sunucu Chat Uygulaması (YMH219-ChatApp)

TCP/IP üzerinden çalışan, Windows Forms ile geliştirilmiş bir istemci-sunucu sohbet
uygulaması. Bir sunucu ve birden fazla istemci aynı bilgisayarda veya aynı yerel ağda
mesajlaşabilir.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi olarak geliştirilmiştir.

## Kullanılan Teknolojiler
- C# / .NET 9
- Windows Forms
- System.Net.Sockets (TcpListener, TcpClient)
- StreamReader / StreamWriter (UTF-8, satır tabanlı protokol)
- async / await ile asenkron bağlantı ve mesaj dinleme
- Ek NuGet paketi kullanılmamıştır

## Proje Yapısı
Çözüm (`ChatApp/ChatApp.sln`) iki projeden oluşur:

**ChatServer**
- `Protokol.cs` — Mesaj biçimlerini oluşturan ve çözen yardımcı sınıf
- `BagliIstemci.cs` — Sunucuya bağlı tek bir istemci (bağlantı, kullanıcı adı, adres, bağlanma zamanı)
- `SunucuServisi.cs` — Bağlantıları kabul etme, mesajları dağıtma, istemci listesini yönetme
- `Form1.cs` — Sunucu arayüzü

**ChatClient**
- `IstemciServisi.cs` — Sunucuya bağlanma, mesaj gönderme, gelen mesajları olay (event) olarak bildirme
- `Form1.cs` — İstemci arayüzü

### Mesaj Protokolü
| Yön | Biçim |
|---|---|
| İstemci → Sunucu | `KULLANICI\|ad`, `MESAJ\|metin`, `CIKIS\|` |
| Sunucu → İstemci | `MESAJ\|saat\|gönderen\|metin`, `OZEL\|saat\|gönderen\|alıcı\|metin`, `SISTEM\|saat\|metin`, `LISTE\|ad1,ad2` |

## Kurulum ve Çalıştırma
1. Visual Studio 2022 veya üzerini ".NET masaüstü geliştirme" iş yüküyle kurun.
2. Depoyu klonlayın:
   `git clone https://github.com/Mehmetsait21/YMH219-ChatApp.git`
3. `ChatApp/ChatApp.sln` dosyasını açın.
4. F5 ile çalıştırın; sunucu ve istemci birlikte açılır.
   Ek istemci için: ChatClient → sağ tık → Hata Ayıkla → Yeni Örnek Başlat.
5. Sunucuda **Sunucuyu Başlat**'a basın (varsayılan port 5000).
   Windows Güvenlik Duvarı izin isterse onaylayın.
6. İstemcide sunucu adresi (`127.0.0.1` veya sunucuda gösterilen IP), port ve kullanıcı adı
   girerek **Bağlan**'a basın.

## Özellikler
- Sunucu: port seçimi, başlat/durdur, bağlı istemcilerin listesi (kullanıcı adı, IP:port, bağlanma saati), olay günlüğü
- İstemci: kullanıcı adı ile bağlanma, mesaj gönderme (Enter veya Gönder), bağlantıyı kesme
- Gönderilen ve alınan tüm mesajlar zaman bilgisiyle gösterilir
- Birden fazla istemci aynı sohbet odasında mesajlaşabilir
- Özel mesaj: `@kullaniciadi mesaj` biçiminde veya listede kullanıcıya çift tıklayarak
- Çevrimiçi kullanıcı listesi
- Aynı kullanıcı adıyla ikinci bağlantı engellenir
- Renkli mesaj gösterimi (kendi mesajı, diğerleri, özel ve sistem mesajları)
- Sohbet geçmişini .txt dosyasına kaydetme
- Hata yönetimi: sunucu kapalıyken bağlanma, bağlantının kopması ve port çakışması
  durumlarında uygulama kapanmadan kullanıcıya mesaj gösterilir

## Ekran Görüntüleri

### Sunucu
![Sunucu](screenshots/1.png)

### İki İstemci Arasında Mesajlaşma
![İstemciler](screenshots/2.png)

### Bağlantı Hatası Bildirimi
![Hata](screenshots/3.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Mesajlar şifrelenmeden düz metin olarak gönderilir; yalnızca yerel ağ kullanımı içindir.
- Sunucu kapandığında mesaj geçmişi sunucu tarafında saklanmaz.
- Farklı bilgisayarlardan bağlanmak için sunucu bilgisayarında güvenlik duvarı izni gerekir.

## Geliştiren
- Ad Soyad: Mehmet Sait TAYŞİ
- Öğrenci No: 250541074
