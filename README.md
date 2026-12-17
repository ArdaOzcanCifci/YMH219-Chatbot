# YMH219-Chatbot

Google Gemini modeline bağlanarak kullanıcıyla sohbet eden bir Windows Forms uygulaması.
Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi olarak geliştirilmiştir.

**Öğrenci:** Arda Özcan Çifci
**Öğrenci No:** _(buraya yazılacak)_

## Projenin Amacı

Bir büyük dil modeline HTTP isteği göndermek, konuşma geçmişini tutarak bağlamı korumak ve
sohbet mantığını arayüzden ayrı bir servis sınıfında kapsüllemek.

## Kullanılan Teknolojiler

- C# / .NET 10, Windows Forms
- `HttpClient` ve `async/await`
- `System.Text.Json`
- **Dil modeli:** bulut tabanlı Google Gemini API (`generateContent`)

Ek bir NuGet paketi kullanılmamıştır.

## Özellikler

- Mesaj gönderme ve botun yanıtını arayüzde görme (Enter: gönder, Shift+Enter: yeni satır)
- Önceki mesajların bağlamını koruma
- Bağlantı, geçersiz anahtar, kullanım sınırı ve zaman aşımı için anlaşılır hata mesajları
- Bota rol (sistem talimatı) verme
- Kullanılacak Gemini modelini seçme
- Seçilen model meşgulse veya kotası dolduysa otomatik olarak diğer modele geçme
- Sohbeti JSON dosyasına kaydetme ve dosyadan yükleme
- Sohbet geçmişini temizleme

## Kurulum ve Çalıştırma

Gereksinimler: Windows, .NET 10 SDK, .NET 10 destekleyen Visual Studio ve internet bağlantısı.

1. Depoyu klonlayın:
   ```
   git clone https://github.com/ArdaOzcanCifci/YMH219-Chatbot.git
   ```
2. [Google AI Studio](https://aistudio.google.com/apikey) üzerinden bir Gemini API anahtarı alın.
3. `YMH219-Chatbot/ayarlar.ornek.json` dosyasını aynı klasörde `ayarlar.json` adıyla kopyalayın ve anahtarınızı yazın:
   ```json
   {
     "GeminiApiAnahtari": "ANAHTARINIZ"
   }
   ```
   Dosya yerine `GEMINI_API_KEY` ortam değişkeni de kullanılabilir.
4. `YMH219-Chatbot.slnx` dosyasını Visual Studio ile açıp F5'e basın ya da şu komutu çalıştırın:
   ```
   dotnet run --project YMH219-Chatbot
   ```

> `ayarlar.json` dosyası `.gitignore` ile hariç tutulmuştur; API anahtarı depoya yüklenmez.

## Ekran Görüntüleri

### Ana ekran
![Ana ekran](ekran-goruntuleri/ana-ekran.png)

### Geçersiz API anahtarında gösterilen hata
![Hata mesajı](ekran-goruntuleri/hata-mesaji.png)

## Proje Yapısı

| Dosya | Görevi |
| --- | --- |
| `Form1.cs` | Arayüz olayları |
| `Modeller/ChatMesaji.cs` | Tek bir mesajı temsil eder |
| `Servisler/ChatServisi.cs` | Gemini isteği, yanıt çözümleme ve konuşma geçmişi |
| `Servisler/ChatServisiException.cs` | Kullanıcıya gösterilebilir sohbet hatası |
| `Servisler/AyarServisi.cs` | API anahtarını okur |
| `Servisler/GecmisDosyaServisi.cs` | Geçmişi dosyaya yazar ve dosyadan okur |

## Bilinen Sınırlamalar / Geliştirme Notları

- İnternet bağlantısı gerekir; kullanım, Gemini API kotasıyla sınırlıdır.
- Her istekte geçmişin tamamı gönderilir; çok uzun sohbetlerde kota daha hızlı tükenir.
- Yanıt parça parça değil, tamamlanınca gösterilir.
- Markdown biçimlendirmesi işlenmez; bu yüzden varsayılan rol düz metin ister.
- Sohbet otomatik kaydedilmez; "Kaydet" düğmesi kullanılmalıdır.
- Google bir modeli kullanımdan kaldırırsa `ChatServisi.Modeller` listesi güncellenmelidir.
