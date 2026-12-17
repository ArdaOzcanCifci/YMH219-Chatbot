using System.Text;
using System.Text.Json;
using YMH219_Chatbot.Modeller;

namespace YMH219_Chatbot.Servisler
{
    /// <summary>
    /// Gemini API ile iletişimi ve konuşma geçmişini yöneten servis sınıfı.
    /// Form, HTTP ve JSON ayrıntılarını bilmeden yalnızca bu sınıfı kullanır.
    /// </summary>
    public class ChatServisi
    {
        private const string TemelAdres = "https://generativelanguage.googleapis.com/v1beta/models/";

        private readonly HttpClient _httpClient;
        private readonly string _apiAnahtari;
        private readonly List<ChatMesaji> _gecmis = new();

        public ChatServisi(HttpClient httpClient, string apiAnahtari)
        {
            _httpClient = httpClient;
            _apiAnahtari = apiAnahtari;
        }

        /// <summary>Kullanılacak Gemini modelinin adı.</summary>
        public string Model { get; set; } = "gemini-3.8-flash";

        /// <summary>Konuşma geçmişi dışarıya salt okunur olarak açılır.</summary>
        public IReadOnlyList<ChatMesaji> Gecmis => _gecmis;

        /// <summary>Mesajı önceki konuşmayla birlikte modele gönderir ve yanıtı döndürür.</summary>
        public async Task<string> MesajGonderAsync(string metin)
        {
            var kullaniciMesaji = new ChatMesaji(Gonderen.Kullanici, metin);

            using var istek = new HttpRequestMessage(HttpMethod.Post, $"{TemelAdres}{Model}:generateContent");
            istek.Headers.Add("x-goog-api-key", _apiAnahtari);
            istek.Content = new StringContent(GovdeHazirla(kullaniciMesaji), Encoding.UTF8, "application/json");

            using HttpResponseMessage cevap = await _httpClient.SendAsync(istek);
            cevap.EnsureSuccessStatusCode();
            string yanit = YanitiCozumle(await cevap.Content.ReadAsStringAsync());

            // Geçmişe yalnızca başarılı olan soru-yanıt çifti eklenir.
            _gecmis.Add(kullaniciMesaji);
            _gecmis.Add(new ChatMesaji(Gonderen.Bot, yanit));
            return yanit;
        }

        /// <summary>Geçmişi ve yeni mesajı Gemini'nin beklediği JSON biçimine çevirir.</summary>
        private string GovdeHazirla(ChatMesaji yeniMesaj)
        {
            var govde = new
            {
                contents = _gecmis.Append(yeniMesaj).Select(m => new
                {
                    role = m.Gonderen == Gonderen.Kullanici ? "user" : "model",
                    parts = new[] { new { text = m.Metin } }
                })
            };
            return JsonSerializer.Serialize(govde);
        }

        /// <summary>Yanıt JSON'undaki candidates[0].content.parts metinlerini birleştirir.</summary>
        private static string YanitiCozumle(string json)
        {
            using JsonDocument belge = JsonDocument.Parse(json);
            JsonElement parcalar = belge.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts");

            var metin = new StringBuilder();
            foreach (JsonElement parca in parcalar.EnumerateArray())
            {
                if (parca.TryGetProperty("text", out JsonElement yazi))
                    metin.Append(yazi.GetString());
            }
            return metin.ToString().Trim();
        }
    }
}
