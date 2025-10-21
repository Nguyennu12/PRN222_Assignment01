using DataAccess.Models;

namespace Repository
{
    public interface ICategoryRepository
    {
        List<Category> GetCategories();
        Category? GetCategoryById(short id);
        void AddCategory(Category category);
        void UpdateCategory(Category category);
        void DeleteCategory(short id);
        bool IsCategoryInUse(short id);
        List<Category> SearchCategories(string searchTerm);
    }
}