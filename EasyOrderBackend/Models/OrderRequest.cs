using System.ComponentModel.DataAnnotations;

namespace EasyOrderBackend.Models;

public class OrderRequest
{
    public int Id { get; set; }
    public int UserId { get; set; }

    [Required]
    [MaxLength(64)]
    public string ClientRequestId { get; set; } = string.Empty;

    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
