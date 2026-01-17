namespace EasyOrderBackend.DTOs
{
    public class SalesStatDto
    {
        public string Date { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public int OrderCount { get; set; }
    }
}
