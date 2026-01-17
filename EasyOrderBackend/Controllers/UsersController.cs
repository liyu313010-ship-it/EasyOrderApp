using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EasyOrderBackend.DTOs;
using EasyOrderBackend.Services;

namespace EasyOrderBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController(IUserService service) : ControllerBase
    {
        private readonly IUserService _service = service;

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<UserDto>>>> GetAll()
        {
            if (!User.IsInRole("Admin")) return Forbid();
            var result = await _service.GetAllUsersAsync();
            return Ok(result);
        }

        [HttpGet("profile")]
        public async Task<ActionResult<ApiResponse<UserDto>>> GetProfile()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var result = await _service.GetUserByIdAsync(userId);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }

        [HttpPut("{id}/status")]
        public async Task<ActionResult<ApiResponse<bool>>> UpdateStatus(int id, [FromBody] UpdateUserStatusDto dto)
        {
            if (!User.IsInRole("Admin")) return Forbid();
            var result = await _service.UpdateUserStatusAsync(id, dto.IsActive);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }

        [HttpPost("{id}/reset-password")]
        public async Task<ActionResult<ApiResponse<bool>>> ResetPassword(int id)
        {
            if (!User.IsInRole("Admin")) return Forbid();
            var result = await _service.ResetPasswordToDefaultAsync(id);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpPut("profile")]
        public async Task<ActionResult<ApiResponse<UserDto>>> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var result = await _service.UpdateProfileAsync(userId, dto);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }
    }
}
