using YMH219_Chatbot.Modeller;
using YMH219_Chatbot.Servisler;

namespace YMH219_Chatbot
{
    public partial class Form1 : Form
    {
        private static readonly HttpClient _httpClient = new() { Timeout = TimeSpan.FromSeconds(60) };

        private readonly ChatServisi _chatServisi;

        public Form1()
        {
            InitializeComponent();

            string apiAnahtari = AyarServisi.ApiAnahtariniOku();
            _chatServisi = new ChatServisi(_httpClient, apiAnahtari);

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

            MesgulAyarla(true);
            try
            {
                string yanit = await _chatServisi.MesajGonderAsync(metin);

                MesajiEkranaYaz(new ChatMesaji(Gonderen.Kullanici, metin));
                MesajiEkranaYaz(new ChatMesaji(Gonderen.Bot, yanit));
                txtMesaj.Clear();
                lblDurum.Text = "Hazır";
            }
            catch (ChatServisiException hata)
            {
                // Yazılan mesaj kutuda kalır; kullanıcı yeniden gönderebilir.
                lblDurum.Text = "Mesaj gönderilemedi.";
                MessageBox.Show(this, hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                MesgulAyarla(false);
                txtMesaj.Focus();
            }
        }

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
