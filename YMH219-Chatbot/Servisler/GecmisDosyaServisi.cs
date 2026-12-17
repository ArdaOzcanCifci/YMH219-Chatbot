using System.Text.Json;
using YMH219_Chatbot.Modeller;

namespace YMH219_Chatbot.Servisler
{
    /// <summary>Sohbet geçmişini JSON dosyasına yazar ve dosyadan okur.</summary>
    public static class GecmisDosyaServisi
    {
        public static async Task KaydetAsync(string yol, IReadOnlyList<ChatMesaji> gecmis)
        {
            string json = JsonSerializer.Serialize(gecmis, JsonSecenekleri.Dosya);
            await File.WriteAllTextAsync(yol, json);
        }

        /// <exception cref="JsonException">Dosya geçerli bir sohbet geçmişi değilse.</exception>
        public static async Task<List<ChatMesaji>> OkuAsync(string yol)
        {
            string json = await File.ReadAllTextAsync(yol);
            var gecmis = JsonSerializer.Deserialize<List<ChatMesaji>>(json, JsonSecenekleri.Dosya);

            if (gecmis is null || gecmis.Any(m => m is null || string.IsNullOrWhiteSpace(m.Metin)))
                throw new JsonException("Dosya geçerli bir sohbet geçmişi içermiyor.");

            return gecmis;
        }
    }
}
