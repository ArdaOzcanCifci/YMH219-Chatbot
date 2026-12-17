namespace YMH219_Chatbot.Modeller
{
    /// <summary>Sol panelde listelenen, kendi mesajları olan tek bir sohbet.</summary>
    public class Sohbet
    {
        private const int BaslikUzunlugu = 40;

        /// <summary>Sohbetin dosya adı olarak da kullanılan benzersiz kimliği.</summary>
        public string Id { get; init; } = Guid.NewGuid().ToString("N");
        public string Baslik { get; set; } = "Yeni sohbet";
        public DateTime GuncellenmeTarihi { get; set; } = DateTime.Now;
        public bool Arsivlendi { get; set; }
        public List<ChatMesaji> Mesajlar { get; set; } = new();

        /// <summary>Metni tek satırlık, kısa bir başlığa çevirir.</summary>
        public static string BaslikOlustur(string metin)
        {
            string tekSatir = string.Join(' ', metin.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
            return tekSatir.Length <= BaslikUzunlugu ? tekSatir : tekSatir[..BaslikUzunlugu].TrimEnd() + "…";
        }

        /// <summary>ListBox sohbeti bu metinle gösterir.</summary>
        public override string ToString() => Baslik;
    }
}
