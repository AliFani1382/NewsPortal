
using FluentValidation;
using NewsPortal.Application.DTOs.Newsletter;

namespace NewsPortal.Application.Validators.Newsletter;

public class ConfirmNewsletterSubscriptionValidator
    : AbstractValidator<ConfirmNewsletterSubscriptionDto>
{
    public ConfirmNewsletterSubscriptionValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty()
            .WithMessage("توکن تأیید اشتراک الزامی است.")
            .MaximumLength(256)
            .WithMessage("توکن نامعتبر است.");
    }
}
