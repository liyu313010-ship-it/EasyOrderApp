using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EasyOrderBackend.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string OrderNumber { get; set; } = string.Empty;

        [Required]
        public int UserId { get; set; }

        public User User { get; set; } = null!;

        [MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalAmount { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal DiscountAmount { get; set; } = 0;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal FinalAmount { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Pending";

        [MaxLength(20)]
        public string OrderType { get; set; } = "DineIn"; // DineIn, Delivery

        [MaxLength(500)]
        public string Remark { get; set; } = string.Empty;

        [MaxLength(20)]
        public string TableNumber { get; set; } = string.Empty;

        public int PeopleCount { get; set; } = 1;

        public int? AppliedUserCouponId { get; set; }

        [MaxLength(200)]
        public string AppliedCouponTitle { get; set; } = string.Empty;

        [MaxLength(100)]
        public string AddressName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string AddressPhone { get; set; } = string.Empty;

        [MaxLength(500)]
        public string AddressDetail { get; set; } = string.Empty;

        [MaxLength(200)]
        public string InvoiceTitle { get; set; } = string.Empty;

        [MaxLength(100)]
        public string InvoiceTaxNo { get; set; } = string.Empty;

        [MaxLength(200)]
        public string InvoiceEmail { get; set; } = string.Empty;

        [MaxLength(50)]
        public string PaymentMethod { get; set; } = string.Empty;

        [MaxLength(64)]
        public string SettlementIdempotencyKey { get; set; } = string.Empty;

        public DateTime? PaidAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = [];

        public ICollection<OrderRequest> OrderRequests { get; set; } = [];
    }
}
