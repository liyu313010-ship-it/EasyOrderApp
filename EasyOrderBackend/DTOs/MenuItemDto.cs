namespace EasyOrderBackend.DTOs
{
    public class MenuItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
        public bool IsRecommended { get; set; }
        public bool IsSpicy { get; set; }
        public string SpiceOptions { get; set; } = string.Empty;
        public int SortOrder { get; set; }
    }

    public class CreateMenuItemDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public bool IsAvailable { get; set; } = true;
        public bool IsRecommended { get; set; } = false;
        public bool IsSpicy { get; set; } = false;
        public string SpiceOptions { get; set; } = string.Empty;
        public int SortOrder { get; set; }
    }

    public class UpdateMenuItemDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public bool IsAvailable { get; set; }
        public bool IsRecommended { get; set; }
        public bool IsSpicy { get; set; }
        public string SpiceOptions { get; set; } = string.Empty;
        public int SortOrder { get; set; }
    }
}
