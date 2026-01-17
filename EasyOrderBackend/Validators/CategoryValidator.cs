using FluentValidation;
using EasyOrderBackend.DTOs;

namespace EasyOrderBackend.Validators
{
    public class CreateCategoryValidator : AbstractValidator<CreateCategoryDto>
    {
        public CreateCategoryValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("分类名称不能为空")
                .MaximumLength(50).WithMessage("分类名称不能超过50个字符");
        }
    }

    public class UpdateCategoryValidator : AbstractValidator<UpdateCategoryDto>
    {
        public UpdateCategoryValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("分类名称不能为空")
                .MaximumLength(50).WithMessage("分类名称不能超过50个字符");
        }
    }
}
