# YMH219-Chatbot

Google Gemini modeline bağlanarak kullanıcıyla sohbet eden bir Windows Forms uygulaması.
Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi olarak geliştirilmiştir.

**Öğrenci:** Arda Özcan Çifci
**Öğrenci No:** 250542012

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
- Sol panelde sohbet listesi: her sohbet otomatik kaydedilir, yeni başlatılan sohbet listenin en üstüne eklenir
- Sohbetleri favorilere ekleme (favoriler ★ ile listenin en üstünde durur), silme (onaylı) ve yeniden adlandırma (sohbete sağ tıklayın)
- Sohbeti JSON dosyasına dışa aktarma ve dosyadan içe aktarma
- Açık sohbetin geçmişini temizleme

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

### Sohbet ekranı (favorilere eklenmiş sohbet)
![Sohbet ekranı](ekran-goruntuleri/sohbet-ekran.png)

### Geçersiz API anahtarında gösterilen hata
![Hata mesajı](ekran-goruntuleri/hata-mesaji.png)

## Proje Yapısı

| Dosya | Görevi |
| --- | --- |
| `Form1.cs` | Arayüz olayları |
| `Modeller/ChatMesaji.cs` | Tek bir mesajı temsil eder |
| `Modeller/Sohbet.cs` | Başlığı, tarihi, favori durumu ve mesajlarıyla bir sohbet |
| `Servisler/ChatServisi.cs` | Gemini isteği, yanıt çözümleme ve konuşma geçmişi |
| `Servisler/ChatServisiException.cs` | Kullanıcıya gösterilebilir sohbet hatası |
| `Servisler/AyarServisi.cs` | API anahtarını okur |
| `Servisler/SohbetDeposu.cs` | Sohbetleri ayrı JSON dosyalarında saklar, okur ve siler |
| `Servisler/GecmisDosyaServisi.cs` | Sohbeti dışa / içe aktarır |
| `Servisler/JsonSecenekleri.cs` | Dosyalar için ortak JSON ayarları |

## Bilinen Sınırlamalar / Geliştirme Notları

- İnternet bağlantısı gerekir; kullanım, Gemini API kotasıyla sınırlıdır.
- Her istekte geçmişin tamamı gönderilir; çok uzun sohbetlerde kota daha hızlı tükenir.
- Yanıt parça parça değil, tamamlanınca gösterilir.
- Markdown biçimlendirmesi işlenmez; bu yüzden varsayılan rol düz metin ister.
- Sohbetler `%LOCALAPPDATA%\YMH219-Chatbot\Sohbetler` klasöründe saklanır; başka bilgisayara taşınmak için "Dışa aktar" kullanılmalıdır.
- Sohbette arama yoktur.
- Google bir modeli kullanımdan kaldırırsa `ChatServisi.Modeller` listesi güncellenmelidir.
