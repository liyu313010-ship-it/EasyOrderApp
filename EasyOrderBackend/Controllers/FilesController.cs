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
        [Authorize]
        public async Task<ActionResult<ApiResponse<object?>>> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return Ok(ApiResponseHelper.ErrorResponse<object?>("文件为空"));
            }

            var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploads))
            {
                Directory.CreateDirectory(uploads);
            }

            var ext = Path.GetExtension(file.FileName);
            var name = $"{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}{ext}";
            var path = Path.Combine(uploads, name);

            await using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var relative = $"/uploads/{name}";
            var absolute = $"{Request.Scheme}://{Request.Host}{relative}";
            return Ok(ApiResponseHelper.SuccessResponse<object?>(new { url = absolute, relativeUrl = relative }, "上传成功"));
        }
    }
}
