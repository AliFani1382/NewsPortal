using NewsPortal.Application.Common.Helpers;
using NewsPortal.Application.Interfaces;

namespace NewsPortal.Infrastructure.Services;

/// <summary>
/// Kept only because NewsService depends on ISlugService; the logic lives in
/// SlugHelper so categories, cities and news produce identical slugs.
/// </summary>
public sealed class SlugService : ISlugService
{
    public string Generate(string value)
        => SlugHelper.GenerateSlug(value);
}
