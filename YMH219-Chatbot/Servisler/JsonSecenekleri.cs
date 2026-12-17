using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace YMH219_Chatbot.Servisler
{
    /// <summary>Dosyaya yazılan tüm JSON'lar için ortak ayarlar.</summary>
    internal static class JsonSecenekleri
    {
        public static JsonSerializerOptions Dosya { get; } = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, // Türkçe karakterler okunur kalsın
            Converters = { new JsonStringEnumConverter() }
        };
    }
}
