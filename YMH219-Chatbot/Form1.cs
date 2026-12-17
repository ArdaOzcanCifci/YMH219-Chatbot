using System.Text.Json;
using YMH219_Chatbot.Modeller;
using YMH219_Chatbot.Servisler;

namespace YMH219_Chatbot
{
    public partial class Form1 : Form
    {
        private const string VarsayilanRol =
            "Sen yardımsever bir ders asistanısın. Kısa ve anlaşılır Türkçe yanıtlar ver. Markdown kullanma, düz metin yaz.";

        private const string DosyaFiltresi = "Sohbet geçmişi (*.json)|*.json";

        private static readonly HttpClient _httpClient = new() { Timeout = TimeSpan.FromSeconds(60) };

        private readonly ChatServisi _chatServisi;

        public Form1()
        {
            InitializeComponent();

            string apiAnahtari = AyarServisi.ApiAnahtariniOku();
            _chatServisi = new ChatServisi(_httpClient, apiAnahtari);

            cmbModel.Items.AddRange(ChatServisi.Modeller.ToArray());
            cmbModel.SelectedItem = _chatServisi.Model;
            txtRol.Text = VarsayilanRol;

            if (apiAnahtari.Length == 0)
                lblDurum.Text = "API anahtarı bulunamadı. Kurulum için README dosyasına bakın.";
        }

        private async void btnGonder_Click(object? sender, EventArgs e)
        {
            string metin = txtMesaj.Text.Trim();
            if (metin.Length == 0)
            {
                lblDurum.Text = "Lütfen bir mesaj yazın.";
                return;
            }

            _chatServisi.Model = cmbModel.Text;
            _chatServisi.SistemTalimati = txtRol.Text.Trim();

            MesgulAyarla(true);
            try
            {
                string yanit = await _chatServisi.MesajGonderAsync(metin);

                MesajiEkranaYaz(new ChatMesaji(Gonderen.Kullanici, metin));
                MesajiEkranaYaz(new ChatMesaji(Gonderen.Bot, yanit));
                txtMesaj.Clear();

                string yanitlayan = _chatServisi.SonYanitlayanModel;
                lblDurum.Text = yanitlayan == _chatServisi.Model
                    ? "Hazır"
                    : $"{_chatServisi.Model} yanıt veremedi, {yanitlayan} kullanıldı.";
            }
            catch (ChatServisiException hata)
            {
                // Yazılan mesaj kutuda kalır; kullanıcı yeniden gönderebilir.
                lblDurum.Text = "Mesaj gönderilemedi.";
                HataGoster(hata.Message);
            }
            finally
            {
                MesgulAyarla(false);
                txtMesaj.Focus();
            }
        }

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            _chatServisi.GecmisiTemizle();
            rtbSohbet.Clear();
            lblDurum.Text = "Sohbet geçmişi temizlendi.";
            txtMesaj.Focus();
        }

        private async void btnKaydet_Click(object? sender, EventArgs e)
        {
            if (_chatServisi.Gecmis.Count == 0)
            {
                lblDurum.Text = "Kaydedilecek bir sohbet yok.";
                return;
            }

            using var pencere = new SaveFileDialog { Filter = DosyaFiltresi, FileName = "sohbet.json" };
            if (pencere.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                await GecmisDosyaServisi.KaydetAsync(pencere.FileName, _chatServisi.Gecmis);
                lblDurum.Text = "Sohbet kaydedildi.";
            }
            catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
            {
                HataGoster("Sohbet kaydedilemedi: " + hata.Message);
            }
        }

        private async void btnYukle_Click(object? sender, EventArgs e)
        {
            using var pencere = new OpenFileDialog { Filter = DosyaFiltresi };
            if (pencere.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                List<ChatMesaji> gecmis = await GecmisDosyaServisi.OkuAsync(pencere.FileName);
                _chatServisi.GecmisiDegistir(gecmis);

                rtbSohbet.Clear();
                foreach (ChatMesaji mesaj in gecmis)
                    MesajiEkranaYaz(mesaj);
                lblDurum.Text = "Sohbet yüklendi.";
            }
            catch (JsonException)
            {
                HataGoster("Seçilen dosya geçerli bir sohbet geçmişi değil.");
            }
            catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
            {
                HataGoster("Sohbet yüklenemedi: " + hata.Message);
            }
        }

        private void HataGoster(string mesaj) =>
            MessageBox.Show(this, mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private void txtMesaj_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                btnGonder.PerformClick();
            }
        }

        /// <summary>Yanıt beklenirken yeni işlem başlatılmasını engeller.</summary>
        private void MesgulAyarla(bool mesgul)
        {
            pnlUst.Enabled = !mesgul;
            pnlAlt.Enabled = !mesgul;
            UseWaitCursor = mesgul;
            if (mesgul)
                lblDurum.Text = "Yanıt bekleniyor...";
        }

        private void MesajiEkranaYaz(ChatMesaji mesaj)
        {
            bool kullanici = mesaj.Gonderen == Gonderen.Kullanici;

            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionColor = kullanici ? Color.RoyalBlue : Color.SeaGreen;
            rtbSohbet.SelectionFont = new Font(rtbSohbet.Font, FontStyle.Bold);
            rtbSohbet.AppendText(kullanici ? "Siz: " : "Bot: ");

            rtbSohbet.SelectionColor = rtbSohbet.ForeColor;
            rtbSohbet.SelectionFont = rtbSohbet.Font;
            rtbSohbet.AppendText(mesaj.Metin + Environment.NewLine + Environment.NewLine);
            rtbSohbet.ScrollToCaret();
        }
    }
}
