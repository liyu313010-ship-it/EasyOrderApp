using EasyOrderBackend.DTOs;
using FluentValidation;

namespace EasyOrderBackend.Validators;

public class LoginValidator : AbstractValidator<LoginDto>
{
    public LoginValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Password).NotEmpty().MaximumLength(128);
    }
}

public class RegisterValidator : AbstractValidator<RegisterDto>
{
    public RegisterValidator()
    {
        RuleFor(x => x.Username).NotEmpty().Length(3, 50)
            .Matches("^[A-Za-z0-9_]+$").WithMessage("用户名只能包含字母、数字和下划线");
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(128);
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email));
        RuleFor(x => x.Phone).MaximumLength(20);
    }
}

public class WeChatLoginValidator : AbstractValidator<WeChatLoginDto>
{
    public WeChatLoginValidator() => RuleFor(x => x.Code).NotEmpty().MaximumLength(256);
}
