using Microsoft.EntityFrameworkCore;
using EasyOrderBackend.Data;
using EasyOrderBackend.Models;
using EasyOrderBackend.DTOs;

namespace EasyOrderBackend.Services
{
    public interface IMenuService
    {
        Task<ApiResponse<List<CategoryDto>>> GetAllCategoriesAsync();
        Task<ApiResponse<List<CategoryDto>>> GetAllCategoriesForAdminAsync();
        Task<ApiResponse<CategoryDto>> GetCategoryByIdAsync(int id);
        Task<ApiResponse<CategoryDto>> CreateCategoryAsync(CreateCategoryDto dto);
        Task<ApiResponse<CategoryDto>> UpdateCategoryAsync(int id, UpdateCategoryDto dto);
        Task<ApiResponse<bool>> DeleteCategoryAsync(int id);

        Task<ApiResponse<List<MenuItemDto>>> GetAllMenuItemsAsync();
        Task<ApiResponse<List<MenuItemDto>>> GetAllMenuItemsForAdminAsync();
        Task<ApiResponse<List<MenuItemDto>>> GetMenuItemsByCategoryAsync(int categoryId);
        Task<ApiResponse<MenuItemDto>> GetMenuItemByIdAsync(int id);
        Task<ApiResponse<MenuItemDto>> CreateMenuItemAsync(CreateMenuItemDto dto);
        Task<ApiResponse<MenuItemDto>> UpdateMenuItemAsync(int id, UpdateMenuItemDto dto);
        Task<ApiResponse<bool>> DeleteMenuItemAsync(int id);
    }

    public class MenuService : IMenuService
    {
        private readonly EasyOrderDbContext _context;

        public MenuService(EasyOrderDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<List<CategoryDto>>> GetAllCategoriesAsync()
        {
            var categories = await _context.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.SortOrder)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    Icon = c.Icon,
                    SortOrder = c.SortOrder,
                    IsActive = c.IsActive
                })
                .ToListAsync();

