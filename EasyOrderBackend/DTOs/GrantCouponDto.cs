using System.ComponentModel.DataAnnotations;

namespace EasyOrderBackend.DTOs
{
    public class GrantCouponDto
    {
        [Required]
        public int UserId { get; set; }
    }
}

