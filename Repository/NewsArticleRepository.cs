using DataAccess;
using DataAccess.Context;
using DataAccess.Models;
using Microsoft.EntityFrameworkCore;

public class NewsArticleRepository : INewsArticleRepository
{
    private readonly FunewsManagementContext _context;
    public NewsArticleRepository(FunewsManagementContext context) => _context = context;

    public List<NewsArticle> GetNewsArticles()
    {
        return _context.NewsArticles.Include(n => n.Category).Include(n => n.CreatedBy).ToList();
    }

    public NewsArticle? GetNewsArticleById(string id)
    {
        return _context.NewsArticles.Include(n => n.Tags).FirstOrDefault(n => n.NewsArticleId == id);
    }

    public List<NewsArticle> GetNewsArticlesByAccountId(short accountId)
    {
        return _context.NewsArticles
            .Include(n => n.Category)
            .Where(n => n.CreatedById == accountId)
            .OrderByDescending(n => n.CreatedDate)
            .ToList();
    }

    public void CreateNewsArticle(NewsArticle article, List<int> tagIds)
    {
        if (tagIds != null && tagIds.Any())
        {
            var tags = _context.Tags.Where(t => tagIds.Contains(t.TagId)).ToList();
            article.Tags = tags;
        }
        _context.NewsArticles.Add(article);
        _context.SaveChanges();
    }

    public void UpdateNewsArticle(NewsArticle article, List<int> tagIds)
    {
        var existingArticle = _context.NewsArticles.Include(n => n.Tags).FirstOrDefault(n => n.NewsArticleId == article.NewsArticleId);
        if (existingArticle != null)
        {
            
            _context.Entry(existingArticle).CurrentValues.SetValues(article);

            
            existingArticle.Tags.Clear();
            if (tagIds != null && tagIds.Any())
            {
                var tags = _context.Tags.Where(t => tagIds.Contains(t.TagId)).ToList();
                foreach (var tag in tags)
                {
                    existingArticle.Tags.Add(tag);
                }
            }
            _context.SaveChanges();
        }
    }

    public void DeleteNewsArticle(string id)
    {
        
        var article = _context.NewsArticles
                              .Include(a => a.Tags)
                              .FirstOrDefault(a => a.NewsArticleId == id);
        if (article != null)
        {
            article.Tags.Clear();
            _context.NewsArticles.Remove(article);
            _context.SaveChanges();
        }
    }

    public List<NewsArticle> GetNewsArticlesByPeriod(DateTime startDate, DateTime endDate)
    {
        return _context.NewsArticles
            .Include(n => n.Category)
            .Where(n => n.CreatedDate >= startDate && n.CreatedDate <= endDate)
            .OrderByDescending(n => n.CreatedDate)
            .ToList();
    }
}