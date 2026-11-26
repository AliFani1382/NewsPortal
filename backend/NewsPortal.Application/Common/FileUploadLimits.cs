namespace NewsPortal.Application.Common;

public static class FileUploadLimits
{
    public const long MaxImageSize = 2 * 1024 * 1024;

    public const long MultipartOverhead = 512 * 1024;

    public const long MaxMultipartRequestSize =
        MaxImageSize + MultipartOverhead;

    /// <summary>Maximum number of images that can be attached to one news item.</summary>
    public const int MaxImagesPerNews = 10;

    /// <summary>Upper bound for the whole multipart request of create/update news.</summary>
    public const long MaxNewsRequestSize =
        (MaxImagesPerNews * MaxImageSize) + MultipartOverhead;

    /// <summary>Images larger than this (in pixels) are rejected (decompression-bomb guard).</summary>
    public const long MaxImagePixels = 40_000_000;

    /// <summary>Longer side of a stored image; bigger images are scaled down.</summary>
    public const int MaxImageDimension = 4096;

    public const string MaxImagesPerNewsMessage =
        "تعداد تصاویر هر خبر نباید بیشتر از ۱۰ عدد باشد.";

    public const string UploadsRootFolder = "uploads";

    public const string MaxImageSizeMessage =
        "حجم تصویر نباید بیشتر از ۲ مگابایت باشد.";

    public const string AllowedImageExtensionsMessage =
        "فرمت تصویر مجاز نیست. پسوندهای مجاز: .jpg, .jpeg, .png, .webp";

    public static readonly string[] AllowedImageExtensions =
    {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    };
}
