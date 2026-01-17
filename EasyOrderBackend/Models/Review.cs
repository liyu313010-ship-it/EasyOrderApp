using System.ComponentModel.DataAnnotations;

namespace EasyOrderBackend.Models
{
    public class Review
    {
        public int Id { get; set; }
        
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        [MaxLength(50)]
        public string Username { get; set; } = string.Empty;
        
        public int MenuItemId { get; set; }
        public MenuItem MenuItem { get; set; } = null!;
        
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;
        
        [Range(1, 5)]
        public int Rating { get; set; }
        
        public string? Comment { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
