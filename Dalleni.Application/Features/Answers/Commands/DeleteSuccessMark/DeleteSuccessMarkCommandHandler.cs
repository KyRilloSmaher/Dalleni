using Dalleni.Application.Features.Answers.Commands.DeleteSuccessMark;
using Dalleni.Domin.Helpers;
using Dalleni.Domin.Interfaces.Handlers;
using Dalleni.Domin.Interfaces.Repositories;
using Dalleni.Domin.ResponsePattern;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Dalleni.Application.Features.Votes.Commands.DeleteVote
{
    public class DeleteSuccessMarkCommandHandler : IRequestHandler<DeleteSuccessMarkCommand, Response<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IResponseHandler _responseHandler;
        private readonly ILogger<DeleteSuccessMarkCommandHandler> _logger;

        public DeleteSuccessMarkCommandHandler(IUnitOfWork unitOfWork, IResponseHandler responseHandler, ILogger<DeleteSuccessMarkCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _responseHandler = responseHandler;
            _logger = logger;
        }

        public async Task<Response<bool>> Handle(DeleteSuccessMarkCommand request, CancellationToken cancellationToken)
        {
          var success = await _unitOfWork.SuccessedAnswersRepository.GetByIdAsync(request.recordId,true);
          if (success is null )
          {
            return _responseHandler.NotFound<bool>(SystemMessages.NOT_FOUND);
          }
          else if (success.UserId != request.UserId)
          {
                return _responseHandler.NotFound<bool>(SystemMessages.UNAUTHORIZED);
          }
          if (success.AnswerId != null)
          {
            var answer = await _unitOfWork.Answers.GetByIdAsync((Guid)success.AnswerId, true);
            if (answer is not null)
               
               if(success.IsSuccessed)  
                  answer.UnmarkAsSuccessful();
                else
                  answer.UnmarkAsUnSuccessful();
          }
          else
          {
            _responseHandler.BadRequest<bool>(SystemMessages.INVALID_CREDENTIALS);
          }

         _unitOfWork.SuccessedAnswersRepository.Remove(success);
         await _unitOfWork.SaveChangesAsync();
         return _responseHandler.Success(true ,SystemMessages.SUCCESS);
        }
    }
}
