namespace EasyOrderBackend.DTOs
{
    public class OrderItemDto
    {
        public int Id { get; set; }
        public int MenuItemId { get; set; }
        public string MenuItemName { get; set; } = string.Empty;
        public string MenuItemImage { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Subtotal { get; set; }
        public string Remark { get; set; } = string.Empty;
        public string SpiceLevel { get; set; } = string.Empty;
    }

    public class OrderDto
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal FinalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public string OrderType { get; set; } = "DineIn";
        public string Remark { get; set; } = string.Empty;
        public string TableNumber { get; set; } = string.Empty;
        public int PeopleCount { get; set; } = 1;
        public string PaymentMethod { get; set; } = string.Empty;
        public DateTime? PaidAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<OrderItemDto> OrderItems { get; set; } = [];
        public string AppliedCouponTitle { get; set; } = string.Empty;
        public string InvoiceTitle { get; set; } = string.Empty;
        public string InvoiceTaxNo { get; set; } = string.Empty;
        public string InvoiceEmail { get; set; } = string.Empty;
    }

    public class CreateOrderDto
    {
        public string ClientRequestId { get; set; } = string.Empty;
        public List<CreateOrderItemDto> OrderItems { get; set; } = [];
        public string Remark { get; set; } = string.Empty;
        public string TableNumber { get; set; } = string.Empty;
        public int PeopleCount { get; set; } = 1;
        public string OrderType { get; set; } = "DineIn";
        public int? AddressId { get; set; }
    }

    public class CreateOrderItemDto
    {
        public int MenuItemId { get; set; }
        public int Quantity { get; set; }
        public string Remark { get; set; } = string.Empty;
        public string SpiceLevel { get; set; } = string.Empty;
    }

    public class UpdateOrderStatusDto
    {
        public string Status { get; set; } = string.Empty;
    }

    public class PaymentDto
    {
        public int OrderId { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string IdempotencyKey { get; set; } = string.Empty;
    }

    public class SettleOrderDto
    {
        public string IdempotencyKey { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public int? UserCouponId { get; set; }
        public int? AddressId { get; set; }
        public bool NeedInvoice { get; set; }
    }

    public class IssueInvoiceDto
    {
        public string Title { get; set; } = string.Empty;
        public string TaxNo { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool SaveToProfile { get; set; }
    }
}
