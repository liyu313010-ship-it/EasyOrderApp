using System.ComponentModel.DataAnnotations;

namespace EasyOrderBackend.DTOs
{
    public class InvoiceProfileDto
    {
        public string Title { get; set; } = string.Empty;
        public string TaxNo { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public class UpsertInvoiceProfileDto
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(100)]
        public string TaxNo { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Email { get; set; } = string.Empty;
    }
}

