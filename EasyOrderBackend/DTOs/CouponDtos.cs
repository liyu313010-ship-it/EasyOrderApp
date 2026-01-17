namespace EasyOrderBackend.DTOs
{
    public class UserCouponDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal MinSpend { get; set; }
        public string ExpireAt { get; set; } = string.Empty;
        public bool Used { get; set; }
    }

    public class CouponDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal MinSpend { get; set; }
        public int ExpireDays { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateCouponDto
    {
        public string Title { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal MinSpend { get; set; }
        public int ExpireDays { get; set; }
    }
}
