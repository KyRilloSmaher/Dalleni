
using Dalleni.Domin.Interfaces.Repositories;
using Dalleni.Domin.Models;
using Microsoft.EntityFrameworkCore;

namespace Dalleni.Infrastructure.Persisitanse.Repositories;

public sealed class AnswerRepository : Repository<Answer>, IAnswerRepository
{
    private readonly ApplicationDbContext _context;

    public AnswerRepository(ApplicationDbContext context): base(context)
    {
        _context = context;
    }

    public override async Task<Answer?> GetByIdAsync(
        Guid id,
        bool asTracked = true,
        CancellationToken cancellationToken = default)
    {
        var query = GetQueryWithIncludes(
            asTracked,
            x => x.User,
            x => x.Question);

        return await query.FirstOrDefaultAsync(
            x => x.Id == id,
            cancellationToken);
    }

    public async Task<AnswerDTO?> GetAnswerByIdIntoDTOAsync(
        Guid id,
        Guid? currentUserId = null,
        CancellationToken cancellationToken = default)
    {
        return await BuildAnswerDtoQuery(currentUserId)
            .Where(a => a.Id == id && !a.IsDeleted)
            .OrderByDescending(a => a.IsAccepted)
            .ThenByDescending(a => a.Score)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IEnumerable<AnswerDTO>> GetByQuestionIdAsync(
        Guid questionId,
        Guid? currentUserId = null,
        CancellationToken cancellationToken = default)
    {
        return await BuildAnswerDtoQuery(currentUserId)
            .Where(a => a.QuestionId == questionId && !a.IsDeleted)
            .OrderByDescending(a => a.IsAccepted)
            .ThenByDescending(a => a.Score)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<AnswerDTO>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await BuildAnswerDtoQuery(userId)
            .Where(a => a.UserId == userId && !a.IsDeleted)
            .OrderByDescending(a => a.IsAccepted)
            .ThenByDescending(a => a.Score)
            .ToListAsync(cancellationToken);
    }

    public async Task<Answer?> GetAcceptedAnswerAsync(
        Guid questionId,
        bool asTracked = false,
        CancellationToken cancellationToken = default)
    {
        return await GetQueryWithIncludes(
                asTracked,
                x => x.User)
            .FirstOrDefaultAsync(
                x => x.QuestionId == questionId &&
                     x.IsAccepted &&
                     !x.IsDeleted,
                cancellationToken);
    }

    private IQueryable<AnswerDTO> BuildAnswerDtoQuery(Guid? currentUserId)
    {
        return _context.Answers
            .AsNoTracking()
            .Where(a => !a.IsDeleted)
            .Select(ans => new AnswerDTO
            {
                Id = ans.Id,

                AuthorName = ans.User.UserName,
                AuthorProfileImageUrl = ans.User.ProfileImageUrl,
                AuthorReputation = ans.User.Reputation,

                Content = ans.Content,
                CreatedAt = ans.CreatedAt,
                UpdatedAt = ans.UpdatedAt,

                DownVotes = ans.DownVotes,
                UpVotes = ans.UpVotes,

                DownVotedByCurrentUser =
                    currentUserId.HasValue &&
                    ans.Votes.Any(v =>
                        v.UserId == currentUserId.Value &&
                        v.Type == Domin.Enums.VoteType.Downvote),

                UpVotedByCurrentUser =
                    currentUserId.HasValue &&
                    ans.Votes.Any(v =>
                        v.UserId == currentUserId.Value &&
                        v.Type == Domin.Enums.VoteType.Upvote),

                IsAccepted = ans.IsAccepted,
                MarkedSuccessedByCurrentUser =
                    currentUserId.HasValue &&
                    ans.SuccessedAnswers.Any(v =>
                        v.UserId == currentUserId.Value &&
                        v.IsSuccessed),

                MarkedUnsuccessedByCurrentUser =
                    currentUserId.HasValue &&
                    ans.SuccessedAnswers.Any(v =>
                        v.UserId == currentUserId.Value &&
                        !v.IsSuccessed),

                SuccessCount = ans.SuccessCount,
                UnsuccessCount = ans.UnsuccessCount,

                QuestionId = ans.QuestionId,
                UserId = ans.UserId,
                IsDeleted = ans.IsDeleted,
                Score = ans.Score
            });
    }
}