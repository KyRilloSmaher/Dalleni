

using Dalleni.Domin.Interfaces.Repositories;
using Dalleni.Domin.Models;
using Microsoft.EntityFrameworkCore;

namespace Dalleni.Infrastructure.Persisitanse.Repositories
{
    public class SuccessedAnswerRepository : Repository<SuccessedAnswer>, ISuccessedAnswerRepository
    {
        public SuccessedAnswerRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override void Remove(SuccessedAnswer entity)
        {
            DbSet.Remove(entity);
            
        }
        public async Task<SuccessedAnswer?> AnswerMarkedByUser(Guid userId, Guid answerId, bool asTracked = true,CancellationToken cancellationToken = default)
         => await FirstOrDefaultAsync(ans => ans.UserId == userId && ans.AnswerId == answerId ,asTracked ,cancellationToken);
        
    }
}