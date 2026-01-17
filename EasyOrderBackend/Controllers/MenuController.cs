using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EasyOrderBackend.DTOs;
using EasyOrderBackend.Services;

namespace EasyOrderBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MenuController : ControllerBase
    {
        private readonly IMenuService _menuService;

        public MenuController(IMenuService menuService)
        {
            _menuService = menuService;
        }

        [HttpGet("categories")]
        public async Task<ActionResult<ApiResponse<List<CategoryDto>>>> GetAllCategories()
        {
            var result = await _menuService.GetAllCategoriesAsync();
            return Ok(result);
        }

        [HttpGet("categories/all")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<List<CategoryDto>>>> GetAllCategoriesForAdmin()
        {
            var result = await _menuService.GetAllCategoriesForAdminAsync();
            return Ok(result);
        }

        [HttpGet("categories/{id}")]
        public async Task<ActionResult<ApiResponse<CategoryDto>>> GetCategoryById(int id)
        {
            var result = await _menuService.GetCategoryByIdAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        [HttpPost("categories")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<CategoryDto>>> CreateCategory([FromBody] CreateCategoryDto dto)
        {
            var result = await _menuService.CreateCategoryAsync(dto);
            return Ok(result);
        }

        [HttpPut("categories/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<CategoryDto>>> UpdateCategory(int id, [FromBody] UpdateCategoryDto dto)
        {
            var result = await _menuService.UpdateCategoryAsync(id, dto);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        [HttpDelete("categories/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteCategory(int id)
        {
            var result = await _menuService.DeleteCategoryAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        [HttpGet("items")]
        public async Task<ActionResult<ApiResponse<List<MenuItemDto>>>> GetAllMenuItems()
        {
            var result = await _menuService.GetAllMenuItemsAsync();
            return Ok(result);
        }

        [HttpGet("items/all")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<List<MenuItemDto>>>> GetAllMenuItemsForAdmin()
        {
            var result = await _menuService.GetAllMenuItemsForAdminAsync();
            return Ok(result);
        }

        [HttpGet("items/category/{categoryId}")]
        public async Task<ActionResult<ApiResponse<List<MenuItemDto>>>> GetMenuItemsByCategory(int categoryId)
        {
            var result = await _menuService.GetMenuItemsByCategoryAsync(categoryId);
            return Ok(result);
        }

        [HttpGet("items/{id}")]
        public async Task<ActionResult<ApiResponse<MenuItemDto>>> GetMenuItemById(int id)
        {
            var result = await _menuService.GetMenuItemByIdAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        [HttpPost("items")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<MenuItemDto>>> CreateMenuItem([FromBody] CreateMenuItemDto dto)
        {
            var result = await _menuService.CreateMenuItemAsync(dto);
            return Ok(result);
        }

        [HttpPut("items/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<MenuItemDto>>> UpdateMenuItem(int id, [FromBody] UpdateMenuItemDto dto)
        {
            var result = await _menuService.UpdateMenuItemAsync(id, dto);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        [HttpDelete("items/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteMenuItem(int id)
        {
            var result = await _menuService.DeleteMenuItemAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }
    }
}
