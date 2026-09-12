using FluentValidation;
using FluentValidation.AspNetCore;
using Library.DtoLayer.NewsletterSubscribers;
namespace Library.WebApi.Validators
{
    public class NewsletterSubscriberAddDtoValidator : AbstractValidator<NewsletterSubscriberAddDto>
    {
        public NewsletterSubscriberAddDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
        }
    }
}
