using System.Text.Json;
using YMH219_Chatbot.Modeller;

namespace YMH219_Chatbot.Servisler
{
    /// <summary>Her sohbeti klasörde ayrı bir JSON dosyası olarak saklar.</summary>
    public class SohbetDeposu
    {
        private readonly string _klasor;

        public SohbetDeposu(string klasor)
        {
            _klasor = klasor;
        }

        /// <summary>Sohbetlerin varsayılan konumu: %LOCALAPPDATA%\YMH219-Chatbot\Sohbetler</summary>
        public static string VarsayilanKlasor { get; } = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YMH219-Chatbot", "Sohbetler");

        /// <summary>Kayıtlı tüm sohbetleri okur; bozuk dosyaları atlar.</summary>
        public List<Sohbet> TumunuYukle()
        {
            var sohbetler = new List<Sohbet>();
            if (!Directory.Exists(_klasor))
                return sohbetler;

            foreach (string dosya in Directory.EnumerateFiles(_klasor, "*.json"))
            {
                try
                {
                    Sohbet? sohbet = JsonSerializer.Deserialize<Sohbet>(File.ReadAllText(dosya), JsonSecenekleri.Dosya);
                    if (sohbet is not null && GecerliMi(sohbet, dosya))
                        sohbetler.Add(sohbet);
                }
                catch (Exception hata) when (hata is JsonException or IOException or UnauthorizedAccessException)
                {
                    // Okunamayan dosya yüzünden diğer sohbetler kaybolmasın diye bu dosya atlanır.
                }
            }
            return sohbetler;
        }

        /// <exception cref="IOException">Dosya yazılamazsa.</exception>
        public void Kaydet(Sohbet sohbet)
        {
            Directory.CreateDirectory(_klasor);
            File.WriteAllText(DosyaYolu(sohbet), JsonSerializer.Serialize(sohbet, JsonSecenekleri.Dosya));
        }

        /// <exception cref="IOException">Dosya silinemezse.</exception>
        public void Sil(Sohbet sohbet) => File.Delete(DosyaYolu(sohbet));

        private string DosyaYolu(Sohbet sohbet) => Path.Combine(_klasor, sohbet.Id + ".json");

        /// <summary>JSON'da eksik alan olmadığını ve kimliğin dosya adıyla eşleştiğini denetler.</summary>
        private static bool GecerliMi(Sohbet sohbet, string dosya) =>
            sohbet.Id == Path.GetFileNameWithoutExtension(dosya)
            && !string.IsNullOrWhiteSpace(sohbet.Baslik)
            && sohbet.Mesajlar is not null
            && sohbet.Mesajlar.All(m => m is not null && !string.IsNullOrWhiteSpace(m.Metin));
    }
}
