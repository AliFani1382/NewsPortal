using Microsoft.AspNetCore.Http;
using NewsPortal.Application.Common;
using NewsPortal.Application.Common.Interfaces;
using NewsPortal.Application.DTOs.News;
using NewsPortal.Application.DTOs.Tags;
using NewsPortal.Application.Interfaces;
using NewsPortal.Application.Repositories;
using NewsPortal.Domain.Constants;
using NewsPortal.Domain.Entities;
using NewsPortal.Domain.Enums;
using NewsEntity = NewsPortal.Domain.Entities.News;

namespace NewsPortal.Application.Service.News;

public sealed class NewsService : INewsService
{
    private readonly INewsRepository _newsRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICityRepository _cityRepository;
    private readonly ITagRepository _tagRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileService _fileService;
    private readonly IImageValidator _imageValidator;
    private readonly ISlugService _slugService;
    private readonly INewsImageRepository _newsImageRepository;
    private readonly INotificationService _notificationService;
    private readonly IUserRepository _userRepository;

    public NewsService(
        INewsRepository newsRepository,
        ICategoryRepository categoryRepository,
        ICityRepository cityRepository,
        ITagRepository tagRepository,
        IUnitOfWork unitOfWork,
        IFileService fileService,
        IImageValidator imageValidator,
        ISlugService slugService,
        INewsImageRepository newsImageRepository,
        INotificationService notificationService,
        IUserRepository userRepository)
    {
        _newsRepository = newsRepository;
        _categoryRepository = categoryRepository;
        _cityRepository = cityRepository;
        _tagRepository = tagRepository;
        _unitOfWork = unitOfWork;
        _fileService = fileService;
        _imageValidator = imageValidator;
        _slugService = slugService;
        _newsImageRepository = newsImageRepository;
        _notificationService = notificationService;
        _userRepository = userRepository;
    }

    public async Task<ApiResponse<NewsDto>> GetByIdAsync(
        int id,
        int? requestingUserId,
        bool isAdmin)
    {
        var news =
            await _newsRepository.GetByIdAsync(id);

        if (news is null)
        {
            return ApiResponse<NewsDto>.Failure(
                ApiErrorCode.NotFound,
                "خبر مورد نظر پیدا نشد");
        }

        var canViewUnpublished =
            isAdmin ||
            (requestingUserId.HasValue &&
             news.WriterId == requestingUserId.Value);

        if (news.Status != NewsStatus.Published && !canViewUnpublished)
        {
            return ApiResponse<NewsDto>.Failure(
                ApiErrorCode.NotFound,
                "خبر مورد نظر پیدا نشد");
        }

        return ApiResponse<NewsDto>.Success(
            MapToDto(news));
    }

    public async Task<ApiResponse<NewsDto>> GetBySlugAsync(
        string slug,
        int? requestingUserId,
        bool isAdmin)
    {
        var news =
            await _newsRepository.GetBySlugAsync(slug);

        if (news is null)
        {
            return ApiResponse<NewsDto>.Failure(
                ApiErrorCode.NotFound,
                "خبر مورد نظر پیدا نشد");
        }

        var canViewUnpublished =
            isAdmin ||
            (requestingUserId.HasValue &&
             news.WriterId == requestingUserId.Value);

        if (news.Status != NewsStatus.Published && !canViewUnpublished)
        {
            return ApiResponse<NewsDto>.Failure(
                ApiErrorCode.NotFound,
                "خبر مورد نظر پیدا نشد");
        }

        return ApiResponse<NewsDto>.Success(
            MapToDto(news));
    }

    public async Task<ApiResponse<bool>> IncrementViewCountAsync(
        int newsId)
    {
        var news =
            await _newsRepository.GetByIdAsync(newsId);

        if (news is null || news.Status != NewsStatus.Published)
        {
            return ApiResponse<bool>.Failure(
                ApiErrorCode.NotFound,
                "خبر مورد نظر پیدا نشد");
        }

        await _newsRepository.IncrementViewCountAsync(
            newsId);

        return ApiResponse<bool>.Success(true);
    }

    public async Task<ApiResponse<List<NewsDto>>> GetRelatedAsync(
        int newsId,
        int count)
    {
        var news =
            await _newsRepository.GetByIdAsync(newsId);

        if (news is null)
        {
            return ApiResponse<List<NewsDto>>.Failure(
                ApiErrorCode.NotFound,
                "خبر مورد نظر پیدا نشد");
        }

        count = count < 1
            ? 5
            : Math.Min(count, 20);

        var relatedNews =
            await _newsRepository.GetRelatedAsync(
                newsId,
                news.CategoryId ?? 0,
                count);

        var result =
            relatedNews
                .Select(news => MapToDto(news, summary: true))
                .ToList();

        return ApiResponse<List<NewsDto>>.Success(
            result);
    }

