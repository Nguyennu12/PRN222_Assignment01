using DataAccess.Models;

public interface INewsArticleRepository
{
    List<NewsArticle> GetNewsArticles();
    List<NewsArticle> GetNewsArticlesByAccountId(short accountId);
    NewsArticle? GetNewsArticleById(string id);
    void CreateNewsArticle(NewsArticle article, List<int> tagIds);
    void UpdateNewsArticle(NewsArticle article, List<int> tagIds);
    void DeleteNewsArticle(string id);
    List<NewsArticle> GetNewsArticlesByPeriod(DateTime startDate, DateTime endDate);
}