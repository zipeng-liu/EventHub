using Event.Core.Entities;
using Event.Core.Interfaces;

namespace Event.Data.Repositories
{
    public class TagRepository : Repository<Tag>, ITagRepository
    {
        public TagRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}