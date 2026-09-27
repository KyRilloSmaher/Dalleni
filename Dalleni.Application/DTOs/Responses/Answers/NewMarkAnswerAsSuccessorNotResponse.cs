namespace Dalleni.Application.DTOs.Responses.Answers
{
    public class NewMarkAnswerAsSuccessorNotResponse
    {
        public Guid AnswerId { get; private set; }
        public Guid SuccessRecordId {get;set;}
        public int NewSuccessCount { get; private set; }
        public int NewUnsuccessCount { get; private set; }
        public NewMarkAnswerAsSuccessorNotResponse(){}

        public  NewMarkAnswerAsSuccessorNotResponse(Guid answerId ,Guid successRecordId ,int newSuccessCount, int newUnsuccessCount)
        {
            AnswerId=answerId;
            NewSuccessCount = newSuccessCount;
            NewUnsuccessCount = newUnsuccessCount;
            SuccessRecordId = successRecordId;
        }

        public static NewMarkAnswerAsSuccessorNotResponse Create(Guid AnswerId , Guid SuccessRecordId ,int newSuccessCount, int NewUnsuccessCount)
        {
            return new NewMarkAnswerAsSuccessorNotResponse(AnswerId,SuccessRecordId,newSuccessCount,NewUnsuccessCount);
        }
    }
    
}