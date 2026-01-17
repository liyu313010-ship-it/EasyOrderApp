using EasyOrderBackend.Data;
using EasyOrderBackend.DTOs;
using EasyOrderBackend.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EasyOrderBackend.Services
{
    public interface IChatService
    {
        Task<ApiResponse<List<ChatMessageDto>>> GetMyChatAsync(int userId);
        Task<ApiResponse<ChatMessageDto>> SendFromUserAsync(int userId, SendChatMessageDto dto);
        Task<ApiResponse<int>> GetUnreadForUserAsync(int userId);

        Task<ApiResponse<List<ChatConversationDto>>> GetConversationsForAdminAsync();
        Task<ApiResponse<List<ChatMessageDto>>> GetChatForAdminAsync(int userId);
        Task<ApiResponse<ChatMessageDto>> SendFromAdminAsync(int userId, SendChatMessageDto dto);
    }

    public class ChatService(EasyOrderDbContext context) : IChatService
    {
        private readonly EasyOrderDbContext _context = context;
        private static readonly Expression<Func<ChatMessage, ChatMessageDto>> MapToDtoExpr = m => new ChatMessageDto
        {
            Id = m.Id,
            UserId = m.UserId,
            SenderRole = m.SenderRole,
            Content = m.Content,
            ReadByUser = m.IsReadByUser,
            ReadByAdmin = m.IsReadByAdmin,
            CreatedAt = m.CreatedAt
        };

        public async Task<ApiResponse<List<ChatMessageDto>>> GetMyChatAsync(int userId)
        {
            var list = await _context.ChatMessages
                .Where(m => m.UserId == userId)
                .OrderBy(m => m.CreatedAt)
                .Select(MapToDtoExpr)
                .ToListAsync();

            await MarkReadByUserAsync(userId);

            return ApiResponseHelper.SuccessResponse(list);
        }

        public async Task<ApiResponse<ChatMessageDto>> SendFromUserAsync(int userId, SendChatMessageDto dto)
        {
            var content = (dto.Content ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(content))
            {
                return ApiResponseHelper.ErrorResponse<ChatMessageDto>("消息不能为空");
            }

            if (content.Length > 2000)
            {
                content = content[..2000];
            }

            var msg = new ChatMessage
            {
                UserId = userId,
                SenderRole = "User",
                Content = content,
                IsReadByUser = true,
                IsReadByAdmin = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.ChatMessages.Add(msg);
            await _context.SaveChangesAsync();

            return ApiResponseHelper.SuccessResponse(MapToDto(msg));
        }

        public async Task<ApiResponse<int>> GetUnreadForUserAsync(int userId)
        {
            var count = await _context.ChatMessages.CountAsync(m => m.UserId == userId && m.SenderRole == "Admin" && !m.IsReadByUser);
            return ApiResponseHelper.SuccessResponse(count);
        }

        public async Task<ApiResponse<List<ChatConversationDto>>> GetConversationsForAdminAsync()
        {
            var msgs = await _context.ChatMessages
                .OrderByDescending(m => m.CreatedAt)
                .Select(m => new
                {
                    m.UserId,
                    m.SenderRole,
                    m.Content,
                    m.CreatedAt,
                    m.IsReadByAdmin
                })
                .ToListAsync();

            if (msgs.Count == 0)
            {
                return ApiResponseHelper.SuccessResponse(new List<ChatConversationDto>());
            }

            var grouped = msgs.GroupBy(m => m.UserId).ToList();
            var userIds = grouped.Select(g => g.Key).ToList();

            var users = await _context.Users
                .Select(u => new { u.Id, u.Username, u.AvatarUrl })
                .ToListAsync();

            var list = grouped
                .Select(g =>
                {
                    var last = g.First();
                    var unread = g.Count(x => x.SenderRole == "User" && !x.IsReadByAdmin);
                    var u = users.FirstOrDefault(x => x.Id == g.Key);
                    return new ChatConversationDto
                    {
                        UserId = g.Key,
                        Username = u?.Username ?? string.Empty,
                        AvatarUrl = u?.AvatarUrl,
                        LastContent = last.Content,
                        LastAt = last.CreatedAt,
                        UnreadForAdmin = unread
                    };
                })
                .OrderByDescending(x => x.LastAt)
                .ToList();

            return ApiResponseHelper.SuccessResponse(list);
        }

        public async Task<ApiResponse<List<ChatMessageDto>>> GetChatForAdminAsync(int userId)
        {
            var list = await _context.ChatMessages
                .Where(m => m.UserId == userId)
                .OrderBy(m => m.CreatedAt)
                .Select(MapToDtoExpr)
                .ToListAsync();

            await MarkReadByAdminAsync(userId);

            return ApiResponseHelper.SuccessResponse(list);
        }

        public async Task<ApiResponse<ChatMessageDto>> SendFromAdminAsync(int userId, SendChatMessageDto dto)
        {
            var content = (dto.Content ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(content))
            {
                return ApiResponseHelper.ErrorResponse<ChatMessageDto>("消息不能为空");
            }

            if (content.Length > 2000)
            {
                content = content[..2000];
            }

            var userExists = await _context.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
            {
                return ApiResponseHelper.ErrorResponse<ChatMessageDto>("用户不存在");
            }

            var msg = new ChatMessage
            {
                UserId = userId,
                SenderRole = "Admin",
                Content = content,
                IsReadByAdmin = true,
                IsReadByUser = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.ChatMessages.Add(msg);
            await _context.SaveChangesAsync();

            return ApiResponseHelper.SuccessResponse(MapToDto(msg));
        }

        private static ChatMessageDto MapToDto(ChatMessage m) => MapToDtoExpr.Compile()(m);

        private async Task MarkReadByUserAsync(int userId)
        {
            var unread = await _context.ChatMessages
                .Where(m => m.UserId == userId && m.SenderRole == "Admin" && !m.IsReadByUser)
                .ToListAsync();

            if (unread.Count == 0) return;

            foreach (var m in unread)
            {
                m.IsReadByUser = true;
            }

            await _context.SaveChangesAsync();
        }

        private async Task MarkReadByAdminAsync(int userId)
        {
            var unread = await _context.ChatMessages
                .Where(m => m.UserId == userId && m.SenderRole == "User" && !m.IsReadByAdmin)
                .ToListAsync();

            if (unread.Count == 0) return;

            foreach (var m in unread)
            {
                m.IsReadByAdmin = true;
            }

            await _context.SaveChangesAsync();
        }

    }
}
