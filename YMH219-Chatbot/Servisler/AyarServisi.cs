using System.Text.Json;

namespace YMH219_Chatbot.Servisler
{
    /// <summary>API anahtarını kaynak kodun dışından okur.</summary>
    public static class AyarServisi
    {
        private const string DosyaAdi = "ayarlar.json";
        private const string OrtamDegiskeni = "GEMINI_API_KEY";

        /// <summary>
        /// Anahtarı önce ayarlar.json dosyasında, yoksa GEMINI_API_KEY ortam değişkeninde arar.
        /// Bulamazsa boş metin döndürür.
        /// </summary>
        public static string ApiAnahtariniOku()
        {
            string anahtar = DosyadanOku();
            if (anahtar.Length > 0)
                return anahtar;

            return Environment.GetEnvironmentVariable(OrtamDegiskeni)?.Trim() ?? "";
        }

        private static string DosyadanOku()
        {
            string yol = Path.Combine(AppContext.BaseDirectory, DosyaAdi);
            if (!File.Exists(yol))
                return "";

            try
            {
                var ayarlar = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(yol));
                return ayarlar?.GetValueOrDefault("GeminiApiAnahtari")?.Trim() ?? "";
            }
            catch (Exception hata) when (hata is JsonException or IOException or UnauthorizedAccessException)
            {
                // Dosya bozuksa anahtar yok sayılır; kullanıcı arayüzde uyarılır.
                return "";
            }
        }
    }
}
