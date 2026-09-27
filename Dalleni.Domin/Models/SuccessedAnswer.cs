
using Dalleni.Domin.Models.Base;

namespace Dalleni.Domin.Models
{
    
    public class SuccessedAnswer: DomainEntity
    {

        public SuccessedAnswer(){}
        public SuccessedAnswer(Guid userId , Guid answerId , bool isSuccessed = true)
        {
            Id = Guid.NewGuid();
            UserId =userId;
            AnswerId = answerId;
            IsSuccessed=isSuccessed;
        }
        public Guid Id {get;private set;}
        public Guid UserId {get;private set;}
        public Guid AnswerId {get;private set;}
        public bool IsSuccessed {private set; get;}
        public ApplicationUser User {get; private set;}
        public Answer Answer {get; private set;}



        public static SuccessedAnswer Create(Guid userId , Guid answerId, bool isSuccess = true)
        {
            return new SuccessedAnswer(userId,answerId,isSuccess);
        }
        public void setSuccess(bool isSuccess)
        {
            IsSuccessed = isSuccess;
        }
    }
}