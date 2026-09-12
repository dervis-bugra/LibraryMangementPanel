using FluentValidation;
using FluentValidation.AspNetCore;
using Library.DtoLayer.NewsletterSubscribers;
namespace Library.WebApi.Validators
{
    public class NewsletterSubscriberUpdateDtoValidator : AbstractValidator<NewsletterSubscriberUpdateDto>
    {
        public NewsletterSubscriberUpdateDtoValidator()
        {
            RuleFor(x => x.NewsletterSubscriberID)
                .NotEmpty().WithMessage("NewsletterSubscriberID is required.")
                .GreaterThan(0).WithMessage("NewsletterSubscriberID must be greater than 0.");
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
        }
    }
}