            return ApiResponseHelper.SuccessResponse(categories);
        }

        public async Task<ApiResponse<List<CategoryDto>>> GetAllCategoriesForAdminAsync()
        {
            var categories = await _context.Categories
                .OrderBy(c => c.SortOrder)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    Icon = c.Icon,
                    SortOrder = c.SortOrder,
                    IsActive = c.IsActive
                })
                .ToListAsync();

            return ApiResponseHelper.SuccessResponse(categories);
        }

        public async Task<ApiResponse<CategoryDto>> GetCategoryByIdAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return ApiResponseHelper.ErrorResponse<CategoryDto>("分类不存在");
            }

            var dto = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                Icon = category.Icon,
                SortOrder = category.SortOrder,
                IsActive = category.IsActive
            };

            return ApiResponseHelper.SuccessResponse(dto);
        }

        public async Task<ApiResponse<CategoryDto>> CreateCategoryAsync(CreateCategoryDto dto)
        {
            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description,
                Icon = dto.Icon,
                SortOrder = dto.SortOrder,
                IsActive = true
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            var result = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                Icon = category.Icon,
                SortOrder = category.SortOrder,
                IsActive = category.IsActive
            };

            return ApiResponseHelper.SuccessResponse(result, "分类创建成功");
        }

        public async Task<ApiResponse<CategoryDto>> UpdateCategoryAsync(int id, UpdateCategoryDto dto)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return ApiResponseHelper.ErrorResponse<CategoryDto>("分类不存在");
            }

            category.Name = dto.Name;
            category.Description = dto.Description;
            category.Icon = dto.Icon;
            category.SortOrder = dto.SortOrder;
            category.IsActive = dto.IsActive;
            category.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var result = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                Icon = category.Icon,
                SortOrder = category.SortOrder,
                IsActive = category.IsActive
            };

            return ApiResponseHelper.SuccessResponse(result, "分类更新成功");
        }

        public async Task<ApiResponse<bool>> DeleteCategoryAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return ApiResponseHelper.ErrorResponse<bool>("分类不存在");
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return ApiResponseHelper.SuccessResponse(true, "分类删除成功");
        }

        public async Task<ApiResponse<List<MenuItemDto>>> GetAllMenuItemsAsync()
        {
            var menuItems = await _context.MenuItems
                .Include(mi => mi.Category)
                .Where(mi => mi.IsAvailable)
                .OrderBy(mi => mi.CategoryId)
                .ThenBy(mi => mi.SortOrder)
                .Select(mi => new MenuItemDto
                {
                    Id = mi.Id,
                    Name = mi.Name,
                    Description = mi.Description,
                    ImageUrl = mi.ImageUrl,
                    Price = mi.Price,
                    CategoryId = mi.CategoryId,
                    CategoryName = mi.Category.Name,
                    IsAvailable = mi.IsAvailable,
                    IsRecommended = mi.IsRecommended,
                    IsSpicy = mi.IsSpicy,
                    SpiceOptions = mi.SpiceOptions,
                    SortOrder = mi.SortOrder
                })
                .ToListAsync();

            return ApiResponseHelper.SuccessResponse(menuItems);
        }

        public async Task<ApiResponse<List<MenuItemDto>>> GetAllMenuItemsForAdminAsync()
        {
            var menuItems = await _context.MenuItems
                .Include(mi => mi.Category)
                .OrderBy(mi => mi.CategoryId)
                .ThenBy(mi => mi.SortOrder)
                .Select(mi => new MenuItemDto
                {
                    Id = mi.Id,
                    Name = mi.Name,
                    Description = mi.Description,
                    ImageUrl = mi.ImageUrl,
                    Price = mi.Price,
                    CategoryId = mi.CategoryId,
                    CategoryName = mi.Category.Name,
                    IsAvailable = mi.IsAvailable,
                    IsRecommended = mi.IsRecommended,
                    IsSpicy = mi.IsSpicy,
                    SpiceOptions = mi.SpiceOptions,
                    SortOrder = mi.SortOrder
                })
                .ToListAsync();

            return ApiResponseHelper.SuccessResponse(menuItems);
        }

        public async Task<ApiResponse<List<MenuItemDto>>> GetMenuItemsByCategoryAsync(int categoryId)
        {
            var menuItems = await _context.MenuItems
                .Include(mi => mi.Category)
                .Where(mi => mi.CategoryId == categoryId && mi.IsAvailable)
                .OrderBy(mi => mi.SortOrder)
                .Select(mi => new MenuItemDto
                {
                    Id = mi.Id,
                    Name = mi.Name,
                    Description = mi.Description,
                    ImageUrl = mi.ImageUrl,
                    Price = mi.Price,
                    CategoryId = mi.CategoryId,
                    CategoryName = mi.Category.Name,
                    IsAvailable = mi.IsAvailable,
                    IsRecommended = mi.IsRecommended,
                    IsSpicy = mi.IsSpicy,
                    SpiceOptions = mi.SpiceOptions,
                    SortOrder = mi.SortOrder
                })
                .ToListAsync();

            return ApiResponseHelper.SuccessResponse(menuItems);
        }

        public async Task<ApiResponse<MenuItemDto>> GetMenuItemByIdAsync(int id)
        {
            var menuItem = await _context.MenuItems
                .Include(mi => mi.Category)
                .FirstOrDefaultAsync(mi => mi.Id == id);

            if (menuItem == null)
            {
                return ApiResponseHelper.ErrorResponse<MenuItemDto>("菜品不存在");
            }

            var dto = new MenuItemDto
            {
                Id = menuItem.Id,
                Name = menuItem.Name,
                Description = menuItem.Description,
                ImageUrl = menuItem.ImageUrl,
                Price = menuItem.Price,
                CategoryId = menuItem.CategoryId,
                CategoryName = menuItem.Category.Name,
                IsAvailable = menuItem.IsAvailable,
                IsRecommended = menuItem.IsRecommended,
                IsSpicy = menuItem.IsSpicy,
                SpiceOptions = menuItem.SpiceOptions,
                SortOrder = menuItem.SortOrder
            };

            return ApiResponseHelper.SuccessResponse(dto);
        }

        public async Task<ApiResponse<MenuItemDto>> CreateMenuItemAsync(CreateMenuItemDto dto)
        {
            var spiceOptions = (dto.SpiceOptions ?? string.Empty).Trim();
            var menuItem = new MenuItem
            {
                Name = dto.Name,
                Description = dto.Description,
                ImageUrl = dto.ImageUrl,
                Price = dto.Price,
                CategoryId = dto.CategoryId,
                IsAvailable = dto.IsAvailable,
                IsRecommended = dto.IsRecommended,
                IsSpicy = dto.IsSpicy || !string.IsNullOrWhiteSpace(spiceOptions),
                SpiceOptions = spiceOptions,
                SortOrder = dto.SortOrder
            };

            _context.MenuItems.Add(menuItem);
            await _context.SaveChangesAsync();

            var result = new MenuItemDto
            {
                Id = menuItem.Id,
                Name = menuItem.Name,
                Description = menuItem.Description,
                ImageUrl = menuItem.ImageUrl,
                Price = menuItem.Price,
                CategoryId = menuItem.CategoryId,
                CategoryName = _context.Categories.Find(menuItem.CategoryId)?.Name ?? "",
                IsAvailable = menuItem.IsAvailable,
                IsRecommended = menuItem.IsRecommended,
                IsSpicy = menuItem.IsSpicy,
                SpiceOptions = menuItem.SpiceOptions,
                SortOrder = menuItem.SortOrder
            };

            return ApiResponseHelper.SuccessResponse(result, "菜品创建成功");
        }

        public async Task<ApiResponse<MenuItemDto>> UpdateMenuItemAsync(int id, UpdateMenuItemDto dto)
        {
            var menuItem = await _context.MenuItems.FindAsync(id);
            if (menuItem == null)
            {
                return ApiResponseHelper.ErrorResponse<MenuItemDto>("菜品不存在");
            }

            var spiceOptions = (dto.SpiceOptions ?? string.Empty).Trim();
            menuItem.Name = dto.Name;
            menuItem.Description = dto.Description;
            menuItem.ImageUrl = dto.ImageUrl;
            menuItem.Price = dto.Price;
            menuItem.CategoryId = dto.CategoryId;
            menuItem.IsAvailable = dto.IsAvailable;
            menuItem.IsRecommended = dto.IsRecommended;
            menuItem.IsSpicy = dto.IsSpicy || !string.IsNullOrWhiteSpace(spiceOptions);
            menuItem.SpiceOptions = spiceOptions;
            menuItem.SortOrder = dto.SortOrder;
            menuItem.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var result = new MenuItemDto
            {
                Id = menuItem.Id,
                Name = menuItem.Name,
                Description = menuItem.Description,
                ImageUrl = menuItem.ImageUrl,
                Price = menuItem.Price,
                CategoryId = menuItem.CategoryId,
                CategoryName = _context.Categories.Find(menuItem.CategoryId)?.Name ?? "",
                IsAvailable = menuItem.IsAvailable,
                IsRecommended = menuItem.IsRecommended,
                IsSpicy = menuItem.IsSpicy,
                SpiceOptions = menuItem.SpiceOptions,
                SortOrder = menuItem.SortOrder
            };

            return ApiResponseHelper.SuccessResponse(result, "菜品更新成功");
        }

        public async Task<ApiResponse<bool>> DeleteMenuItemAsync(int id)
        {
            var menuItem = await _context.MenuItems.FindAsync(id);
            if (menuItem == null)
            {
                return ApiResponseHelper.ErrorResponse<bool>("菜品不存在");
            }

            _context.MenuItems.Remove(menuItem);
            await _context.SaveChangesAsync();

            return ApiResponseHelper.SuccessResponse(true, "菜品删除成功");
        }
    }
}
