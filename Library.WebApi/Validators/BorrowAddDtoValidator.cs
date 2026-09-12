using FluentValidation;
using FluentValidation.AspNetCore;
using Library.DtoLayer.Borrows;
namespace Library.WebApi.Validators
{
    public class BorrowAddDtoValidator : AbstractValidator<BorrowAddDto>
    {
        public BorrowAddDtoValidator()
        {
            RuleFor(x => x.BookId).GreaterThan(0).WithMessage("BookId must be greater than 0.");
            RuleFor(x => x.MemberID).GreaterThan(0).WithMessage("MemberId must be greater than 0.");
     
        }
    }
}
