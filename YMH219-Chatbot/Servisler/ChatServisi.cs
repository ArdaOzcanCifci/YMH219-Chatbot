using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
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

        private static readonly JsonSerializerOptions _jsonAyarlari = new()
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        private readonly HttpClient _httpClient;
        private readonly string _apiAnahtari;
        private readonly List<ChatMesaji> _gecmis = new();

        public ChatServisi(HttpClient httpClient, string apiAnahtari)
        {
            _httpClient = httpClient;
            _apiAnahtari = apiAnahtari;
        }

        /// <summary>Arayüzde seçilebilen Gemini modelleri.</summary>
        public static IReadOnlyList<string> Modeller { get; } =
            new[] { "gemini-3.8-flash", "gemini-3.6-flash", "gemini-3.5-flash-lite" };

        /// <summary>İlk denenecek Gemini modelinin adı.</summary>
        public string Model { get; set; } = Modeller[0];

        /// <summary>Son yanıtı veren model; seçilen model meşgulse ondan farklı olabilir.</summary>
        public string SonYanitlayanModel { get; private set; } = "";

        /// <summary>Botun rolünü belirleyen sistem talimatı; boş bırakılabilir.</summary>
        public string SistemTalimati { get; set; } = "";

        /// <summary>Konuşma geçmişi dışarıya salt okunur olarak açılır.</summary>
        public IReadOnlyList<ChatMesaji> Gecmis => _gecmis;

        /// <summary>Mesajı önceki konuşmayla birlikte modele gönderir ve yanıtı döndürür.</summary>
        /// <exception cref="ChatServisiException">Servise erişilemezse veya yanıt alınamazsa.</exception>
        public async Task<string> MesajGonderAsync(string metin)
        {
            if (string.IsNullOrWhiteSpace(_apiAnahtari))
                throw new ChatServisiException("Gemini API anahtarı bulunamadı. Lütfen ayarlar.json dosyasını oluşturun.");

            var kullaniciMesaji = new ChatMesaji(Gonderen.Kullanici, metin);
            string json = await UygunModeleGonderAsync(GovdeHazirla(kullaniciMesaji));
            string yanit = YanitiCozumle(json);

            // Geçmişe yalnızca başarılı olan soru-yanıt çifti eklenir.
            _gecmis.Add(kullaniciMesaji);
            _gecmis.Add(new ChatMesaji(Gonderen.Bot, yanit));
            return yanit;
        }

        public void GecmisiTemizle() => _gecmis.Clear();

        /// <summary>Mevcut konuşmanın yerine verilen geçmişi koyar.</summary>
        public void GecmisiDegistir(IEnumerable<ChatMesaji> yeniGecmis)
        {
            _gecmis.Clear();
            _gecmis.AddRange(yeniGecmis);
        }

        /// <summary>Önce seçilen modeli dener; model yanıt veremiyorsa sırayla diğerlerine geçer.</summary>
        private async Task<string> UygunModeleGonderAsync(string govde)
        {
            ChatServisiException? sonHata = null;

            foreach (string model in Modeller.Prepend(Model).Distinct())
            {
                try
                {
                    string json = await IstekGonderAsync(model, govde);
                    SonYanitlayanModel = model;
                    return json;
                }
                catch (ChatServisiException hata) when (hata.BaskaModelDenenebilir)
                {
                    sonHata = hata;
                }
            }

            throw new ChatServisiException("Modellerin hiçbiri şu anda yanıt veremiyor. Son hata: " + sonHata?.Message, sonHata);
        }

        /// <summary>POST isteğini gönderir; ağ ve HTTP hatalarını anlaşılır mesajlara çevirir.</summary>
        private async Task<string> IstekGonderAsync(string model, string govde)
        {
            using var istek = new HttpRequestMessage(HttpMethod.Post, $"{TemelAdres}{model}:generateContent");
            istek.Headers.Add("x-goog-api-key", _apiAnahtari);
            istek.Content = new StringContent(govde, Encoding.UTF8, "application/json");

            try
            {
                using HttpResponseMessage cevap = await _httpClient.SendAsync(istek);
                string json = await cevap.Content.ReadAsStringAsync();

                if (!cevap.IsSuccessStatusCode)
                {
                    throw new ChatServisiException(HataMesajiOlustur(cevap.StatusCode, json))
                    {
                        BaskaModelDenenebilir = ModeleOzguHataMi(cevap.StatusCode)
                    };
                }

                return json;
            }
            catch (HttpRequestException hata)
            {
                throw new ChatServisiException("Gemini servisine erişilemedi. İnternet bağlantınızı kontrol edin.", hata);
            }
            catch (TaskCanceledException hata)
            {
                throw new ChatServisiException("Gemini servisi zamanında yanıt vermedi. Lütfen tekrar deneyin.", hata);
            }
        }

        /// <summary>Model kaldırılmış, kotası dolmuş veya meşgul ise true döndürür.</summary>
        private static bool ModeleOzguHataMi(HttpStatusCode kod) =>
            kod is HttpStatusCode.NotFound or HttpStatusCode.TooManyRequests or >= HttpStatusCode.InternalServerError;

        /// <summary>HTTP durum kodunu kullanıcının anlayacağı bir açıklamaya çevirir.</summary>
        private static string HataMesajiOlustur(HttpStatusCode kod, string json)
        {
            // Gemini, geçersiz anahtar için 401 yerine 400 kodu döndürür.
            if (json.Contains("API_KEY_INVALID"))
                return "API anahtarı geçersiz. ayarlar.json dosyasındaki anahtarı kontrol edin.";

            return kod switch
            {
                HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden =>
                    "API anahtarının bu işlem için yetkisi yok.",
                HttpStatusCode.NotFound => "Model bulunamadı.",
                HttpStatusCode.TooManyRequests => "Kullanım sınırına ulaşıldı. Biraz bekleyip tekrar deneyin.",
                >= HttpStatusCode.InternalServerError =>
                    $"Gemini servisi şu anda yanıt veremiyor (HTTP {(int)kod}). Biraz sonra tekrar deneyin.",
                _ => $"İstek başarısız oldu (HTTP {(int)kod})."
            };
        }

        /// <summary>Geçmişi ve yeni mesajı Gemini'nin beklediği JSON biçimine çevirir.</summary>
        private string GovdeHazirla(ChatMesaji yeniMesaj)
        {
            var govde = new
            {
                // Boş talimat geçersiz sayıldığı için alan yalnızca doluysa gönderilir.
                system_instruction = string.IsNullOrWhiteSpace(SistemTalimati)
                    ? null
                    : new { parts = new[] { new { text = SistemTalimati } } },
                contents = _gecmis.Append(yeniMesaj).Select(m => new
                {
                    role = m.Gonderen == Gonderen.Kullanici ? "user" : "model",
                    parts = new[] { new { text = m.Metin } }
                })
            };
            return JsonSerializer.Serialize(govde, _jsonAyarlari);
        }

        /// <summary>Yanıt JSON'undaki candidates[0].content.parts metinlerini birleştirir.</summary>
        private static string YanitiCozumle(string json)
        {
            var metin = new StringBuilder();
            try
            {
                using JsonDocument belge = JsonDocument.Parse(json);
                JsonElement parcalar = belge.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts");

                foreach (JsonElement parca in parcalar.EnumerateArray())
                {
                    if (parca.TryGetProperty("text", out JsonElement yazi))
                        metin.Append(yazi.GetString());
                }
            }
            catch (Exception hata) when (hata is JsonException or KeyNotFoundException
                                             or InvalidOperationException or IndexOutOfRangeException)
            {
                // Güvenlik filtresine takılan isteklerde "candidates" veya "parts" alanı gelmez.
                throw new ChatServisiException("Modelden geçerli bir yanıt alınamadı. Mesajınızı değiştirip tekrar deneyin.", hata);
            }

            if (string.IsNullOrWhiteSpace(metin.ToString()))
                throw new ChatServisiException("Model boş yanıt döndürdü. Lütfen tekrar deneyin.");

            return metin.ToString().Trim();
        }
    }
}
