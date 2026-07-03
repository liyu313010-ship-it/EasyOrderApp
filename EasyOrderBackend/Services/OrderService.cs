using Microsoft.EntityFrameworkCore;
using EasyOrderBackend.Data;
using EasyOrderBackend.Models;
using EasyOrderBackend.DTOs;
using EasyOrderBackend.Constants;
using Microsoft.Extensions.Logging;
using System.Data;

namespace EasyOrderBackend.Services
{
    public interface IOrderService
    {
        Task<ApiResponse<PagedResult<OrderDto>>> GetAllOrdersAsync(int page, int pageSize);
        Task<ApiResponse<List<OrderDto>>> GetOrdersByUserIdAsync(int userId);
        Task<ApiResponse<OrderDto>> GetOrderByIdAsync(int id);
        Task<bool> UserCanAccessOrderAsync(int userId, int orderId);
        Task<ApiResponse<OrderDto>> CreateOrderAsync(int userId, CreateOrderDto dto);
        Task<ApiResponse<OrderDto>> UpdateOrderStatusAsync(int id, UpdateOrderStatusDto dto);
        Task<ApiResponse<bool>> DeleteOrderAsync(int id);
        Task<ApiResponse<OrderDto>> ProcessPaymentAsync(int userId, PaymentDto dto);
        Task<ApiResponse<OrderDto>> SettleOrderAsync(int userId, int orderId, SettleOrderDto dto);
        Task<ApiResponse<OrderDto>> IssueInvoiceAsync(int userId, int orderId, IssueInvoiceDto dto);
        Task<ApiResponse<List<SalesStatDto>>> GetSalesStatsAsync(string period);
    }

    public class OrderService : IOrderService
    {
        private readonly EasyOrderDbContext _context;
        private readonly ILogger<OrderService> _logger;
        private readonly IHostEnvironment _environment;
        private static readonly char[] SpiceSplitSeparators = [',', '，'];

        public OrderService(EasyOrderDbContext context, ILogger<OrderService> logger, IHostEnvironment environment)
        {
            _context = context;
            _logger = logger;
            _environment = environment;
        }

        public async Task<ApiResponse<PagedResult<OrderDto>>> GetAllOrdersAsync(int page, int pageSize)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);
            var query = _context.Orders.AsNoTracking();
            var total = await query.CountAsync();
            var orders = await query
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .OrderByDescending(o => o.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(o => MapToDto(o))
                .ToListAsync();

            return ApiResponseHelper.SuccessResponse(new PagedResult<OrderDto>
            {
                Items = orders,
                Total = total,
                Page = page,
                PageSize = pageSize
            });
        }

