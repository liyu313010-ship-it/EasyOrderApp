namespace EasyOrderBackend.DTOs
{
    public class ChatMessageDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string SenderRole { get; set; } = "User";
        public string Content { get; set; } = string.Empty;
        public bool ReadByUser { get; set; }
        public bool ReadByAdmin { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class SendChatMessageDto
    {
        public string Content { get; set; } = string.Empty;
    }

    public class ChatConversationDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
        public string LastContent { get; set; } = string.Empty;
        public DateTime LastAt { get; set; }
        public int UnreadForAdmin { get; set; }
    }
}