    public async Task<ApiResponse<List<NewsDto>>> GetPopularAsync(
        int count)
    {
        count = count < 1
            ? 5
            : Math.Min(count, 20);

        var popularNews =
            await _newsRepository.GetPopularAsync(
                count);

        var result =
            popularNews
                .Select(news => MapToDto(news, summary: true))
                .ToList();

        return ApiResponse<List<NewsDto>>.Success(
            result);
    }

    public async Task<ApiResponse<List<NewsDto>>> GetFeaturedAsync(
        int count)
    {
        count = count < 1
            ? 5
            : Math.Min(count, 20);

        var featuredNews =
            await _newsRepository.GetFeaturedAsync(
                count);

        var result =
            featuredNews
                .Select(news => MapToDto(news, summary: true))
                .ToList();

        return ApiResponse<List<NewsDto>>.Success(
            result);
    }

    public async Task<ApiResponse<bool>> SetFeaturedAsync(
        int newsId,
        bool isFeatured)
    {
        var news =
            await _newsRepository.GetByIdAsync(
                newsId);

        if (news is null)
        {
            return ApiResponse<bool>.Failure(
                ApiErrorCode.NotFound,
                "خبر مورد نظر پیدا نشد");
        }

        news.IsFeatured = isFeatured;
        news.UpdatedAt = DateTime.UtcNow;

        _newsRepository.Update(news);

        await _unitOfWork.CommitAsync();

        return ApiResponse<bool>.Success(true);
    }

