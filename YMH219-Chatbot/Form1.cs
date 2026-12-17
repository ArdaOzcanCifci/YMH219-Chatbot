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
        private readonly SohbetDeposu _depo = new(SohbetDeposu.VarsayilanKlasor);
        private readonly List<Sohbet> _sohbetler;

        /// <summary>Ekrandaki sohbet; ilk mesaj gönderilene kadar null kalır, böylece boş sohbet kaydedilmez.</summary>
        private Sohbet? _aktifSohbet;

        /// <summary>Liste kod ile doldurulurken seçim olayının sohbet açmasını engeller.</summary>
        private bool _listeGuncelleniyor;

        public Form1()
        {
            InitializeComponent();

            string apiAnahtari = AyarServisi.ApiAnahtariniOku();
            _chatServisi = new ChatServisi(_httpClient, apiAnahtari);

            cmbModel.Items.AddRange(ChatServisi.Modeller.ToArray());
            cmbModel.SelectedItem = _chatServisi.Model;
            txtRol.Text = VarsayilanRol;

            _sohbetler = _depo.TumunuYukle();
            ListeyiYenile();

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
                AktifSohbetiKaydet(metin);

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

        private void btnYeniSohbet_Click(object? sender, EventArgs e) => YeniSohbetBaslat();

        private void lstSohbetler_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_listeGuncelleniyor || lstSohbetler.SelectedItem is not Sohbet secilen || secilen == _aktifSohbet)
                return;

            SohbetiAc(secilen);
        }

        private void btnArsivle_Click(object? sender, EventArgs e)
        {
            Sohbet? sohbet = SeciliSohbet();
            if (sohbet is null)
                return;

            sohbet.Arsivlendi = !sohbet.Arsivlendi;
            if (!SohbetiDiskeYaz(sohbet))
            {
                sohbet.Arsivlendi = !sohbet.Arsivlendi; // kayıt başarısızsa değişikliği geri al
                return;
            }

            if (sohbet.Arsivlendi)
            {
                // Arşivlenen sohbet ana listeden kalkar; açıksa yeni sohbete geçilir.
                if (sohbet == _aktifSohbet)
                    YeniSohbetBaslat();
                ListeyiYenile();
                lblDurum.Text = $"\"{sohbet.Baslik}\" arşivlendi.";
            }
            else
            {
                // Arşivden çıkan sohbet açık kalır ve ana listede gösterilir.
                chkArsiv.Checked = false;
                lblDurum.Text = $"\"{sohbet.Baslik}\" arşivden çıkarıldı.";
            }
        }

        private void btnSil_Click(object? sender, EventArgs e)
        {
            Sohbet? sohbet = SeciliSohbet();
            if (sohbet is null)
                return;

            DialogResult onay = MessageBox.Show(this,
                $"\"{sohbet.Baslik}\" sohbeti kalıcı olarak silinecek. Emin misiniz?", "Sohbeti sil",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (onay != DialogResult.Yes)
                return;

            try
            {
                _depo.Sil(sohbet);
            }
            catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
            {
                HataGoster("Sohbet silinemedi: " + hata.Message);
                return;
            }

            _sohbetler.Remove(sohbet);
            if (sohbet == _aktifSohbet)
                YeniSohbetBaslat();
            ListeyiYenile();
            lblDurum.Text = "Sohbet silindi.";
        }

        private void tsmiYenidenAdlandir_Click(object? sender, EventArgs e)
        {
            Sohbet? sohbet = SeciliSohbet();
            if (sohbet is null)
                return;

            string yeniAd = Microsoft.VisualBasic.Interaction
                .InputBox("Sohbetin yeni adı:", "Yeniden adlandır", sohbet.Baslik).Trim();
            if (yeniAd.Length == 0 || yeniAd == sohbet.Baslik)
                return; // İptal edildi veya ad değişmedi

            string eskiAd = sohbet.Baslik;
            sohbet.Baslik = Sohbet.BaslikOlustur(yeniAd);
            if (!SohbetiDiskeYaz(sohbet))
            {
                sohbet.Baslik = eskiAd;
                return;
            }

            ListeyiYenile();
            lblDurum.Text = "Sohbet yeniden adlandırıldı.";
        }

        /// <summary>Sağ tıklanan sohbeti seçer; menü o sohbet için açılır.</summary>
        private void lstSohbetler_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right)
                return;

            int indeks = lstSohbetler.IndexFromPoint(e.Location);
            if (indeks != ListBox.NoMatches)
                lstSohbetler.SelectedIndex = indeks;
        }

        private void cmsSohbet_Opening(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            // Boş alana sağ tıklanırsa menü açılmaz.
            e.Cancel = lstSohbetler.SelectedItem is null;
        }

        private void chkArsiv_CheckedChanged(object? sender, EventArgs e) => ListeyiYenile();

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            _chatServisi.GecmisiTemizle();
            rtbSohbet.Clear();
            if (_aktifSohbet is not null)
            {
                _aktifSohbet.Mesajlar.Clear();
                _aktifSohbet.GuncellenmeTarihi = DateTime.Now;
                SohbetiDiskeYaz(_aktifSohbet);
            }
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
                lblDurum.Text = "Sohbet dışa aktarıldı.";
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
                string? ilkMesaj = gecmis.FirstOrDefault(m => m.Gonderen == Gonderen.Kullanici)?.Metin;

                // İçe aktarılan dosya listede yeni bir sohbet olarak açılır.
                var sohbet = new Sohbet
                {
                    Baslik = Sohbet.BaslikOlustur(ilkMesaj ?? Path.GetFileNameWithoutExtension(pencere.FileName)),
                    Mesajlar = gecmis
                };
                if (!SohbetiDiskeYaz(sohbet))
                    return;

                _sohbetler.Add(sohbet);
                chkArsiv.Checked = false;
                SohbetiAc(sohbet);
                ListeyiYenile();
                lblDurum.Text = "Sohbet içe aktarıldı.";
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

        /// <summary>Başarılı bir mesajdan sonra sohbeti oluşturur veya günceller ve diske yazar.</summary>
        private void AktifSohbetiKaydet(string gonderilenMesaj)
        {
            if (_aktifSohbet is null)
            {
                _aktifSohbet = new Sohbet { Baslik = Sohbet.BaslikOlustur(gonderilenMesaj) };
                _sohbetler.Add(_aktifSohbet);
            }

            _aktifSohbet.Mesajlar = _chatServisi.Gecmis.ToList();
            _aktifSohbet.GuncellenmeTarihi = DateTime.Now;
            SohbetiDiskeYaz(_aktifSohbet);
            ListeyiYenile(); // yeni sohbet listenin en üstüne çıkar ve seçili görünür
        }

        private bool SohbetiDiskeYaz(Sohbet sohbet)
        {
            try
            {
                _depo.Kaydet(sohbet);
                return true;
            }
            catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
            {
                HataGoster("Sohbet diske kaydedilemedi: " + hata.Message);
                return false;
            }
        }

        private void SohbetiAc(Sohbet sohbet)
        {
            _aktifSohbet = sohbet;
            _chatServisi.GecmisiDegistir(sohbet.Mesajlar);

            rtbSohbet.Clear();
            foreach (ChatMesaji mesaj in sohbet.Mesajlar)
                MesajiEkranaYaz(mesaj);

            lblDurum.Text = $"\"{sohbet.Baslik}\" açıldı.";
            txtMesaj.Focus();
        }

        private void YeniSohbetBaslat()
        {
            _aktifSohbet = null;
            _chatServisi.GecmisiTemizle();
            rtbSohbet.Clear();

            _listeGuncelleniyor = true;
            lstSohbetler.ClearSelected();
            _listeGuncelleniyor = false;

            lblDurum.Text = "Yeni sohbet. İlk mesajınızı yazın.";
            txtMesaj.Focus();
        }

        /// <summary>Listeyi seçili görünüme (normal/arşiv) göre en yeni sohbet üstte olacak şekilde doldurur.</summary>
        private void ListeyiYenile()
        {
            _listeGuncelleniyor = true;
            lstSohbetler.BeginUpdate();
            lstSohbetler.Items.Clear();

            foreach (Sohbet sohbet in _sohbetler
                         .Where(s => s.Arsivlendi == chkArsiv.Checked)
                         .OrderByDescending(s => s.GuncellenmeTarihi))
            {
                lstSohbetler.Items.Add(sohbet);
            }

            lstSohbetler.SelectedIndex = _aktifSohbet is null ? -1 : lstSohbetler.Items.IndexOf(_aktifSohbet);
            lstSohbetler.EndUpdate();
            _listeGuncelleniyor = false;

            // Arşiv görünümünde aynı düğme sohbeti arşivden çıkarır.
            btnArsivle.Text = chkArsiv.Checked ? "Arşivden çıkar" : "Arşivle";
            tsmiArsivle.Text = btnArsivle.Text;
        }

        private Sohbet? SeciliSohbet()
        {
            if (lstSohbetler.SelectedItem is Sohbet sohbet)
                return sohbet;

            lblDurum.Text = "Önce soldaki listeden bir sohbet seçin.";
            return null;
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
            pnlSol.Enabled = !mesgul;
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
