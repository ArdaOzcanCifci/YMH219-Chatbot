namespace YMH219_Chatbot.Servisler
{
    /// <summary>Mesajı doğrudan kullanıcıya gösterilebilecek sohbet hatası.</summary>
    public class ChatServisiException : Exception
    {
        /// <summary>Hata yalnızca denenen modelden kaynaklanıyorsa true olur; başka bir model denenebilir.</summary>
        public bool BaskaModelDenenebilir { get; init; }

        public ChatServisiException(string mesaj, Exception? icHata = null)
            : base(mesaj, icHata)
        {
        }
    }
}
