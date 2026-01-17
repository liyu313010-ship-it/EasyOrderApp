using System.ComponentModel.DataAnnotations;

namespace EasyOrderBackend.Models
{
    public class ChatMessage
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        [MaxLength(10)]
        public string SenderRole { get; set; } = "User";

        [MaxLength(2000)]
        public string Content { get; set; } = string.Empty;

        public bool IsReadByUser { get; set; } = false;

        public bool IsReadByAdmin { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User? User { get; set; }
    }
}

