using System.ComponentModel.DataAnnotations;

namespace EasyOrderBackend.DTOs
{
    public class SendSystemMessageDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string Body { get; set; } = string.Empty;
    }
}

