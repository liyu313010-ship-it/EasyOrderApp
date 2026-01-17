using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EasyOrderBackend.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string PasswordHash { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        [MaxLength(100)]
        public string OpenId { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Role { get; set; } = "User";

        [MaxLength(500)]
        public string? AvatarUrl { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public ICollection<Order> Orders { get; set; } = new List<Order>();

        public ICollection<Address> Addresses { get; set; } = new List<Address>();

        public InvoiceProfile? InvoiceProfile { get; set; }

        public ICollection<Message> Messages { get; set; } = new List<Message>();

        public ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();

        public ICollection<UserCoupon> UserCoupons { get; set; } = new List<UserCoupon>();
    }
}
