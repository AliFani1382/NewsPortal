using FluentValidation;
using NewsPortal.Application.Common;
using NewsPortal.Application.DTOs.News;

namespace NewsPortal.Application.Validators.News;

public sealed class CreateNewsDtoValidator
    : AbstractValidator<CreateNewsDto>
{
    public CreateNewsDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("عنوان خبر الزامی است.")
            .MaximumLength(200)
            .WithMessage("عنوان خبر نباید بیشتر از 200 کاراکتر باشد.");

        RuleFor(x => x.Content)
            .NotEmpty()
            .WithMessage("محتوای خبر الزامی است.")
            .MaximumLength(10000)
            .WithMessage("محتوای خبر نباید بیشتر از 10000 کاراکتر باشد.");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0)
            .WithMessage(
                "دسته بندی معتبر نیست.");

        RuleForEach(x => x.ImageFiles)
     .Must(file => file.Length > 0)
     .WithMessage("فایل تصویر خالی است.")

     .Must(file =>
         file.Length <= FileUploadLimits.MaxImageSize)
     .WithMessage(
         FileUploadLimits.MaxImageSizeMessage)

     .Must(file =>
     {
         var extension =
             Path.GetExtension(file.FileName);

         return !string.IsNullOrWhiteSpace(extension)
             && FileUploadLimits
                 .AllowedImageExtensions
                 .Contains(
                     extension,
                     StringComparer.OrdinalIgnoreCase);
     })
     .WithMessage(
         FileUploadLimits.AllowedImageExtensionsMessage);
    }
}