using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EasyOrderBackend.Data;
using EasyOrderBackend.DTOs;
using Microsoft.AspNetCore.Authorization;
using EasyOrderBackend.Models;

namespace EasyOrderBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TablesController(EasyOrderDbContext context) : ControllerBase
    {
        private readonly EasyOrderDbContext _context = context;

        [HttpGet("status")]
        public async Task<ActionResult<ApiResponse<List<TableStatusDto>>>> GetStatus([FromQuery] int count = 30, [FromQuery] int occupiedTimeoutMinutes = 360)
        {
            if (count <= 0) count = 30;
            if (occupiedTimeoutMinutes <= 0) occupiedTimeoutMinutes = 360;

            var since = DateTime.UtcNow.AddMinutes(-occupiedTimeoutMinutes);

            var active = await _context.Orders
                .Where(o => !string.IsNullOrEmpty(o.TableNumber) && o.CreatedAt >= since && (o.Status == "Pending" || o.Status == "Paid"))
                .Select(o => o.TableNumber)
                .Distinct()
                .ToListAsync();

            var occupiedSet = new HashSet<int>(
                active
                    .Select(s => int.TryParse(s, out var n) ? n : 0)
                    .Where(n => n > 0)
            );

            var result = Enumerable.Range(1, count).Select(n => new TableStatusDto
            {
                Number = n,
                IsOccupied = occupiedSet.Contains(n)
            }).ToList();

            return Ok(ApiResponseHelper.SuccessResponse(result));
        }

        [HttpGet("qrcodes")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<List<TableQrCodeDto>>>> GetQrCodes()
        {
            var list = await _context.TableQrCodes
                .OrderBy(t => t.TableNumber)
                .Select(t => new TableQrCodeDto
                {
                    Id = t.Id,
                    TableNumber = t.TableNumber,
                    QrContent = t.QrContent,
                    UpdatedAt = t.UpdatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm")
                })
                .ToListAsync();

            return Ok(ApiResponseHelper.SuccessResponse(list));
        }

        [HttpPost("qrcodes")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<TableQrCodeDto>>> UpsertQrCode([FromBody] TableQrCodeDto dto)
        {
            var tableNumber = (dto.TableNumber ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(tableNumber))
            {
                return BadRequest(ApiResponseHelper.ErrorResponse<TableQrCodeDto>("桌号不能为空"));
            }
            if (tableNumber.Length > 50) tableNumber = tableNumber[..50];

            var content = (dto.QrContent ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(content))
            {
                content = $"https://easyorder.app/pages/index/index?tableNumber={Uri.EscapeDataString(tableNumber)}";
            }
            if (content.Length > 500) content = content[..500];

            var entity = await _context.TableQrCodes.FirstOrDefaultAsync(t => t.TableNumber == tableNumber);
            if (entity == null)
            {
                entity = new TableQrCode
                {
                    TableNumber = tableNumber,
                    QrContent = content,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.TableQrCodes.Add(entity);
            }
            else
            {
                entity.QrContent = content;
                entity.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            return Ok(ApiResponseHelper.SuccessResponse(new TableQrCodeDto
            {
                Id = entity.Id,
                TableNumber = entity.TableNumber,
                QrContent = entity.QrContent,
                UpdatedAt = entity.UpdatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm")
            }));
        }
    }
}
