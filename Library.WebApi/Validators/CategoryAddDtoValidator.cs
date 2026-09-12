using FluentValidation;
using FluentValidation.AspNetCore;
using Library.DtoLayer.Categorys;
namespace Library.WebApi.Validators
{
    public class CategoryAddDtoValidator : AbstractValidator<CategoryAddDto>
    {
        public CategoryAddDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MinimumLength(2).WithMessage("CategoryName is required and must be at least 2 characters long.");
            RuleFor(x => x.Description).NotEmpty().MinimumLength(5).WithMessage("Description is required and must be at least 5 characters long.");
        }
    }

}
