
using FluentValidation;
using NewsPortal.Application.DTOs.Newsletter;

namespace NewsPortal.Application.Validators.Newsletter;

public class UnsubscribeNewsletterValidator
    : AbstractValidator<UnsubscribeNewsletterDto>
{
    public UnsubscribeNewsletterValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty()
            .WithMessage("توکن لغو اشتراک الزامی است.")
            .MaximumLength(256)
            .WithMessage("توکن نامعتبر است.");
    }
}
