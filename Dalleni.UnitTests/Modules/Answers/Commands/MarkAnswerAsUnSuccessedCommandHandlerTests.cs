using Dalleni.Application.DTOs.Responses.Answers;
using Dalleni.Application.Features.Answers.Commands.MarkAnswerAsUnsuccessed;
using Dalleni.Application.Features.Answers.Commands.UnmarkAnswerAsSuccessed;
using Dalleni.Domin.Helpers;
using Dalleni.Domin.Interfaces.Handlers;
using Dalleni.Domin.Interfaces.Repositories;
using Dalleni.Domin.Models;
using Dalleni.UnitTests.Shared.Builders;
using Dalleni.UnitTests.Shared.Responses;
using Moq;

namespace Dalleni.UnitTests.Modules.Answers.Commands;

public class MarkAnswerAsUnSuccessedCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<IResponseHandler> _responseHandlerMock = new();

    public MarkAnswerAsUnSuccessedCommandHandlerTests()
    {
        _responseHandlerMock
            .Setup(x => x.Success(
                It.IsAny<NewMarkAnswerAsSuccessorNotResponse>(),
                It.IsAny<string>()))
            .Returns((
                NewMarkAnswerAsSuccessorNotResponse response,
                string message) =>
                    ResponseFactory.Ok(response, message));

        _responseHandlerMock
            .Setup(x => x.NotFound<NewMarkAnswerAsSuccessorNotResponse>(
                It.IsAny<string>()))
            .Returns((string message) =>
                ResponseFactory.NotFound<NewMarkAnswerAsSuccessorNotResponse>(
                    message));

        _responseHandlerMock
            .Setup(x => x.BadRequest<NewMarkAnswerAsSuccessorNotResponse>(
                It.IsAny<string>()))
            .Returns((string message) =>
                ResponseFactory.BadRequest<NewMarkAnswerAsSuccessorNotResponse>(
                    message));
    }

    [Fact]
    public async Task Handle_ValidRequest_MarksAnswerAsUnsuccessfulAndReturnsSuccess()
    {
        // Arrange

        var user = EndpointTestData.User();
        var userId = user.Id;

        var answer = EndpointTestData.Answer(
            userId: Guid.NewGuid());

        var existingMark = SuccessedAnswer.Create(
            userId,
            answer.Id,
            true);

        answer.MarkAsSuccessful();

        var command = new MarkAnswerAsUnsucessedCommand(
            answer.Id,
            userId);

        _unitOfWorkMock
            .Setup(x => x.Users.GetByIdAsync(
                userId,
                false))
            .ReturnsAsync(user);

        _unitOfWorkMock
            .Setup(x => x.Answers.GetByIdAsync(
                answer.Id,
                true,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(answer);

        _unitOfWorkMock
            .Setup(x => x.SuccessedAnswersRepository.AnswerMarkedByUser(
                userId,
                answer.Id))
            .ReturnsAsync(existingMark);

        var handler = CreateHandler();

        // Act
        var response = await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        Assert.True(response.Succeeded);
        Assert.Equal(
            SystemMessages.TYPE_SWITCHED,
            response.Message);

        Assert.False(existingMark.IsSuccessed);

        Assert.Equal(
            0,
            answer.SuccessCount);

        Assert.Equal(
            1,
            answer.UnsuccessCount);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);

        _unitOfWorkMock.Verify(
            x => x.SuccessedAnswersRepository.AddAsync(
                It.IsAny<SuccessedAnswer>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_UserNotFound_ReturnsBadRequest()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var answerId = Guid.NewGuid();

        var command = new MarkAnswerAsUnsucessedCommand(
            answerId,
            userId);

        _unitOfWorkMock
            .Setup(x => x.Users.GetByIdAsync(
                userId,
                false))
            .ReturnsAsync((ApplicationUser?)null);
 var handler = CreateHandler();

        // Act
        var response = await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        Assert.False(response.Succeeded);

        Assert.Equal(
            SystemMessages.USER_NOT_FOUND,
            response.Message);

        _unitOfWorkMock.Verify(
            x => x.Answers.GetByIdAsync(
                It.IsAny<Guid>(),
                It.IsAny<bool>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_AnswerNotFound_ReturnsNotFound()
    {
        // Arrange
        var answerId = Guid.NewGuid();
        var user = EndpointTestData.User();
        var userId = user.Id;

        var command = new MarkAnswerAsUnsucessedCommand(
            answerId,
            userId);

        _unitOfWorkMock
            .Setup(x => x.Users.GetByIdAsync(
                userId,
                false))
            .ReturnsAsync(user);

        _unitOfWorkMock
            .Setup(x => x.Answers.GetByIdAsync(
                answerId,
                true,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Answer?)null);

        var handler = CreateHandler();

        // Act
        var response = await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        Assert.False(response.Succeeded);

        Assert.Equal(
            SystemMessages.NOT_FOUND,
            response.Message);

        _unitOfWorkMock.Verify(
            x => x.SuccessedAnswersRepository.AnswerMarkedByUser(
                It.IsAny<Guid>(),
                It.IsAny<Guid>()),
            Times.Never);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_DeletedAnswer_ReturnsNotFound()
    {
        // Arrange
        var user = EndpointTestData.User();
        var userId = user.Id;

        var answer = EndpointTestData.Answer(
            userId: Guid.NewGuid());

        answer.Delete();

        var command = new MarkAnswerAsUnsucessedCommand(
            answer.Id,
            userId);

        _unitOfWorkMock
            .Setup(x => x.Users.GetByIdAsync(
                userId,
                false))
            .ReturnsAsync(user);

        _unitOfWorkMock
            .Setup(x => x.Answers.GetByIdAsync(
                answer.Id,
                true,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(answer);

        var handler = CreateHandler();

        // Act
        var response = await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        Assert.False(response.Succeeded);

        Assert.Equal(
            SystemMessages.NOT_FOUND,
            response.Message);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_OwnAnswer_ReturnsBadRequest()
    {
        // Arrange
        var user = EndpointTestData.User();
        var userId = user.Id;

        var answer = EndpointTestData.Answer(
            userId: userId);

        var command = new MarkAnswerAsUnsucessedCommand(
            answer.Id,
            userId);

        _unitOfWorkMock
            .Setup(x => x.Users.GetByIdAsync(
                userId,
                false))
            .ReturnsAsync(user);

        _unitOfWorkMock
            .Setup(x => x.Answers.GetByIdAsync(
                answer.Id,
                true,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(answer);

        var handler = CreateHandler();
 // Act
        var response = await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        Assert.False(response.Succeeded);

        Assert.Equal(
            SystemMessages.CANNOT_MARK_OWN_ANSWER,
            response.Message);

        _unitOfWorkMock.Verify(
            x => x.SuccessedAnswersRepository.AnswerMarkedByUser(
                It.IsAny<Guid>(),
                It.IsAny<Guid>()),
            Times.Never);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_AlreadyMarkedUnsuccessful_ReturnsSuccessWithoutSaving()
    {
        // Arrange
        var user = EndpointTestData.User();
        var userId = user.Id;

        var answer = EndpointTestData.Answer(
            userId: Guid.NewGuid());

        var existingMark = SuccessedAnswer.Create(
            userId,
            answer.Id,
            false);

        answer.MarkAsUnsuccessful();

        var command = new MarkAnswerAsUnsucessedCommand(
            answer.Id,
            userId);

        _unitOfWorkMock
            .Setup(x => x.Users.GetByIdAsync(
                userId,
                false))
            .ReturnsAsync(user);

        _unitOfWorkMock
            .Setup(x => x.Answers.GetByIdAsync(
                answer.Id,
                true,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(answer);

        _unitOfWorkMock
            .Setup(x => x.SuccessedAnswersRepository.AnswerMarkedByUser(
                userId,
                answer.Id))
            .ReturnsAsync(existingMark);

        var handler = CreateHandler();

        // Act
        var response = await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        Assert.True(response.Succeeded);

        Assert.Equal(
            SystemMessages.ANSWER_ALREADY_MARKED_UNSUCCESSED,
            response.Message);

        Assert.False(existingMark.IsSuccessed);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Never);

        _unitOfWorkMock.Verify(
            x => x.SuccessedAnswersRepository.AddAsync(
                It.IsAny<SuccessedAnswer>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_ExistingSuccessfulMark_SwitchesToUnsuccessful()
    {
        // Arrange
        var user = EndpointTestData.User();
        var userId = user.Id;

        var answer = EndpointTestData.Answer(
            userId: Guid.NewGuid());

        var existingMark = SuccessedAnswer.Create(
            userId,
            answer.Id,
            true);

        answer.MarkAsSuccessful();

        var command = new MarkAnswerAsUnsucessedCommand(
            answer.Id,
            userId);

        _unitOfWorkMock
            .Setup(x => x.Users.GetByIdAsync(
                userId,
                false))
            .ReturnsAsync(user);

        _unitOfWorkMock
            .Setup(x => x.Answers.GetByIdAsync(
                answer.Id,
                true,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(answer);

        _unitOfWorkMock
            .Setup(x => x.SuccessedAnswersRepository.AnswerMarkedByUser(
                userId,
                answer.Id))
            .ReturnsAsync(existingMark);

        var handler = CreateHandler();

        // Act
        var response = await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        Assert.True(response.Succeeded);

        Assert.Equal(
            SystemMessages.TYPE_SWITCHED,
            response.Message);

        Assert.False(existingMark.IsSuccessed);

        Assert.Equal(
            0,
            answer.SuccessCount);

        Assert.Equal(
            1,
            answer.UnsuccessCount);
 _unitOfWorkMock.Verify(
            x => x.SuccessedAnswersRepository.AddAsync(
                It.IsAny<SuccessedAnswer>()),
            Times.Never);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_SuccessfulMarkSwitch_ReturnsCorrectResponseData()
    {
        // Arrange
        var user = EndpointTestData.User();
        var userId = user.Id;

        var answer = EndpointTestData.Answer(
            userId: Guid.NewGuid());

        var existingMark = SuccessedAnswer.Create(
            userId,
            answer.Id,
            true);

        answer.MarkAsSuccessful();

        var command = new MarkAnswerAsUnsucessedCommand(
            answer.Id,
            userId);

        _unitOfWorkMock
            .Setup(x => x.Users.GetByIdAsync(
                userId,
                false))
            .ReturnsAsync(user);

        _unitOfWorkMock
            .Setup(x => x.Answers.GetByIdAsync(
                answer.Id,
                true,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(answer);

        _unitOfWorkMock
            .Setup(x => x.SuccessedAnswersRepository.AnswerMarkedByUser(
                userId,
                answer.Id))
            .ReturnsAsync(existingMark);

        var handler = CreateHandler();

        // Act
        var response = await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        Assert.True(response.Succeeded);
        Assert.NotNull(response.Data);

        Assert.Equal(
            answer.Id,
            response.Data.AnswerId);

        Assert.Equal(
            existingMark.Id,
            response.Data.SuccessRecordId);

        Assert.Equal(
            answer.SuccessCount,
            response.Data.NewSuccessCount);

        Assert.Equal(
            answer.UnsuccessCount,
            response.Data.NewUnsuccessCount);
    }

    private MarkAnswerAsUnsuccessedCommandHandler CreateHandler()
    {
        return new MarkAnswerAsUnsuccessedCommandHandler(
            _unitOfWorkMock.Object,
            _responseHandlerMock.Object);
    }
}