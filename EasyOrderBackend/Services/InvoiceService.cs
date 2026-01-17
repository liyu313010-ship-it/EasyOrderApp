using Microsoft.EntityFrameworkCore;
using EasyOrderBackend.Data;
using EasyOrderBackend.DTOs;
using EasyOrderBackend.Models;

namespace EasyOrderBackend.Services
{
    public interface IInvoiceService
    {
        Task<ApiResponse<InvoiceProfileDto>> GetMyInvoiceProfileAsync(int userId);
        Task<ApiResponse<InvoiceProfileDto>> UpsertMyInvoiceProfileAsync(int userId, UpsertInvoiceProfileDto dto);
    }

    public class InvoiceService(EasyOrderDbContext context) : IInvoiceService
    {
        private readonly EasyOrderDbContext _context = context;

        public async Task<ApiResponse<InvoiceProfileDto>> GetMyInvoiceProfileAsync(int userId)
        {
            var entity = await _context.InvoiceProfiles.FirstOrDefaultAsync(i => i.UserId == userId);
            var dto = entity == null
                ? new InvoiceProfileDto()
                : new InvoiceProfileDto { Title = entity.Title, TaxNo = entity.TaxNo, Email = entity.Email };

            return ApiResponseHelper.SuccessResponse(dto);
        }

        public async Task<ApiResponse<InvoiceProfileDto>> UpsertMyInvoiceProfileAsync(int userId, UpsertInvoiceProfileDto dto)
        {
            var now = DateTime.UtcNow;
            var entity = await _context.InvoiceProfiles.FirstOrDefaultAsync(i => i.UserId == userId);
            if (entity == null)
            {
                entity = new InvoiceProfile
                {
                    UserId = userId,
                    Title = dto.Title.Trim(),
                    TaxNo = dto.TaxNo?.Trim() ?? "",
                    Email = dto.Email.Trim(),
                    CreatedAt = now,
                    UpdatedAt = now
                };
                _context.InvoiceProfiles.Add(entity);
            }
            else
            {
                entity.Title = dto.Title.Trim();
                entity.TaxNo = dto.TaxNo?.Trim() ?? "";
                entity.Email = dto.Email.Trim();
                entity.UpdatedAt = now;
            }

            await _context.SaveChangesAsync();
            return ApiResponseHelper.SuccessResponse(new InvoiceProfileDto
            {
                Title = entity.Title,
                TaxNo = entity.TaxNo,
                Email = entity.Email
            }, "已保存");
        }
    }
}

