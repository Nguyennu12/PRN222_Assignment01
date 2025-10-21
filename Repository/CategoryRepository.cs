using DataAccess;
using DataAccess.Context;
using DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly FunewsManagementContext _context;
        public CategoryRepository(FunewsManagementContext context) => _context = context;

        
        public List<Category> GetCategories()
        {
            
            return _context.Categories
                           .Select(c => new Category
                           {
                               CategoryId = c.CategoryId,
                               CategoryName = c.CategoryName
                           })
                           .AsNoTracking()
                           .ToList();
        }

        public Category? GetCategoryById(short id) => _context.Categories.Find(id);

        public void AddCategory(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
        }

        public void UpdateCategory(Category category)
        {
            _context.Entry(category).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public bool IsCategoryInUse(short id)
        {
            return _context.NewsArticles.Any(article => article.CategoryId == id);
        }

        public void DeleteCategory(short id)
        {
            var category = _context.Categories.Find(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                _context.SaveChanges();
            }
        }
        public List<Category> SearchCategories(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm)) return GetCategories();
            return _context.Categories
                           .Where(c => c.CategoryName.Contains(searchTerm))
                           .ToList();
        }
    }
}