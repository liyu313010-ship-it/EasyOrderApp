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
    public class InvoiceController(IInvoiceService service) : ControllerBase
    {
        private readonly IInvoiceService _service = service;

        [HttpGet]
        public async Task<ActionResult<ApiResponse<InvoiceProfileDto>>> GetMine()
        {
            var userId = GetUserId();
            var result = await _service.GetMyInvoiceProfileAsync(userId);
            return Ok(result);
        }

        [HttpPut]
        public async Task<ActionResult<ApiResponse<InvoiceProfileDto>>> Upsert([FromBody] UpsertInvoiceProfileDto dto)
        {
            var userId = GetUserId();
            var result = await _service.UpsertMyInvoiceProfileAsync(userId, dto);
            return Ok(result);
        }

        private int GetUserId()
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(raw, out var id) ? id : 0;
        }
    }
}

