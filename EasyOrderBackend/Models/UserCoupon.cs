using System.ComponentModel.DataAnnotations;

namespace EasyOrderBackend.Models
{
    public class UserCoupon
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        public int CouponId { get; set; }

        public bool IsUsed { get; set; }

        public DateTime? UsedAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User? User { get; set; }

        public Coupon? Coupon { get; set; }
    }
}

