using FluentValidation;
using FluentValidation.AspNetCore;
using Library.DtoLayer.Books;
namespace Library.WebApi.Validators
{
    public class BookUpdateDtoValidator : AbstractValidator<BookUpdateDto>
    {
     public BookUpdateDtoValidator()
        {
            RuleFor(x => x.BookId).GreaterThan(0).WithMessage("Id must be greater than 0.");
            RuleFor(x => x.Title).NotEmpty().MinimumLength(2).WithMessage("error title");
            RuleFor(x => x.Author).NotEmpty().WithMessage("Author is required.");
            RuleFor(x => x.ISBN).NotEmpty().WithMessage("ISBN is required.");
            RuleFor(x => x.CategoryID).GreaterThan(0).WithMessage("CategoryId must be greater than 0.");
            RuleFor(x => x.PublishYear).InclusiveBetween(1000, DateTime.Now.Year);
            RuleFor(x => x.PageCount).GreaterThan(0).WithMessage("PageCount must be greater than 0.");
        }

    }
}
