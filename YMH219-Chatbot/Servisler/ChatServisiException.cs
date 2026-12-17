namespace YMH219_Chatbot.Servisler
{
    /// <summary>Mesajı doğrudan kullanıcıya gösterilebilecek sohbet hatası.</summary>
    public class ChatServisiException : Exception
    {
        public ChatServisiException(string mesaj, Exception? icHata = null)
            : base(mesaj, icHata)
        {
        }
    }
}
