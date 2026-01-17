using Microsoft.EntityFrameworkCore;
using EasyOrderBackend.Data;
using EasyOrderBackend.DTOs;
using EasyOrderBackend.Models;

namespace EasyOrderBackend.Services
{
    public interface IMessageService
    {
        Task<ApiResponse<List<MessageDto>>> GetMyMessagesAsync(int userId);
        Task<ApiResponse<bool>> MarkReadAsync(int userId, int id);
        Task<ApiResponse<int>> GetUnreadCountAsync(int userId);
        Task<ApiResponse<bool>> SendSystemToUserAsync(SendSystemMessageDto dto);
    }

    public class MessageService(EasyOrderDbContext context) : IMessageService
    {
        private readonly EasyOrderDbContext _context = context;

        public async Task<ApiResponse<List<MessageDto>>> GetMyMessagesAsync(int userId)
        {
            if (!await _context.Messages.AnyAsync(m => m.UserId == userId && m.Category == "System"))
            {
                _context.Messages.Add(new Message
                {
                    UserId = userId,
                    Title = "欢迎使用易点餐",
                    Body = "祝你点餐愉快！",
                    Category = "System",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();
            }

            var list = await _context.Messages
                .Where(m => m.UserId == userId && m.Category == "System")
                .OrderByDescending(m => m.CreatedAt)
                .Select(m => new MessageDto
                {
                    Id = m.Id,
                    Title = m.Title,
                    Body = m.Body,
                    Time = m.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm"),
                    Read = m.IsRead
                })
                .ToListAsync();

            return ApiResponseHelper.SuccessResponse(list);
        }

        public async Task<ApiResponse<bool>> MarkReadAsync(int userId, int id)
        {
            var entity = await _context.Messages.FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId && m.Category == "System");
            if (entity == null)
            {
                return ApiResponseHelper.ErrorResponse<bool>("消息不存在");
            }

            if (!entity.IsRead)
            {
                entity.IsRead = true;
                await _context.SaveChangesAsync();
            }

            return ApiResponseHelper.SuccessResponse(true);
        }

        public async Task<ApiResponse<int>> GetUnreadCountAsync(int userId)
        {
            var count = await _context.Messages.CountAsync(m => m.UserId == userId && m.Category == "System" && !m.IsRead);
            return ApiResponseHelper.SuccessResponse(count);
        }

        public async Task<ApiResponse<bool>> SendSystemToUserAsync(SendSystemMessageDto dto)
        {
            if (dto.UserId <= 0) return ApiResponseHelper.ErrorResponse<bool>("请选择用户");

            var title = (dto.Title ?? string.Empty).Trim();
            var body = (dto.Body ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(body))
            {
                return ApiResponseHelper.ErrorResponse<bool>("标题与内容不能为空");
            }

            if (title.Length > 200) title = title[..200];
            if (body.Length > 2000) body = body[..2000];

            var exists = await _context.Users.AnyAsync(u => u.Id == dto.UserId);
            if (!exists) return ApiResponseHelper.ErrorResponse<bool>("用户不存在");

            _context.Messages.Add(new Message
            {
                UserId = dto.UserId,
                Title = title,
                Body = body,
                Category = "System",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            return ApiResponseHelper.SuccessResponse(true, "已发送");
        }
    }
}
