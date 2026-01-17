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
    public class CouponsController(ICouponService service) : ControllerBase
    {
        private readonly ICouponService _service = service;

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<UserCouponDto>>>> GetMine()
        {
            var userId = GetUserId();
            var result = await _service.GetMyCouponsAsync(userId);
            return Ok(result);
        }

        [HttpPost("{id}/use")]
        public async Task<ActionResult<ApiResponse<bool>>> Use(int id)
        {
            var userId = GetUserId();
            var result = await _service.UseCouponAsync(userId, id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        [HttpGet("admin")]
        public async Task<ActionResult<ApiResponse<List<CouponDto>>>> GetAllForAdmin()
        {
            if (!User.IsInRole("Admin")) return Forbid();
            var result = await _service.GetAllCouponsAsync();
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<CouponDto>>> Create([FromBody] CreateCouponDto dto)
        {
            if (!User.IsInRole("Admin")) return Forbid();
            var result = await _service.CreateCouponAsync(dto);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
        {
            if (!User.IsInRole("Admin")) return Forbid();
            var result = await _service.DeleteCouponAsync(id);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("{id}/distribute")]
        public async Task<ActionResult<ApiResponse<bool>>> Distribute(int id)
        {
            if (!User.IsInRole("Admin")) return Forbid();
            var result = await _service.DistributeCouponAsync(id);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("{id}/grant")]
        public async Task<ActionResult<ApiResponse<bool>>> GrantToUser(int id, [FromBody] GrantCouponDto dto)
        {
            if (!User.IsInRole("Admin")) return Forbid();
            var result = await _service.GrantCouponToUserAsync(id, dto.UserId);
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
