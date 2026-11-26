using Microsoft.AspNetCore.Http;
using NewsPortal.Application.Common;
using NewsPortal.Application.Interfaces;
using SixLabors.ImageSharp;

namespace NewsPortal.Infrastructure.Services;

public sealed class ImageValidator : IImageValidator
{
    private static readonly HashSet<string> AllowedExtensions =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp"
        };

    private static readonly HashSet<string> AllowedContentTypes =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "image/jpeg",
            "image/png",
            "image/webp"
        };

    public async Task<bool> IsValidAsync(IFormFile file)
    {
        if (file is null)
            return false;

        if (file.Length <= 0)
            return false;

        if (file.Length > FileUploadLimits.MaxImageSize)
            return false;

        var extension =
            Path.GetExtension(file.FileName);

        if (string.IsNullOrWhiteSpace(extension))
            return false;

        if (!AllowedExtensions.Contains(extension))
            return false;

        if (string.IsNullOrWhiteSpace(file.ContentType))
            return false;

        if (!AllowedContentTypes.Contains(file.ContentType))
            return false;

        // The content must really be a decodable image of a sane size.
        // Identify only reads the header, so this is cheap and also guards
        // against decompression bombs (huge pixel counts in a tiny file).
        try
        {
            await using var stream = file.OpenReadStream();

            var info = await Image.IdentifyAsync(stream);

            if (info.Width <= 0 || info.Height <= 0)
                return false;

            return (long)info.Width * info.Height
                <= FileUploadLimits.MaxImagePixels;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
