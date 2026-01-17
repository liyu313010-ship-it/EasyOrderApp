using Microsoft.EntityFrameworkCore;
using EasyOrderBackend.Data;
using EasyOrderBackend.Models;
using EasyOrderBackend.DTOs;

namespace EasyOrderBackend.Services
{
    public interface IReviewService
    {
        Task<ApiResponse<ReviewDto>> CreateReviewAsync(int userId, CreateReviewDto dto);
        Task<ApiResponse<List<ReviewDto>>> GetReviewsByMenuItemIdAsync(int menuItemId);
        Task<ApiResponse<List<ReviewDto>>> GetAllReviewsAsync();
        Task<ApiResponse<bool>> DeleteReviewAsync(int id);
    }

    public class ReviewService(EasyOrderDbContext context) : IReviewService
    {
        private readonly EasyOrderDbContext _context = context;

        public async Task<ApiResponse<ReviewDto>> CreateReviewAsync(int userId, CreateReviewDto dto)
        {
            // Verify Order exists and belongs to user and is paid
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == dto.OrderId && o.UserId == userId);

            if (order == null)
            {
                return ApiResponseHelper.ErrorResponse<ReviewDto>("订单不存在");
            }

            if (order.Status != "Paid")
            {
                return ApiResponseHelper.ErrorResponse<ReviewDto>("只能评价已完成的订单");
            }

            // Verify MenuItem is in the order
            if (!order.OrderItems.Any(oi => oi.MenuItemId == dto.MenuItemId))
            {
                return ApiResponseHelper.ErrorResponse<ReviewDto>("该订单不包含此商品");
            }

            // Check if already reviewed
            var existingReview = await _context.Reviews
                .FirstOrDefaultAsync(r => r.OrderId == dto.OrderId && r.MenuItemId == dto.MenuItemId && r.UserId == userId);

            if (existingReview != null)
            {
                return ApiResponseHelper.ErrorResponse<ReviewDto>("您已经评价过该商品");
            }

            var username = await _context.Users
                .Where(u => u.Id == userId)
                .Select(u => u.Username)
                .FirstOrDefaultAsync() ?? string.Empty;

            var review = new Review
            {
                UserId = userId,
                Username = username,
                MenuItemId = dto.MenuItemId,
                OrderId = dto.OrderId,
                Rating = dto.Rating,
                Comment = dto.Comment,
                CreatedAt = DateTime.UtcNow
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            // Load related data for DTO
            var createdReview = await _context.Reviews
                .Include(r => r.User)
                .Include(r => r.MenuItem)
                .FirstOrDefaultAsync(r => r.Id == review.Id);

            var result = new ReviewDto
            {
                Id = createdReview!.Id,
                UserId = createdReview.UserId,
                Username = string.IsNullOrWhiteSpace(createdReview.Username) ? createdReview.User.Username : createdReview.Username,
                MenuItemId = createdReview.MenuItemId,
                MenuItemName = createdReview.MenuItem.Name,
                Rating = createdReview.Rating,
                Comment = createdReview.Comment,
                CreatedAt = createdReview.CreatedAt
            };

            return ApiResponseHelper.SuccessResponse(result, "评价提交成功");
        }

        public async Task<ApiResponse<List<ReviewDto>>> GetReviewsByMenuItemIdAsync(int menuItemId)
        {
            var reviews = await _context.Reviews
                .Include(r => r.User)
                .Include(r => r.MenuItem)
                .Where(r => r.MenuItemId == menuItemId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new ReviewDto
                {
                    Id = r.Id,
                    UserId = r.UserId,
                    Username = string.IsNullOrWhiteSpace(r.Username) ? r.User.Username : r.Username,
                    MenuItemId = r.MenuItemId,
                    MenuItemName = r.MenuItem.Name,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();

            return ApiResponseHelper.SuccessResponse(reviews);
        }

        public async Task<ApiResponse<List<ReviewDto>>> GetAllReviewsAsync()
        {
            var reviews = await _context.Reviews
                .Include(r => r.User)
                .Include(r => r.MenuItem)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new ReviewDto
                {
                    Id = r.Id,
                    UserId = r.UserId,
                    Username = string.IsNullOrWhiteSpace(r.Username) ? r.User.Username : r.Username,
                    MenuItemId = r.MenuItemId,
                    MenuItemName = r.MenuItem.Name,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();

            return ApiResponseHelper.SuccessResponse(reviews);
        }

        public async Task<ApiResponse<bool>> DeleteReviewAsync(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null)
            {
                return ApiResponseHelper.ErrorResponse<bool>("评价不存在");
            }

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();

            return ApiResponseHelper.SuccessResponse(true, "评价删除成功");
        }
    }
}
