using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using EasyOrderBackend.DTOs;
using EasyOrderBackend.Services;

namespace EasyOrderBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MessagesController(IMessageService service) : ControllerBase
    {
        private readonly IMessageService _service = service;

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<MessageDto>>>> GetMine()
        {
            var userId = GetUserId();
            var result = await _service.GetMyMessagesAsync(userId);
            return Ok(result);
        }

        [HttpPost("{id}/read")]
        public async Task<ActionResult<ApiResponse<bool>>> MarkRead(int id)
        {
            var userId = GetUserId();
            var result = await _service.MarkReadAsync(userId, id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        [HttpGet("unread-count")]
        public async Task<ActionResult<ApiResponse<int>>> GetUnreadCount()
        {
            var userId = GetUserId();
            var result = await _service.GetUnreadCountAsync(userId);
            return Ok(result);
        }

        [HttpPost("admin/send")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> AdminSend([FromBody] SendSystemMessageDto dto)
        {
            var result = await _service.SendSystemToUserAsync(dto);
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
