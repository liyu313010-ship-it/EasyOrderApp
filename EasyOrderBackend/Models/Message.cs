using System.ComponentModel.DataAnnotations;

namespace EasyOrderBackend.Models
{
    public class Message
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string Body { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Category { get; set; } = "System";

        public int? PeerUserId { get; set; }

        [MaxLength(10)]
        public string SenderRole { get; set; } = string.Empty;

        public bool IsRead { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User? User { get; set; }
    }
}
