using DataAccess.Models;

namespace Repository
{
    public interface ITagRepository
    {
        List<Tag> GetAllTags();
    }
}