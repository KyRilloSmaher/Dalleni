using Dalleni.Domin.Models;

namespace Dalleni.Domin.Interfaces.Repositories
{
    public interface ISuccessedAnswerRepository : IRepository<SuccessedAnswer>
    {
        Task<SuccessedAnswer?> AnswerMarkedByUser(Guid userId , Guid answerId ,bool AsTracked = true,CancellationToken cancellationToken = default);
    }
}