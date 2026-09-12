using FluentValidation;
using FluentValidation.AspNetCore;
using Library.DtoLayer.Categorys;
namespace Library.WebApi.Validators
{
    public class CategoryUpdateDtoValidator : AbstractValidator<CategoryUpdateDto>
    {
      public CategoryUpdateDtoValidator()
        {
            RuleFor(x => x.CategoryID).GreaterThan(0).WithMessage("Id must be greater than 0.");
            RuleFor(x => x.Name).NotEmpty().MinimumLength(2).WithMessage("CategoryName is required and must be at least 2 characters long.");
            RuleFor(x => x.Description).NotEmpty().MinimumLength(5).WithMessage("Description is required and must be at least 5 characters long.");
        }

    }
}
