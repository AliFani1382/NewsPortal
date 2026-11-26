using FluentValidation;
using NewsPortal.Application.DTOs.City;

namespace NewsPortal.Application.Validators.City;

public class CreateCityDtoValidator : AbstractValidator<CreateCityDto>
{
    public CreateCityDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("نام شهر نباید خالی باشد.")
            .MaximumLength(100).WithMessage("نام شهر نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد.");
    }
}
