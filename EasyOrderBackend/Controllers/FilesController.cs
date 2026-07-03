using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EasyOrderBackend.DTOs;

namespace EasyOrderBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilesController : ControllerBase
    {
        [HttpPost("upload")]
        [Authorize(Roles = "Admin")]
        [RequestSizeLimit(MaxUploadBytes)]
        public async Task<ActionResult<ApiResponse<object?>>> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return Ok(ApiResponseHelper.ErrorResponse<object?>("文件为空"));
            }

            if (file.Length > MaxUploadBytes)
                return BadRequest(ApiResponseHelper.ErrorResponse<object?>("图片不能超过 5 MB"));

            var extension = await DetectImageExtensionAsync(file);
            if (extension == null)
                return BadRequest(ApiResponseHelper.ErrorResponse<object?>("仅支持有效的 JPG、PNG 或 WebP 图片"));

            var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploads))
            {
                Directory.CreateDirectory(uploads);
            }

            var name = $"{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}{extension}";
            var path = Path.Combine(uploads, name);

            await using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var relative = $"/uploads/{name}";
            var absolute = $"{Request.Scheme}://{Request.Host}{relative}";
            return Ok(ApiResponseHelper.SuccessResponse<object?>(new { url = absolute, relativeUrl = relative }, "上传成功"));
        }

        private const long MaxUploadBytes = 5 * 1024 * 1024;

        private static async Task<string?> DetectImageExtensionAsync(IFormFile file)
        {
            var header = new byte[12];
            await using var stream = file.OpenReadStream();
            var read = await stream.ReadAsync(header);

            if (read >= 8 && header.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }))
                return ".png";
            if (read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF)
                return ".jpg";
            if (read >= 12 && header.AsSpan(0, 4).SequenceEqual("RIFF"u8) && header.AsSpan(8, 4).SequenceEqual("WEBP"u8))
                return ".webp";

            return null;
        }
    }
}
