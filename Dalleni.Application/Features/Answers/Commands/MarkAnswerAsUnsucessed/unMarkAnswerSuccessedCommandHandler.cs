using Dalleni.Application.DTOs.Responses.Answers;
using Dalleni.Application.Features.Answers.Commands.UnmarkAnswerAsSuccessed;
using Dalleni.Domin.Helpers;
using Dalleni.Domin.Interfaces.Handlers;
using Dalleni.Domin.Interfaces.Repositories;
using Dalleni.Domin.Models;
using Dalleni.Domin.ResponsePattern;
using MediatR;

namespace Dalleni.Application.Features.Answers.Commands.MarkAnswerAsUnsuccessed;

public sealed class MarkAnswerAsUnsuccessedCommandHandler: IRequestHandler<MarkAnswerAsUnsucessedCommand, Response<NewMarkAnswerAsSuccessorNotResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IResponseHandler _responseHandler;

    public MarkAnswerAsUnsuccessedCommandHandler(IUnitOfWork unitOfWork,IResponseHandler responseHandler)
    {
        _unitOfWork = unitOfWork;
        _responseHandler = responseHandler;
    }

    public async Task<Response<NewMarkAnswerAsSuccessorNotResponse>> Handle(MarkAnswerAsUnsucessedCommand request,CancellationToken cancellationToken)
    {
        // 1. Validate current user
        var currentUser = await _unitOfWork.Users.GetByIdAsync(
            request.userId,
            false);

        if (currentUser is null)
        {
            return _responseHandler.BadRequest<NewMarkAnswerAsSuccessorNotResponse>(
                SystemMessages.USER_NOT_FOUND);
        }

        // 2. Get answer
        var answer = await _unitOfWork.Answers.GetByIdAsync(
            request.id,
            true,
            cancellationToken);

        if (answer is null || answer.IsDeleted)
        {
            return _responseHandler.NotFound<NewMarkAnswerAsSuccessorNotResponse>(
                SystemMessages.NOT_FOUND);
        }

        // 3. User cannot mark their own answer
        if (answer.UserId == currentUser.Id)
        {
            return _responseHandler.BadRequest<NewMarkAnswerAsSuccessorNotResponse>(
                SystemMessages.CANNOT_MARK_OWN_ANSWER);
        }

        // 4. Check whether this user already has a unsuccess record
        var existingMark =
            await _unitOfWork.SuccessedAnswersRepository.AnswerMarkedByUser(
                currentUser.Id,
                answer.Id);

        // 5. Already unsuccessful
        if (existingMark is not null && !existingMark.IsSuccessed)
        {
            var alreadyMarkedResponse =
                NewMarkAnswerAsSuccessorNotResponse.Create(
                    AnswerId: answer.Id,
                    SuccessRecordId: existingMark.Id,
                    newSuccessCount: answer.SuccessCount,
                    NewUnsuccessCount: answer.UnsuccessCount);

            return _responseHandler.Success(
                alreadyMarkedResponse,
                SystemMessages.ANSWER_ALREADY_MARKED_UNSUCCESSED);
        }

        // 6. Switch existing successful mark -> unsuccessful
        if (existingMark is not null)
        {
            answer.UnmarkAsSuccessful();
            answer.MarkAsUnsuccessful();

            existingMark.setSuccess(false);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var response =
                NewMarkAnswerAsSuccessorNotResponse.Create(
                    AnswerId: answer.Id,
                    SuccessRecordId: existingMark.Id,
                    newSuccessCount: answer.SuccessCount,
                    NewUnsuccessCount: answer.UnsuccessCount);

            return _responseHandler.Success(
                response,
                SystemMessages.TYPE_SWITCHED);
        }

        // 7. Create a new successful mark
        var successed = SuccessedAnswer.Create(
            userId: currentUser.Id,
            answerId: answer.Id,
            false);

        answer.MarkAsUnsuccessful();

        await _unitOfWork.SuccessedAnswersRepository.AddAsync(successed);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
         // 8. Return result
        var successResponse =
            NewMarkAnswerAsSuccessorNotResponse.Create(
                AnswerId: answer.Id,
                SuccessRecordId: successed.Id,
                newSuccessCount: answer.SuccessCount,
                NewUnsuccessCount: answer.UnsuccessCount);

        return _responseHandler.Success(
            successResponse,
            SystemMessages.SUCCESS);
    }
}