        public async Task<ApiResponse<List<OrderDto>>> GetOrdersByUserIdAsync(int userId)
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .Where(o => o.UserId == userId || o.OrderRequests.Any(r => r.UserId == userId))
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => MapToDto(o))
                .ToListAsync();

            return ApiResponseHelper.SuccessResponse(orders);
        }

        public async Task<ApiResponse<OrderDto>> GetOrderByIdAsync(int id)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return ApiResponseHelper.ErrorResponse<OrderDto>("订单不存在");
            }

            return ApiResponseHelper.SuccessResponse(MapToDto(order));
        }

        public Task<bool> UserCanAccessOrderAsync(int userId, int orderId) => _context.Orders
            .AsNoTracking()
            .AnyAsync(o => o.Id == orderId &&
                (o.UserId == userId || o.OrderRequests.Any(r => r.UserId == userId)));

        public async Task<ApiResponse<OrderDto>> CreateOrderAsync(int userId, CreateOrderDto dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            try
            {
                var previousOrderId = await _context.OrderRequests
                    .Where(r => r.UserId == userId && r.ClientRequestId == dto.ClientRequestId)
                    .Select(r => (int?)r.OrderId)
                    .FirstOrDefaultAsync();
                if (previousOrderId.HasValue)
                {
                    var previousOrder = await LoadOrderAsync(previousOrderId.Value);
                    await transaction.CommitAsync();
                    return ApiResponseHelper.SuccessResponse(MapToDto(previousOrder!), "重复请求已返回原订单");
                }

                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return ApiResponseHelper.ErrorResponse<OrderDto>("用户不存在");
                }

                if (dto.OrderItems == null || dto.OrderItems.Count == 0)
                {
                    return ApiResponseHelper.ErrorResponse<OrderDto>("订单项不能为空");
                }

                decimal totalAmount = 0;
                var orderItems = new List<OrderItem>();

                Address? deliveryAddress = null;
                if (dto.OrderType == "Delivery")
                {
                    deliveryAddress = await _context.Addresses.FirstOrDefaultAsync(a =>
                        a.Id == dto.AddressId && a.UserId == userId);
                    if (deliveryAddress == null)
                        return ApiResponseHelper.ErrorResponse<OrderDto>("配送地址不存在");
                }

                foreach (var itemDto in dto.OrderItems)
                {
                    var menuItem = await _context.MenuItems.FindAsync(itemDto.MenuItemId);
                    if (menuItem == null || !menuItem.IsAvailable)
                    {
                        return ApiResponseHelper.ErrorResponse<OrderDto>($"菜品ID {itemDto.MenuItemId} 不存在或不可用");
                    }

                    var subtotal = menuItem.Price * itemDto.Quantity;
                    totalAmount += subtotal;

                    var orderItem = new OrderItem
                    {
                        MenuItemId = itemDto.MenuItemId,
                        Quantity = itemDto.Quantity,
                        UnitPrice = menuItem.Price,
                        Subtotal = subtotal,
                        Remark = itemDto.Remark,
                        SpiceLevel = NormalizeSpiceLevel(menuItem.SpiceOptions, itemDto.SpiceLevel)
                    };

                    orderItems.Add(orderItem);
                }

                // Check if there is an existing active order for the same table
                Order? existingOrder = null;
                if (dto.OrderType == "DineIn" && !string.IsNullOrWhiteSpace(dto.TableNumber))
                {
                    existingOrder = await _context.Orders
                        .Include(o => o.OrderItems)
                        .Where(o => o.OrderType == "DineIn" && o.TableNumber == dto.TableNumber.Trim() && 
                                    (o.Status == OrderStatus.Submitted || o.Status == OrderStatus.Preparing || o.Status == OrderStatus.Served))
                        .OrderByDescending(o => o.CreatedAt)
                        .FirstOrDefaultAsync();
                }

                OrderDto resultDto;

                if (existingOrder != null)
                {
                    // Merge into existing order
                    foreach (var item in orderItems)
                    {
                        item.OrderId = existingOrder.Id;
                        _context.OrderItems.Add(item);
                    }

                    if (string.IsNullOrWhiteSpace(existingOrder.Username))
                    {
                        existingOrder.Username = user.Username;
                    }

                    existingOrder.TotalAmount += totalAmount;
                    existingOrder.FinalAmount += totalAmount; 
                    existingOrder.UpdatedAt = DateTime.UtcNow;
                    
                    if (dto.PeopleCount > existingOrder.PeopleCount)
                    {
                        existingOrder.PeopleCount = dto.PeopleCount;
                    }
                    
                    if (!string.IsNullOrWhiteSpace(dto.Remark))
                    {
                        existingOrder.Remark = (existingOrder.Remark + " | " + dto.Remark).Trim('|', ' ');
                    }

                    _context.OrderRequests.Add(new OrderRequest
                    {
                        UserId = userId,
                        ClientRequestId = dto.ClientRequestId,
                        OrderId = existingOrder.Id
                    });

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    var mergedOrder = await _context.Orders
                        .Include(o => o.User)
                        .Include(o => o.OrderItems)
                            .ThenInclude(oi => oi.MenuItem)
                        .FirstOrDefaultAsync(o => o.Id == existingOrder.Id);

                    resultDto = MapToDto(mergedOrder!);
                    return ApiResponseHelper.SuccessResponse(resultDto, "已合并到同桌订单");
                }

                var orderNumber = $"ORD{DateTime.UtcNow:yyyyMMddHHmmss}{Guid.NewGuid():N}"[..32];
                var order = new Order
                {
                    OrderNumber = orderNumber,
                    UserId = userId,
                    Username = user.Username,
                    TotalAmount = totalAmount,
                    DiscountAmount = 0,
                    FinalAmount = totalAmount,
                    Status = OrderStatus.Submitted,
                    OrderType = dto.OrderType,
                    Remark = dto.Remark,
                    TableNumber = dto.OrderType == "DineIn" ? dto.TableNumber.Trim() : string.Empty,
                    PeopleCount = Math.Max(1, dto.PeopleCount),
                    OrderItems = orderItems,
                    AddressName = deliveryAddress?.Name ?? string.Empty,
                    AddressPhone = deliveryAddress?.Phone ?? string.Empty,
                    AddressDetail = deliveryAddress?.Detail ?? string.Empty,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                _context.OrderRequests.Add(new OrderRequest
                {
                    UserId = userId,
                    ClientRequestId = dto.ClientRequestId,
                    OrderId = order.Id
                });
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                var createdOrder = await _context.Orders
                    .Include(o => o.User)
                    .Include(o => o.OrderItems)
                        .ThenInclude(oi => oi.MenuItem)
                    .FirstOrDefaultAsync(o => o.Id == order.Id);

                resultDto = MapToDto(createdOrder!);
                return ApiResponseHelper.SuccessResponse(resultDto, "订单创建成功");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "CreateOrderAsync failed");
                return ApiResponseHelper.ErrorResponse<OrderDto>("创建订单失败，请重试");
            }
        }

        public async Task<ApiResponse<OrderDto>> UpdateOrderStatusAsync(int id, UpdateOrderStatusDto dto)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return ApiResponseHelper.ErrorResponse<OrderDto>("订单不存在");
            }

            if (!OrderWorkflow.IsKnownStatus(dto.Status) || !OrderWorkflow.CanAdminTransition(order.Status, dto.Status))
                return ApiResponseHelper.ErrorResponse<OrderDto>($"不允许从 {order.Status} 变更为 {dto.Status}");

            order.Status = dto.Status;
            order.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var updatedOrder = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .FirstOrDefaultAsync(o => o.Id == id);

            return ApiResponseHelper.SuccessResponse(MapToDto(updatedOrder!), "订单状态更新成功");
        }

        public async Task<ApiResponse<bool>> DeleteOrderAsync(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var order = await _context.Orders.FindAsync(id);
                if (order == null)
                {
                    return ApiResponseHelper.ErrorResponse<bool>("订单不存在");
                }

                if (order.Status != OrderStatus.Cancelled)
                    return ApiResponseHelper.ErrorResponse<bool>("仅允许删除已取消订单");

                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return ApiResponseHelper.SuccessResponse(true, "订单删除成功");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "DeleteOrderAsync failed");
                return ApiResponseHelper.ErrorResponse<bool>("删除订单失败");
            }
        }

        public async Task<ApiResponse<OrderDto>> ProcessPaymentAsync(int userId, PaymentDto dto)
        {
            return await SettleOrderAsync(userId, dto.OrderId, new SettleOrderDto
            {
                PaymentMethod = dto.PaymentMethod,
                IdempotencyKey = dto.IdempotencyKey,
                NeedInvoice = false
            });
        }

        public async Task<ApiResponse<OrderDto>> SettleOrderAsync(int userId, int orderId, SettleOrderDto dto)
        {
            if (_environment.IsProduction())
                return ApiResponseHelper.ErrorResponse<OrderDto>("生产支付网关尚未配置，已拒绝模拟结算");

            using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            try
            {
                var order = await _context.Orders
                    .Include(o => o.OrderItems)
                    .Include(o => o.OrderRequests)
                    .FirstOrDefaultAsync(o => o.Id == orderId);
                if (order == null || (order.UserId != userId && !order.OrderRequests.Any(r => r.UserId == userId)))
                {
                    return ApiResponseHelper.ErrorResponse<OrderDto>("订单不存在");
                }

                if (order.Status == OrderStatus.Paid)
                {
                    if (order.SettlementIdempotencyKey == dto.IdempotencyKey)
                    {
                        var paid = await LoadOrderAsync(order.Id);
                        await transaction.CommitAsync();
                        return ApiResponseHelper.SuccessResponse(MapToDto(paid!), "重复请求已返回原结算结果");
                    }
                    return ApiResponseHelper.ErrorResponse<OrderDto>("订单已结算");
                }


                if (!OrderWorkflow.CanSettle(order.Status))
                    return ApiResponseHelper.ErrorResponse<OrderDto>("订单上菜后才能结算");

                if (string.IsNullOrWhiteSpace(dto.PaymentMethod))
                {
                    return ApiResponseHelper.ErrorResponse<OrderDto>("请选择支付方式");
                }

                var totalAmount = order.TotalAmount;
                decimal discountAmount = 0m;
                string appliedCouponTitle = "";

                if (dto.UserCouponId.HasValue && dto.UserCouponId.Value > 0)
                {
                    var userCoupon = await _context.UserCoupons
                        .Include(uc => uc.Coupon)
                        .FirstOrDefaultAsync(uc => uc.Id == dto.UserCouponId.Value && uc.UserId == userId);

                    if (userCoupon == null || userCoupon.Coupon == null)
                    {
                        return ApiResponseHelper.ErrorResponse<OrderDto>("优惠券不存在");
                    }

                    if (userCoupon.IsUsed)
                    {
                        return ApiResponseHelper.ErrorResponse<OrderDto>("优惠券已使用");
                    }

                    if (!userCoupon.Coupon.IsActive || userCoupon.Coupon.ExpireAt <= DateTime.UtcNow)
                    {
                        return ApiResponseHelper.ErrorResponse<OrderDto>("优惠券已过期");
                    }

                    if (totalAmount < userCoupon.Coupon.MinSpend)
                    {
                        return ApiResponseHelper.ErrorResponse<OrderDto>("不满足优惠券使用条件");
                    }

                    discountAmount = Math.Min(totalAmount, userCoupon.Coupon.Amount);
                    appliedCouponTitle = userCoupon.Coupon.Title;
                    order.AppliedUserCouponId = userCoupon.Id;
                    order.AppliedCouponTitle = appliedCouponTitle;
                    userCoupon.IsUsed = true;
                    userCoupon.UsedAt = DateTime.UtcNow;
                }

                if (dto.AddressId.HasValue && dto.AddressId.Value > 0)
                {
                    var address = await _context.Addresses.FirstOrDefaultAsync(a => a.Id == dto.AddressId.Value && a.UserId == userId);
                    if (address == null)
                    {
                        return ApiResponseHelper.ErrorResponse<OrderDto>("地址不存在");
                    }

                    order.AddressName = address.Name;
                    order.AddressPhone = address.Phone;
                    order.AddressDetail = address.Detail;
                }

                if (dto.NeedInvoice)
                {
                    var invoice = await _context.InvoiceProfiles.FirstOrDefaultAsync(i => i.UserId == userId);
                    if (invoice == null || string.IsNullOrWhiteSpace(invoice.Title) || string.IsNullOrWhiteSpace(invoice.Email))
                    {
                        return ApiResponseHelper.ErrorResponse<OrderDto>("请先填写开票信息");
                    }

                    order.InvoiceTitle = invoice.Title;
                    order.InvoiceTaxNo = invoice.TaxNo;
                    order.InvoiceEmail = invoice.Email;
                }

                order.DiscountAmount = discountAmount;
                order.FinalAmount = totalAmount - discountAmount;
                order.Status = OrderStatus.Paid;
                order.PaymentMethod = dto.PaymentMethod;
                order.SettlementIdempotencyKey = dto.IdempotencyKey;
                order.PaidAt = DateTime.UtcNow;
                order.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                var paidOrder = await _context.Orders
                    .Include(o => o.User)
                    .Include(o => o.OrderItems)
                        .ThenInclude(oi => oi.MenuItem)
                    .FirstOrDefaultAsync(o => o.Id == order.Id);

                return ApiResponseHelper.SuccessResponse(MapToDto(paidOrder!), "开发环境模拟支付成功");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "SettleOrderAsync failed");
                return ApiResponseHelper.ErrorResponse<OrderDto>("结算失败，请重试");
            }
        }

        public async Task<ApiResponse<OrderDto>> IssueInvoiceAsync(int userId, int orderId, IssueInvoiceDto dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var order = await _context.Orders.Include(o => o.OrderItems).ThenInclude(oi => oi.MenuItem)
                    .FirstOrDefaultAsync(o => o.Id == orderId &&
                        (o.UserId == userId || o.OrderRequests.Any(r => r.UserId == userId)));
                if (order == null) return ApiResponseHelper.ErrorResponse<OrderDto>("订单不存在");

                if (order.Status != OrderStatus.Paid && order.Status != OrderStatus.Served && order.Status != "Completed")
                {
                    return ApiResponseHelper.ErrorResponse<OrderDto>("订单未完成，无法开票");
                }

                order.InvoiceTitle = dto.Title;
                order.InvoiceTaxNo = dto.TaxNo;
                order.InvoiceEmail = dto.Email;

                if (dto.SaveToProfile)
                {
                    var profile = await _context.InvoiceProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
                    if (profile == null)
                    {
                        profile = new InvoiceProfile
                        {
                            UserId = userId,
                            Title = dto.Title,
                            TaxNo = dto.TaxNo,
                            Email = dto.Email,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        };
                        _context.InvoiceProfiles.Add(profile);
                    }
                    else
                    {
                        profile.Title = dto.Title;
                        profile.TaxNo = dto.TaxNo;
                        profile.Email = dto.Email;
                        profile.UpdatedAt = DateTime.UtcNow;
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return ApiResponseHelper.SuccessResponse(MapToDto(order), "发票信息已提交");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "IssueInvoiceAsync failed");
                return ApiResponseHelper.ErrorResponse<OrderDto>("提交发票失败");
            }
        }

        private async Task<Order?> LoadOrderAsync(int id) => await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
            .FirstOrDefaultAsync(o => o.Id == id);

        public async Task<ApiResponse<List<SalesStatDto>>> GetSalesStatsAsync(string period)
        {
            var query = _context.Orders.Where(o => o.Status == OrderStatus.Paid || o.Status == OrderStatus.Completed);
            
            // Period: "week", "month", "year"
            DateTime startDate = DateTime.UtcNow;
            if (period == "week") startDate = DateTime.UtcNow.AddDays(-7);
            else if (period == "month") startDate = DateTime.UtcNow.AddMonths(-1);
            else if (period == "year") startDate = DateTime.UtcNow.AddYears(-1);
            else startDate = DateTime.UtcNow.AddDays(-30); // Default month

            query = query.Where(o => o.CreatedAt >= startDate);

            var list = await query.ToListAsync();

            // Group by date
            var grouped = list
                .GroupBy(o => o.CreatedAt.ToLocalTime().Date)
                .Select(g => new SalesStatDto
                {
                    Date = g.Key.ToString("yyyy-MM-dd"),
                    TotalAmount = g.Sum(o => o.FinalAmount),
                    OrderCount = g.Count()
                })
                .OrderBy(x => x.Date)
                .ToList();

            return ApiResponseHelper.SuccessResponse(grouped);
        }

        private static string NormalizeSpiceLevel(string? allowed, string? selected)
        {
            if (string.IsNullOrWhiteSpace(allowed)) return string.Empty;
            if (string.IsNullOrWhiteSpace(selected)) return string.Empty;

            var options = allowed.Split(SpiceSplitSeparators, StringSplitOptions.RemoveEmptyEntries)
                                 .Select(s => s.Trim())
                                 .ToHashSet();

            if (options.Contains(selected)) return selected;
            return string.Empty; // Invalid selection
        }

        private static OrderDto MapToDto(Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                UserId = order.UserId,
                Username = string.IsNullOrWhiteSpace(order.Username) ? order.User.Username : order.Username,
                TotalAmount = order.TotalAmount,
                DiscountAmount = order.DiscountAmount,
                FinalAmount = order.FinalAmount,
                Status = order.Status,
                OrderType = order.OrderType,
                Remark = order.Remark,
                TableNumber = order.TableNumber,
                PeopleCount = order.PeopleCount,
                PaymentMethod = order.PaymentMethod,
                PaidAt = order.PaidAt,
                CreatedAt = order.CreatedAt,
                AppliedCouponTitle = order.AppliedCouponTitle,
                OrderItems =
                [
                    .. order.OrderItems.Select(oi => new OrderItemDto
                    {
                        Id = oi.Id,
                        MenuItemId = oi.MenuItemId,
                        MenuItemName = oi.MenuItem.Name,
                        MenuItemImage = oi.MenuItem.ImageUrl,
                        Quantity = oi.Quantity,
                        UnitPrice = oi.UnitPrice,
                        Subtotal = oi.Subtotal,
                        Remark = oi.Remark,
                        SpiceLevel = oi.SpiceLevel
                    })
                ],
                InvoiceTitle = order.InvoiceTitle,
                InvoiceTaxNo = order.InvoiceTaxNo,
                InvoiceEmail = order.InvoiceEmail
            };
        }
    }
}
