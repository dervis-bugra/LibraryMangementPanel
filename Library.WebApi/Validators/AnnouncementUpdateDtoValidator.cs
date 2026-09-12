using FluentValidation;
using FluentValidation.AspNetCore;
using Library.DtoLayer.Announcements;
namespace Library.WebApi.Validators
{
    public class AnnouncementUpdateDtoValidator : AbstractValidator<AnnouncementUpdateDto>
    {
        public AnnouncementUpdateDtoValidator()
        {
            RuleFor(x => x.AnnouncementID).GreaterThan(0).WithMessage("AnnouncementID must be greater than 0.");
            RuleFor(x => x.Title).NotEmpty().MinimumLength(2).WithMessage("Title is required and must be at least 2 characters long.");
            RuleFor(x => x.Content).NotEmpty().MinimumLength(10).WithMessage("Content is required and must be at least 10 characters long.");
            RuleFor(x => x.PublishDate).NotEmpty().LessThanOrEqualTo(DateTime.Now).WithMessage("PublishDate cannot be in the future.");

        }
    }
}
