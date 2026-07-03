using EasyOrderBackend.DTOs;
using FluentValidation;

namespace EasyOrderBackend.Validators;

public class CreateOrderValidator : AbstractValidator<CreateOrderDto>
{
    public CreateOrderValidator()
    {
        RuleFor(x => x.ClientRequestId).NotEmpty().MaximumLength(64);
        RuleFor(x => x.OrderItems).NotEmpty().Must(x => x.Count <= 100);
        RuleForEach(x => x.OrderItems).SetValidator(new CreateOrderItemValidator());
        RuleFor(x => x.PeopleCount).InclusiveBetween(1, 100);
        RuleFor(x => x.OrderType).Must(x => x is "DineIn" or "Delivery");
        RuleFor(x => x.TableNumber).NotEmpty().MaximumLength(20)
            .When(x => x.OrderType == "DineIn");
        RuleFor(x => x.AddressId).NotNull().GreaterThan(0)
            .When(x => x.OrderType == "Delivery");
        RuleFor(x => x.Remark).MaximumLength(500);
    }
}

public class CreateOrderItemValidator : AbstractValidator<CreateOrderItemDto>
{
    public CreateOrderItemValidator()
    {
        RuleFor(x => x.MenuItemId).GreaterThan(0);
        RuleFor(x => x.Quantity).InclusiveBetween(1, 99);
        RuleFor(x => x.Remark).MaximumLength(500);
        RuleFor(x => x.SpiceLevel).MaximumLength(50);
    }
}

public class UpdateOrderStatusValidator : AbstractValidator<UpdateOrderStatusDto>
{
    public UpdateOrderStatusValidator() => RuleFor(x => x.Status).NotEmpty().MaximumLength(20);
}

public class SettleOrderValidator : AbstractValidator<SettleOrderDto>
{
    public SettleOrderValidator()
    {
        RuleFor(x => x.IdempotencyKey).NotEmpty().MaximumLength(64);
        RuleFor(x => x.PaymentMethod).Must(x => x is "wechat" or "alipay" or "balance");
    }
}

public class PaymentValidator : AbstractValidator<PaymentDto>
{
    public PaymentValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0);
        RuleFor(x => x.IdempotencyKey).NotEmpty().MaximumLength(64);
        RuleFor(x => x.PaymentMethod).Must(x => x is "wechat" or "alipay" or "balance");
    }
}
