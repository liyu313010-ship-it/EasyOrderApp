using FluentValidation;
using EasyOrderBackend.DTOs;

namespace EasyOrderBackend.Validators
{
    public class CreateMenuItemValidator : AbstractValidator<CreateMenuItemDto>
    {
        public CreateMenuItemValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("菜品名称不能为空")
                .MaximumLength(100).WithMessage("菜品名称不能超过100个字符");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("价格必须大于0");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("必须选择分类");

            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage("图片地址不能为空");
        }
    }

    public class UpdateMenuItemValidator : AbstractValidator<UpdateMenuItemDto>
    {
        public UpdateMenuItemValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("菜品名称不能为空")
                .MaximumLength(100).WithMessage("菜品名称不能超过100个字符");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("价格必须大于0");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("必须选择分类");

            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage("图片地址不能为空");
        }
    }
}
