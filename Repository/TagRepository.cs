using DataAccess;
using DataAccess.Context;
using DataAccess.Models;

namespace Repository
{
    public class TagRepository : ITagRepository
    {
        private readonly FunewsManagementContext _context;
        public TagRepository(FunewsManagementContext context) => _context = context;

        public List<Tag> GetAllTags()
        {
           
            return _context.Tags
                           .Select(t => new Tag
                           {
                               TagId = t.TagId,
                               TagName = t.TagName
                           })
                           .ToList();
        }
    }
}