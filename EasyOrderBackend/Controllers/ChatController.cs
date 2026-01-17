using EasyOrderBackend.DTOs;
using EasyOrderBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EasyOrderBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ChatController(IChatService service) : ControllerBase
    {
        private readonly IChatService _service = service;

        [HttpGet("me")]
        public async Task<ActionResult<ApiResponse<List<ChatMessageDto>>>> GetMine()
        {
            var userId = GetUserId();
            var result = await _service.GetMyChatAsync(userId);
            return Ok(result);
        }

        [HttpPost("me")]
        public async Task<ActionResult<ApiResponse<ChatMessageDto>>> SendMine([FromBody] SendChatMessageDto dto)
        {
            var userId = GetUserId();
            var result = await _service.SendFromUserAsync(userId, dto);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("me/unread-count")]
        public async Task<ActionResult<ApiResponse<int>>> GetMyUnreadCount()
        {
            var userId = GetUserId();
            var result = await _service.GetUnreadForUserAsync(userId);
            return Ok(result);
        }

        [HttpGet("admin/conversations")]
        public async Task<ActionResult<ApiResponse<List<ChatConversationDto>>>> GetConversations()
        {
            if (!User.IsInRole("Admin")) return Forbid();
            var result = await _service.GetConversationsForAdminAsync();
            return Ok(result);
        }

        [HttpGet("admin/users/{userId}")]
        public async Task<ActionResult<ApiResponse<List<ChatMessageDto>>>> GetChatForUser(int userId)
        {
            if (!User.IsInRole("Admin")) return Forbid();
            var result = await _service.GetChatForAdminAsync(userId);
            return Ok(result);
        }

        [HttpPost("admin/users/{userId}")]
        public async Task<ActionResult<ApiResponse<ChatMessageDto>>> SendToUser(int userId, [FromBody] SendChatMessageDto dto)
        {
            if (!User.IsInRole("Admin")) return Forbid();
            var result = await _service.SendFromAdminAsync(userId, dto);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        private int GetUserId()
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(raw, out var id) ? id : 0;
        }
    }
}
