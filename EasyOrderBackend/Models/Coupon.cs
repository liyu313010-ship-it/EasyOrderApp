using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EasyOrderBackend.Models
{
    public class Coupon
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal MinSpend { get; set; }

        public int ExpireDays { get; set; } // Validity in days from issuance

        public DateTime ExpireAt { get; set; } // Absolute expiration (optional override)

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<UserCoupon> UserCoupons { get; set; } = new List<UserCoupon>();
    }
}

