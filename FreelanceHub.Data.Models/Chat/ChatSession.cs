namespace FreelanceHub.Data.Models.Chat
{
    public class ChatSession
    {
        public int Id { get; set; }
        public string FreelancerId { get; set; } = null!;
        public string ClientId { get; set; } = null!;
        public ChatStatus Status { get; set; }
    }
}
