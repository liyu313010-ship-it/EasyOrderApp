using System.ComponentModel.DataAnnotations;

namespace EasyOrderBackend.Models
{
    public class TableQrCode
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string TableNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string QrContent { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}

