namespace EasyOrderBackend.DTOs
{
    public class TableQrCodeDto
    {
        public int Id { get; set; }
        public string TableNumber { get; set; } = string.Empty;
        public string QrContent { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
    }
}

