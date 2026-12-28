using Dalleni.Domin.DomainEvents.Events;
using Dalleni.Domin.Enums;
using Dalleni.Domin.Exceptions;
using Dalleni.Domin.Helpers;
using Dalleni.Domin.Models.Base;

namespace Dalleni.Domin.Models
{
    /// <summary>
    /// Represents a question posted by a user.
    /// </summary>
    public class Question : DomainEntity
    {
        private const int MaxTags = 5;

        public Question()
        {
            Answers = new List<Answer>();
            Comments = new List<Comment>();
            QuestionTags = new List<QuestionTag>();
            SavedQuestions = new List<SavedQuestion>();
            Votes = new List<Vote>();
        }

        private Question(string title, string content, Guid userId, Guid categoryId) : this()
        {
            Id = Guid.NewGuid();
            Title = DomainGuard.AgainstNullOrWhiteSpace(title, nameof(title));
            Content = DomainGuard.AgainstNullOrWhiteSpace(content, nameof(content));
            UserId = DomainGuard.AgainstEmpty(userId, nameof(userId));
            CategoryId = DomainGuard.AgainstEmpty(categoryId, nameof(categoryId));

            CreatedAt = DateTime.UtcNow;
                    }

        public Guid Id { get; private set; }

        public string Title { get; private set; } = string.Empty;

        public string Content { get; private set; } = string.Empty;

        public Guid UserId { get; private set; }

        public ApplicationUser User { get; private set; } = null!;

        public Guid CategoryId { get; private set; }

        public Category Category { get;  set; } = null!;

        public Guid? AcceptedAnswerId { get; private set; }

        public int UpVotes { get; private set; }

        public int DownVotes { get; private set; }

        public int Views { get; private set; }

        public int AnswersCount { get; private set; }

        public double Score { get; private set; }

        public bool IsClosed { get; private set; }

        public ICollection<Answer> Answers { get; private set; }

        public ICollection<Comment> Comments { get; private set; }
    
        public ICollection<QuestionTag> QuestionTags { get; private set; }
        public ICollection<SavedQuestion> SavedQuestions { get; private set; }
        public ICollection<Vote> Votes { get; private set; }

        public static Question Create(string title, string content, Guid userId, Guid categoryId)
        {
            var  question =  new Question(title, content, userId, categoryId);
            question.RaiseDomainEvent(new QuestionCreatedDomainEvent(question.Id , userId));
            return question;
        }

        public void Update(string title, string content, Guid categoryId)
        {
            EnsureNotDeleted();

            Title = DomainGuard.AgainstNullOrWhiteSpace(title, nameof(title));
            Content = DomainGuard.AgainstNullOrWhiteSpace(content, nameof(content));
            CategoryId = DomainGuard.AgainstEmpty(categoryId, nameof(categoryId));

            MarkUpdated();
        }
        public void RaiseDelete()
        {
            this.RaiseDomainEvent(new QuestionDeletedDomainEvent(this.Id,this.UserId));
        }

        // -----------------------------
        // Tag Management (DDD Control)
        // -----------------------------
        public void AddTag(Tag tag)
        {
            EnsureNotDeleted();

            if (tag == null || tag.IsDeleted)
                throw new DomainException("Invalid tag.");

            if (QuestionTags.Any(qt => qt.TagId == tag.Id))
                return;

            if (QuestionTags.Count >= MaxTags)
                throw new DomainException($"Maximum {MaxTags} tags allowed.");

            QuestionTags.Add(QuestionTag.Create(Id, tag.Id));
            tag.IncrementUsage();
        }

        public void RemoveTag(Guid tagId)
        {
            EnsureNotDeleted();

            var qt = QuestionTags.FirstOrDefault(x => x.TagId == tagId);
            if (qt == null) return;

            QuestionTags.Remove(qt);
        }

        // -----------------------------
        // Engagement Logic
        // -----------------------------
        public void RegisterView()
        {
            EnsureNotDeleted();

            Views++;
            Score += ScoreRules.View;

            MarkUpdated();
        }

        public void ApplyVote(VoteType voteType)
        {
            EnsureNotDeleted();

            if (voteType == VoteType.Upvote)
            {
                UpVotes++;
                Score += ScoreRules.Upvote;
            }
            else
            {
                DownVotes++;
                Score -= ScoreRules.Downvote;
            }

            MarkUpdated();
        }

        public void OnAnswerAdded()
        {
            EnsureNotDeleted();

            AnswersCount++;
            Score += ScoreRules.AnswerAdded;

            MarkUpdated();
        }

        public void OnAnswerRemoved()
        {
            EnsureNotDeleted();

            if (AnswersCount > 0)
                AnswersCount--;

            Score -= ScoreRules.AnswerRemoved;
            MarkUpdated();
        }

        public void AcceptAnswer(Guid answerId)
        {
            EnsureNotDeleted();

            AcceptedAnswerId = DomainGuard.AgainstEmpty(answerId, nameof(answerId));
            Score += ScoreRules.SuccessfulAnswer;

            MarkUpdated();
        }

         /// <summary>
         /// Decreases the vote count and score based on the type of vote being removed.
         /// </summary>
         /// <param name="voteType"></param>
        public void ClearAcceptedAnswer(Guid answerId)
        {
            EnsureNotDeleted();
            if (AcceptedAnswerId != answerId) return;
            AcceptedAnswerId = null;
            Score -= ScoreRules.SuccessfulAnswer;
            MarkUpdated();
        }

        public bool DecreaseVote(VoteType voteType)
        {
            EnsureNotDeleted();

            if (voteType == VoteType.Upvote && UpVotes > 0)
            {
                UpVotes--;
                Score -= ScoreRules.Upvote;
                MarkUpdated();
                return true;
            }
            else if (voteType == VoteType.Downvote && DownVotes > 0)
            {
                DownVotes--;
                Score += ScoreRules.Downvote;
                MarkUpdated();
                return true;
            }

            return false; // No votes to decrease
        }

        public void Close()
        {
            EnsureNotDeleted();
            IsClosed = true;
            MarkUpdated();
        }

        public void Reopen()
        {
            EnsureNotDeleted();
            IsClosed = false;
            MarkUpdated();
        }

        // -----------------------------
        // Ranking Algorithm
        // -----------------------------

    }
}