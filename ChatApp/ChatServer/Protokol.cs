namespace ChatServer
{
    // Satır tabanlı basit metin protokolü. Alanlar '|' ile ayrılır.
    // İstemci → Sunucu:  KULLANICI|ad    MESAJ|metin    CIKIS|
    // Sunucu → İstemci:  MESAJ|saat|gönderen|metin
    //                    OZEL|saat|gönderen|alıcı|metin
    //                    SISTEM|saat|metin
    //                    LISTE|ad1,ad2,...
    public static class Protokol
    {
        private static string Saat => DateTime.Now.ToString("HH:mm:ss");

        // Gelen satırı tür ve içerik olarak ikiye ayırır
        public static (string Tur, string Icerik) Coz(string? satir)
        {
            if (string.IsNullOrEmpty(satir)) return ("", "");
            int i = satir.IndexOf('|');
            return i < 0 ? (satir, "") : (satir[..i], satir[(i + 1)..]);
        }

        public static string Mesaj(string gonderen, string metin) => $"MESAJ|{Saat}|{gonderen}|{metin}";
        public static string Ozel(string gonderen, string alici, string metin) => $"OZEL|{Saat}|{gonderen}|{alici}|{metin}";
        public static string Sistem(string metin) => $"SISTEM|{Saat}|{metin}";
        public static string Liste(IEnumerable<string> adlar) => "LISTE|" + string.Join(",", adlar);
    }
}