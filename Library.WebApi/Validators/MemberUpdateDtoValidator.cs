using FluentValidation;
using FluentValidation.AspNetCore;
using Library.DtoLayer.Members;
namespace Library.WebApi.Validators
{
    public class MemberUpdateDtoValidator : AbstractValidator<MemberUpdateDto>
    {
        public MemberUpdateDtoValidator() 
        {
            RuleFor(x => x.MemberID).GreaterThan(0).WithMessage("Id must be greater than 0.");
            RuleFor(x => x.FullName).NotEmpty().MinimumLength(3).WithMessage("FullName is required and must be at least 3 characters long.");
            RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("A valid Email is required.");
            RuleFor(x => x.Phone).NotEmpty().Must(phone => !string.IsNullOrEmpty(phone) && phone.Count(char.IsDigit) >= 10 && phone.Count(char.IsDigit) <= 15).WithMessage("Telefon numarası 10-15 rakam içermeli.");
            RuleFor(x => x.MembershipDate).NotEmpty().LessThanOrEqualTo(DateTime.Now).WithMessage("MembershipDate cannot be in the future.");
        }
    }
}
