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
    public class AddressesController(IAddressService service) : ControllerBase
    {
        private readonly IAddressService _service = service;

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<AddressDto>>>> GetMine()
        {
            var userId = GetUserId();
            var result = await _service.GetMyAddressesAsync(userId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<AddressDto>>> Create([FromBody] CreateAddressDto dto)
        {
            var userId = GetUserId();
            var result = await _service.CreateAddressAsync(userId, dto);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<AddressDto>>> Update(int id, [FromBody] UpdateAddressDto dto)
        {
            var userId = GetUserId();
            var result = await _service.UpdateAddressAsync(userId, id, dto);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
        {
            var userId = GetUserId();
            var result = await _service.DeleteAddressAsync(userId, id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        [HttpPost("{id}/default")]
        public async Task<ActionResult<ApiResponse<bool>>> SetDefault(int id)
        {
            var userId = GetUserId();
            var result = await _service.SetDefaultAsync(userId, id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        private int GetUserId()
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(raw, out var id) ? id : 0;
        }
    }
}

