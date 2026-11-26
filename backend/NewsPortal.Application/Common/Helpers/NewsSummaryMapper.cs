using NewsPortal.Application.DTOs.News;
using NewsPortal.Application.DTOs.Tags;
using NewsEntity = NewsPortal.Domain.Entities.News;

namespace NewsPortal.Application.Common.Helpers;

/// <summary>
/// Maps a news entity to the list/summary shape (content is cut to the first
/// 300 characters), identical to what the news list endpoints return.
/// </summary>
public static class NewsSummaryMapper
{
    private const int SummaryLength = 300;

    public static NewsDto Map(NewsEntity news)
    {
        return new NewsDto
        {
            Id = news.Id,
            Title = news.Title,
            Slug = news.Slug,
            Content = ToSummary(news.Content),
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
                .Where(nt => nt.Tag is not null)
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
                .ToList()
        };
    }

    private static string ToSummary(string? content)
    {
        if (string.IsNullOrEmpty(content))
        {
            return string.Empty;
        }

        return content.Length <= SummaryLength
            ? content
            : content[..SummaryLength].TrimEnd() + "…";
    }
}
