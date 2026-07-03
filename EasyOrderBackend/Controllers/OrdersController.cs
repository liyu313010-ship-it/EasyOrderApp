using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using EasyOrderBackend.DTOs;
using EasyOrderBackend.Services;

namespace EasyOrderBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<ApiResponse<PagedResult<OrderDto>>>> GetAllOrders(
            [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
        {
            if (!User.IsInRole("Admin"))
            {
                return Forbid();
            }
            var result = await _orderService.GetAllOrdersAsync(page, pageSize);
            return Ok(result);
        }

        [HttpGet("user/{userId}")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<List<OrderDto>>>> GetOrdersByUserId(int userId)
        {
            var me = GetUserId();
            if (userId != me && !User.IsInRole("Admin")) return Forbid();
            
            var result = await _orderService.GetOrdersByUserIdAsync(userId);
            return Ok(result);
        }

        [HttpGet("stats")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<List<SalesStatDto>>>> GetStats([FromQuery] string period = "month")
        {
            if (!User.IsInRole("Admin")) return Forbid();
            var result = await _orderService.GetSalesStatsAsync(period);
            return Ok(result);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<OrderDto>>> GetOrderById(int id)
        {
            var result = await _orderService.GetOrderByIdAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            if (result.Data != null && !User.IsInRole("Admin") &&
                !await _orderService.UserCanAccessOrderAsync(GetUserId(), id))
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<ApiResponse<OrderDto>>> CreateOrder([FromBody] CreateOrderDto dto)
        {
            var result = await _orderService.CreateOrderAsync(GetUserId(), dto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpPut("{id}/status")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<OrderDto>>> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusDto dto)
        {
            if (!User.IsInRole("Admin"))
            {
                return Forbid();
            }
            var result = await _orderService.UpdateOrderStatusAsync(id, dto);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteOrder(int id)
        {
            if (!User.IsInRole("Admin"))
            {
                return Forbid();
            }
            var result = await _orderService.DeleteOrderAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        [HttpPost("payment")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<OrderDto>>> ProcessPayment([FromBody] PaymentDto dto)
        {
            var result = await _orderService.ProcessPaymentAsync(GetUserId(), dto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpPost("{id}/settle")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<OrderDto>>> Settle(int id, [FromBody] SettleOrderDto dto)
        {
            var result = await _orderService.SettleOrderAsync(GetUserId(), id, dto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpPost("{id}/invoice")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<OrderDto>>> IssueInvoice(int id, [FromBody] IssueInvoiceDto dto)
        {
            var result = await _orderService.IssueInvoiceAsync(GetUserId(), id, dto);
            if (!result.Success)
            {
                return BadRequest(result);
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
