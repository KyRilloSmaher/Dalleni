using Dalleni.Domin.Models;

namespace Dalleni.Domin.Interfaces.Repositories
{
    public interface IAnswerRepository : IRepository<Answer>
    {
       Task<IEnumerable<AnswerDTO>> GetByQuestionIdAsync(Guid questionId, Guid? currentUserid = null , CancellationToken cancellationToken = default);
       Task<IEnumerable<AnswerDTO>> GetByUserIdAsync(Guid userId,CancellationToken cancellationToken = default);
       Task<Answer?> GetAcceptedAnswerAsync(Guid questionId, bool asTracked = false, CancellationToken cancellationToken = default);
       Task<AnswerDTO?> GetAnswerByIdIntoDTOAsync(Guid id,Guid? currentUserId = null,CancellationToken cancellationToken = default);
    }
    public class AnswerDTO
    {
        public Guid Id { get; set; }
        public Guid QuestionId { get; set; }
        public string Content { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public string? AuthorProfileImageUrl { get; set; }
        public int AuthorReputation { get; set; }
        public int UpVotes { get; set; }
        public int DownVotes { get; set; }
        public bool UpVotedByCurrentUser {get; set;}
        public bool DownVotedByCurrentUser {get; set;}
        public bool IsAccepted { get; set; }
        public int SuccessCount { get; set; }
        public int UnsuccessCount { get; set; }
        public bool MarkedSuccessedByCurrentUser {get; set;}
        public bool MarkedUnsuccessedByCurrentUser {get; set;}
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted {get;set;}
        public double Score {get;set;}
    }
}
