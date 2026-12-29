using Dalleni.Domin.Helpers;
using Dalleni.Domin.Interfaces.Handlers;
using Dalleni.Domin.Interfaces.Repositories;
using Dalleni.Domin.ResponsePattern;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Dalleni.Application.Features.Answers.Commands.AcceptAnswer
{
    public record AcceptAnswerCommandHandler : IRequestHandler<AcceptAnswerCommand, Response<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IResponseHandler _responseHandler;

        public AcceptAnswerCommandHandler(IUnitOfWork unitOfWork, IResponseHandler responseHandler)
        {
            _unitOfWork = unitOfWork;
            _responseHandler = responseHandler;
        }

        public async Task<Response<bool>> Handle(AcceptAnswerCommand request, CancellationToken cancellationToken)
        {
            var answer = await _unitOfWork.Answers.GetByIdAsync(request.id, true, cancellationToken);

            if (answer == null || answer.IsDeleted)
            {
                return _responseHandler.NotFound<bool>(SystemMessages.NOT_FOUND);
            }
            var question = await _unitOfWork.Questions.GetByIdAsync(answer.QuestionId, true, cancellationToken);
            if (question == null)
            {
                return _responseHandler.NotFound<bool>(SystemMessages.RECORD_NOT_FOUND);
            }
            if (question.UserId != request.userId)
            {
                return _responseHandler.Forbidden<bool>(SystemMessages.ACCESS_DENIED);
            }
            if (answer.UserId == request.userId)
            {
                return _responseHandler.BadRequest<bool>(SystemMessages.CANNOT_UNACCEPT_OWN_ANSWER);
            }
            if (answer.IsAccepted)
            {
                return _responseHandler.BadRequest<bool>(SystemMessages.ANSWER_ALREADY_ACCEPTED);
            }


            // A question has one accepted answer: release the previous one.
            if (question.AcceptedAnswerId is Guid previousId && previousId != answer.Id)
            {
                var previous = await _unitOfWork.Answers.GetByIdAsync(previousId, true, cancellationToken);
                previous?.Unaccept();
            }

            answer.Accept();
            question.AcceptAnswer(answer.Id);
            

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return _responseHandler.Success(true, SystemMessages.SUCCESS);
        }
    }
}
