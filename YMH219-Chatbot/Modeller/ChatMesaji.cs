namespace YMH219_Chatbot.Modeller
{
    /// <summary>Mesajı kimin yazdığını belirtir.</summary>
    public enum Gonderen
    {
        Kullanici,
        Bot
    }

    /// <summary>Konuşma geçmişindeki tek bir mesajı temsil eder.</summary>
    public class ChatMesaji
    {
        public Gonderen Gonderen { get; }
        public string Metin { get; }

        public ChatMesaji(Gonderen gonderen, string metin)
        {
            Gonderen = gonderen;
            Metin = metin;
        }
    }
}
