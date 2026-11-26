using Microsoft.EntityFrameworkCore;
using NewsPortal.Application.Repositories;
using NewsPortal.Domain.Entities;
using NewsPortal.Infrastructure.Persistence;

namespace NewsPortal.Infrastructure.Repositories;

public sealed class BookmarkRepository
    : Repository<Bookmark>, IBookmarkRepository
{
    public BookmarkRepository(
        ApplicationDBContext context)
        : base(context)
    {
    }

    public async Task<Bookmark?> GetByUserAndNewsAsync(
        int userId,
        int newsId)
    {
        return await dbSet
            .FirstOrDefaultAsync(b =>
                b.UserId == userId &&
                b.NewsId == newsId);
    }

    public async Task<IReadOnlyList<Bookmark>> GetByUserIdAsync(
        int userId)
    {
        // The related data is loaded so the bookmarks page can show the same
        // cards (image, category, city, tags) as the news lists.
        return await dbSet
            .AsNoTracking()
            .AsSplitQuery()
            .Include(b => b.News)
                .ThenInclude(n => n.City)
            .Include(b => b.News)
                .ThenInclude(n => n.Category)
            .Include(b => b.News)
                .ThenInclude(n => n.Writer)
            .Include(b => b.News)
                .ThenInclude(n => n.NewsTags)
                    .ThenInclude(nt => nt.Tag)
            .Include(b => b.News)
                .ThenInclude(n => n.NewsImages)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedDate)
            .ThenByDescending(b => b.Id)
            .ToListAsync();
    }
}