    public async Task<ApiResponse<PagedResult<NewsDto>>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        int? categoryId,
        int? cityId,
        string? search,
        bool isAdmin,
        NewsStatus? status = null)
    {
        search = NormalizeSearch(search);

        pageNumber = pageNumber < 1
            ? 1
            : pageNumber;

        pageSize = pageSize < 1
            ? 10
            : Math.Min(pageSize, 100);

        NewsStatus? statusFilter =
            isAdmin ? status : NewsStatus.Published;

        var result =
            await _newsRepository.GetPagedNewsAsync(
                pageNumber,
                pageSize,
                categoryId,
                cityId,
                search,
                statusFilter);

        var items = result.Items
            .Select(news => MapToDto(news, summary: true))
            .ToList();

        var pagedResult =
            new PagedResult<NewsDto>(
                items,
                result.TotalCount,
                pageNumber,
                pageSize);

        return ApiResponse<PagedResult<NewsDto>>
            .Success(pagedResult);
    }

    public async Task<ApiResponse<PagedResult<NewsDto>>> GetMyNewsAsync(
        int userId,
        int pageNumber,
        int pageSize)
    {
        pageNumber = pageNumber < 1
            ? 1
            : pageNumber;

        pageSize = pageSize < 1
            ? 10
            : Math.Min(pageSize, 100);

        var result =
            await _newsRepository.GetPagedByWriterAsync(
                userId,
                pageNumber,
                pageSize);

        var items = result.Items
            .Select(news => MapToDto(news, summary: true))
            .ToList();

        return ApiResponse<PagedResult<NewsDto>>.Success(
            new PagedResult<NewsDto>(
                items,
                result.TotalCount,
                pageNumber,
                pageSize));
    }

    public async Task<ApiResponse<NewsDto>> CreateAsync(
        CreateNewsDto dto,
        int userId,
        bool isAdmin)
    {
        var category =
            await _categoryRepository.GetByIdAsync(
                dto.CategoryId);

        if (category is null)
        {
            return ApiResponse<NewsDto>.Failure(
                ApiErrorCode.NotFound,
                "دسته بندی پیدا نشد");
        }

        if (dto.CityId.HasValue)
        {
            var city =
                await _cityRepository.GetByIdAsync(
                    dto.CityId.Value);

            if (city is null)
            {
                return ApiResponse<NewsDto>.Failure(
                    ApiErrorCode.NotFound,
                    "شهر پیدا نشد");
            }
        }

        var tagIds =
            dto.TagIds
                .Distinct()
                .ToList();

        var tags =
            await _tagRepository.GetByIdsAsync(tagIds);

        if (tags.Count != tagIds.Count)
        {
            return ApiResponse<NewsDto>.Failure(
                ApiErrorCode.NotFound,
                "یکی از تگ‌های انتخاب شده پیدا نشد");
        }

        var slug =
            await GenerateUniqueSlugAsync(dto.Title);

        var imageError =
            await ValidateImagesAsync(dto.ImageFiles);

        if (imageError is not null)
        {
            return ApiResponse<NewsDto>.Failure(
                ApiErrorCode.BadRequest,
                imageError);
        }

        var savedImages =
            await SaveImagesAsync(dto.ImageFiles);

        var news = new NewsEntity
        {
            Title = dto.Title,
            Slug = slug,
            Content = dto.Content,
            CategoryId = dto.CategoryId,
            CityId = dto.CityId,
            WriterId = userId,
            PublicationDate = DateTime.UtcNow,
            Status = isAdmin
                ? NewsStatus.Published
                : NewsStatus.PendingReview
        };

        foreach (var tag in tags)
        {
            news.NewsTags.Add(
                new NewsTag
                {
                    TagId = tag.Id
                });
        }

        try
        {
            await _newsRepository.AddAsync(news);

            foreach (var image in savedImages)
            {
                news.NewsImages.Add(image);
            }

            await _unitOfWork.CommitAsync();
        }
        catch
        {
            // Do not leave orphaned files on disk when the database write fails.
            await DeleteSavedImagesAsync(savedImages);
            throw;
        }

        if (!isAdmin)
        {
            var adminUsers =
                await _userRepository.GetAllAsync();

            var adminIds =
                adminUsers
                    .Where(u =>
                        u.Role?.Name == RoleNames.Admin)
                    .Select(u => u.Id)
                    .ToList();

            if (adminIds.Count > 0)
            {
                await _notificationService.CreateManyAsync(
                    adminIds,
                    "خبر جدید برای بررسی",
                    $"خبر «{news.Title}» برای بررسی ارسال شد.",
                    $"/admin/news/edit/{news.Id}");
            }
        }

        return ApiResponse<NewsDto>.Success(
            MapToDto(news));
    }

    public async Task<ApiResponse<NewsDto>> UpdateAsync(
        int id,
        UpdateNewsDto dto,
        int userId,
        bool isAdmin)
    {
        var news =
            await _newsRepository.GetByIdAsync(id);

        if (news is null)
        {
            return ApiResponse<NewsDto>.Failure(
                ApiErrorCode.NotFound,
                "خبر پیدا نشد");
        }

        if (!isAdmin && news.WriterId != userId)
        {
            return ApiResponse<NewsDto>.Failure(
                ApiErrorCode.Forbidden,
                "شما اجازه ویرایش این خبر را ندارید");
        }

        var category =
            await _categoryRepository.GetByIdAsync(
                dto.CategoryId);

        if (category is null)
        {
            return ApiResponse<NewsDto>.Failure(
                ApiErrorCode.NotFound,
                "دسته بندی پیدا نشد");
        }

        if (dto.CityId.HasValue)
        {
            var city =
                await _cityRepository.GetByIdAsync(
                    dto.CityId.Value);

            if (city is null)
            {
                return ApiResponse<NewsDto>.Failure(
                    ApiErrorCode.NotFound,
                    "شهر پیدا نشد");
            }
        }

        var tagIds =
            dto.TagIds
                .Distinct()
                .ToList();

        var tags =
            await _tagRepository.GetByIdsAsync(tagIds);

        if (tags.Count != tagIds.Count)
        {
            return ApiResponse<NewsDto>.Failure(
                ApiErrorCode.NotFound,
                "یکی از تگ‌های انتخاب شده پیدا نشد");
        }

        var imageError =
            await ValidateImagesAsync(dto.ImageFiles);

        if (imageError is not null)
        {
            return ApiResponse<NewsDto>.Failure(
                ApiErrorCode.BadRequest,
                imageError);
        }

        var newImages =
            await SaveImagesAsync(dto.ImageFiles);

        var oldImagePaths =
            news.NewsImages
                .Select(image => image.ImagePath)
                .ToList();

        var previousStatus =
            news.Status;

        news.Update(
            dto.Title,
            dto.Content,
            dto.CategoryId,
            dto.CityId);

        news.NewsTags.Clear();

        foreach (var tag in tags)
        {
            news.NewsTags.Add(
                new NewsTag
                {
                    TagId = tag.Id
                });
        }

        if (newImages.Count > 0)
        {
            foreach (var oldImage in news.NewsImages.ToList())
            {
                _newsImageRepository.Remove(oldImage);
            }

            news.NewsImages.Clear();

            foreach (var image in newImages)
            {
                news.NewsImages.Add(image);
            }
        }

        if (!isAdmin)
        {
            news.ChangeStatus(
                NewsStatus.PendingReview);
        }

        try
        {
            await _unitOfWork.CommitAsync();
        }
        catch
        {
            await DeleteSavedImagesAsync(newImages);
            throw;
        }

        if (newImages.Count > 0)
        {
            foreach (var oldImagePath in oldImagePaths)
            {
                if (!string.IsNullOrWhiteSpace(oldImagePath))
                {
                    await _fileService.DeleteFileAsync(
                        oldImagePath);
                }
            }
        }

        if (!isAdmin &&
            previousStatus != NewsStatus.PendingReview)
        {
            var adminUsers =
                await _userRepository.GetAllAsync();

            var adminIds =
                adminUsers
                    .Where(u =>
                        u.Role?.Name == RoleNames.Admin)
                    .Select(u => u.Id)
                    .ToList();

            if (adminIds.Count > 0)
            {
                await _notificationService.CreateManyAsync(
                    adminIds,
                    "خبر ویرایش‌شده برای بررسی",
                    $"خبر «{news.Title}» پس از ویرایش دوباره برای بررسی ارسال شد.",
                    $"/admin/news/edit/{news.Id}");
            }
        }

        return ApiResponse<NewsDto>.Success(
            MapToDto(news));
    }

    public async Task<ApiResponse<bool>> DeleteAsync(
        int id,
        int userId,
        bool isAdmin)
    {
        var news =
            await _newsRepository.GetByIdAsync(id);

        if (news is null)
        {
            return ApiResponse<bool>.Failure(
                ApiErrorCode.NotFound,
                "خبر پیدا نشد");
        }

        if (!isAdmin && news.WriterId != userId)
        {
            return ApiResponse<bool>.Failure(
                ApiErrorCode.Forbidden,
                "شما اجازه حذف این خبر را ندارید");
        }

        var imagePaths =
            news.NewsImages
                .Select(image => image.ImagePath)
                .ToList();

        _newsRepository.Remove(news);

        await _unitOfWork.CommitAsync();

        foreach (var imagePath in imagePaths)
        {
            if (!string.IsNullOrWhiteSpace(imagePath))
            {
                await _fileService.DeleteFileAsync(
                    imagePath);
            }
        }

        return ApiResponse<bool>.Success(
            true,
            "خبر با موفقیت حذف شد");
    }

    public async Task<ApiResponse<bool>> DeleteImageAsync(
    int newsId,
    int imageId,
    int userId,
    bool isAdmin)
    {
        var news = await _newsRepository.GetByIdAsync(newsId);

        if (news is null)
        {
            return ApiResponse<bool>.Failure(
                ApiErrorCode.NotFound,
                "خبر پیدا نشد");
        }

        if (!isAdmin && news.WriterId != userId)
        {
            return ApiResponse<bool>.Failure(
                ApiErrorCode.Forbidden,
                "شما اجازه حذف تصاویر این خبر را ندارید");
        }

        var image = news.NewsImages
            .FirstOrDefault(x => x.Id == imageId);

        if (image is null)
        {
            return ApiResponse<bool>.Failure(
                ApiErrorCode.NotFound,
                "تصویر مورد نظر پیدا نشد");
        }

        var imagePath = image.ImagePath;

        _newsImageRepository.Remove(image);

        await _unitOfWork.CommitAsync();

        await _fileService.DeleteFileAsync(imagePath);

        return ApiResponse<bool>.Success(
            true,
            "تصویر با موفقیت حذف شد");
    }

    public async Task<ApiResponse<NewsDto>> ChangeStatusAsync(
        int id,
        ChangeNewsStatusDto dto)
    {
        var news =
            await _newsRepository.GetByIdAsync(id);

        if (news is null)
        {
            return ApiResponse<NewsDto>.Failure(
                ApiErrorCode.NotFound,
                "خبر پیدا نشد");
        }

        var previousStatus =
            news.Status;

        news.ChangeStatus(
            dto.Status);

        await _unitOfWork.CommitAsync();

        if (previousStatus != dto.Status &&
            (dto.Status == NewsStatus.Published ||
             dto.Status == NewsStatus.Rejected))
        {
            if (dto.Status == NewsStatus.Published)
            {
                await _notificationService.CreateAsync(
                    news.WriterId,
                    "خبر شما منتشر شد",
                    $"خبر «{news.Title}» با موفقیت منتشر شد.",
                    $"/news/{news.Slug}");
            }
            else if (dto.Status == NewsStatus.Rejected)
            {
                await _notificationService.CreateAsync(
                    news.WriterId,
                    "خبر شما رد شد",
                    $"خبر «{news.Title}» توسط مدیر رد شد.",
                    $"/news/{news.Slug}");
            }
        }

        return ApiResponse<NewsDto>.Success(
            MapToDto(news),
            "وضعیت خبر با موفقیت تغییر کرد");
    }

    /// <summary>Returns an error message, or null when every file is acceptable.</summary>
    private async Task<string?> ValidateImagesAsync(
        IReadOnlyList<IFormFile> files)
    {
        if (files.Count > FileUploadLimits.MaxImagesPerNews)
        {
            return FileUploadLimits.MaxImagesPerNewsMessage;
        }

        for (int i = 0; i < files.Count; i++)
        {
            if (!await _imageValidator.IsValidAsync(files[i]))
            {
                return $"تصویر شماره {i + 1} معتبر نیست";
            }
        }

        return null;
    }

    private async Task<List<NewsImage>> SaveImagesAsync(
        IReadOnlyList<IFormFile> files)
    {
        var saved = new List<NewsImage>();

        try
        {
            for (int i = 0; i < files.Count; i++)
            {
                var imagePath =
                    await _fileService.SaveFileAsync(files[i], "news");

                saved.Add(new NewsImage(0, imagePath, i));
            }
        }
        catch
        {
            await DeleteSavedImagesAsync(saved);
            throw;
        }

        return saved;
    }

    private async Task DeleteSavedImagesAsync(
        IEnumerable<NewsImage> images)
    {
        foreach (var image in images)
        {
            try
            {
                await _fileService.DeleteFileAsync(image.ImagePath);
            }
            catch
            {
                // Best effort clean-up; never hide the original exception.
            }
        }
    }

    private async Task<string> GenerateUniqueSlugAsync(
        string value,
        int? excludeId = null)
    {
        var slug =
            _slugService.Generate(value);

        if (string.IsNullOrWhiteSpace(slug))
        {
            slug = "news";
        }

        var original = slug;
        var counter = 1;

        while (await _newsRepository.ExistsBySlugAsync(
            slug,
            excludeId))
        {
            slug =
                $"{original}-{counter}";

            counter++;
        }

        return slug;
    }

    private const int MaxSearchLength = 100;
    private const int SummaryLength = 300;

    private static string? NormalizeSearch(string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return null;
        }

        search = search.Trim();

        return search.Length > MaxSearchLength
            ? search[..MaxSearchLength]
            : search;
    }

    private static string ToSummary(string content)
    {
        return content.Length <= SummaryLength
            ? content
            : content[..SummaryLength].TrimEnd() + "…";
    }

    /// <param name="summary">
    /// Lists return only the first characters of Content; the detail
    /// endpoints return the full text.
    /// </param>
    private static NewsDto MapToDto(
        NewsEntity news,
        bool summary = false)
    {
        return new NewsDto
        {
            Id = news.Id,
            Title = news.Title,
            Slug = news.Slug,
            Content = summary ? ToSummary(news.Content) : news.Content,
            IsFeatured = news.IsFeatured,
            ViewCount = news.ViewCount,
            ImagePath = news.ImagePath,
            PublicationDate = news.PublicationDate,
            UpdatedAt = news.UpdatedAt,
            Status = news.Status.ToString(),

            CityId = news.CityId,
            CityName = news.City?.Name,

            CategoryId = news.CategoryId,
            CategoryName = news.Category?.Name,

            WriterId = news.WriterId,
            WriterName = news.Writer?.Username,

            Tags = news.NewsTags
                .Select(nt => new TagDto
                {
                    Id = nt.Tag.Id,
                    Name = nt.Tag.Name,
                    Slug = nt.Tag.Slug
                })
                .ToList(),

            Images = news.NewsImages
                .Select(image => new NewsImageDto
                {
                    Id = image.Id,
                    ImagePath = image.ImagePath,
                    DisplayOrder = image.DisplayOrder
                })
                .OrderBy(image => image.DisplayOrder)
                .ThenBy(image => image.Id)
                .ToList(),
        };
    }
}