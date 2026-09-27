using Dalleni.Application.Features.Answers.Commands.MarkAnswerAsSuccessed;
using Dalleni.Application.Features.Answers.Commands.MarkAnswerSuccessed;
using Dalleni.Application.DTOs.Responses.Answers;
using Dalleni.Domin.Helpers;
using Dalleni.Domin.Interfaces.Handlers;
using Dalleni.Domin.Interfaces.Repositories;
using Dalleni.Domin.Models;
using Dalleni.UnitTests.Shared.Builders;
using Dalleni.UnitTests.Shared.Responses;
using Moq;

namespace Dalleni.UnitTests.Modules.Answers.Commands;

public class MarkAnswerAsSuccessedCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<IResponseHandler> _responseHandlerMock = new();

    public MarkAnswerAsSuccessedCommandHandlerTests()
    {
        _responseHandlerMock
            .Setup(x => x.Success(
                It.IsAny<NewMarkAnswerAsSuccessorNotResponse>(),
                It.IsAny<string>()))
            .Returns((
                NewMarkAnswerAsSuccessorNotResponse response,
                string message) => ResponseFactory.Ok(response, message));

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
    public async Task Handle_ValidRequest_CreatesSuccessMarkAndReturnsSuccess()
    {
        // Arrange
        var answer = EndpointTestData.Answer(
            userId: Guid.NewGuid());

        var user = EndpointTestData.User();
        var userId = user.Id;

        var command = new MarkAnswerSuccessedCommand(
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
            .ReturnsAsync((SuccessedAnswer?)null);

        var handler = CreateHandler();

        // Act
        var response = await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        Assert.True(response.Succeeded);
        Assert.Equal(SystemMessages.SUCCESS, response.Message);

        Assert.Equal(1, answer.SuccessCount);
        Assert.Equal(0, answer.UnsuccessCount);

        _unitOfWorkMock.Verify(
            x => x.SuccessedAnswersRepository.AddAsync(
                It.Is<SuccessedAnswer>(s =>
                    s.UserId == userId &&
                    s.AnswerId == answer.Id &&
                    s.IsSuccessed)),
            Times.Once);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_UserNotFound_ReturnsBadRequest()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var answerId = Guid.NewGuid();

        var command = new MarkAnswerSuccessedCommand(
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
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_AnswerNotFound_ReturnsNotFound()
    {
        // Arrange
        var answerId = Guid.NewGuid();

        var user = EndpointTestData.User();
        var userId =user.Id;

        var command = new MarkAnswerSuccessedCommand(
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
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_DeletedAnswer_ReturnsNotFound()
    {
        // Arrange
        var user = EndpointTestData.User();
        var userId =user.Id;


        var answer = EndpointTestData.Answer(
            userId: Guid.NewGuid());

        answer.Delete();

        var command = new MarkAnswerSuccessedCommand(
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
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_OwnAnswer_ReturnsBadRequest()
    {
        // Arrange

        var user = EndpointTestData.User();
        var userId =user.Id;
        var authorId = user.Id;


        var answer = EndpointTestData.Answer(
            userId: authorId);

        var success = EndpointTestData.SuccessedAnswerEntitiy(userId,answer.Id,true);

        var command = new MarkAnswerSuccessedCommand(
            answer.Id,
            authorId);

        _unitOfWorkMock
            .Setup(x => x.Users.GetByIdAsync(
                authorId,
                false))
            .ReturnsAsync(user);

        _unitOfWorkMock
            .Setup(x => x.Answers.GetByIdAsync(
                answer.Id,
                true,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(answer);
        _unitOfWorkMock
            .Setup(x => x.SuccessedAnswersRepository.AnswerMarkedByUser(user.Id,answer.Id))
            .ReturnsAsync(success);
            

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
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_AlreadyMarkedSuccessful_ReturnsSuccessWithoutSaving()
    {
        // Arrange
        var user = EndpointTestData.User();
        var userId =user.Id;


        var answer = EndpointTestData.Answer(
            userId: Guid.NewGuid());

        var existingMark = SuccessedAnswer.Create(
            userId,
            answer.Id,
            true);

        var command = new MarkAnswerSuccessedCommand(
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

        var originalSuccessCount = answer.SuccessCount;
        var originalUnsuccessCount = answer.UnsuccessCount;

        var handler = CreateHandler();

        // Act
        var response = await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        Assert.True(response.Succeeded);
        Assert.Equal(
            SystemMessages.ANSWER_ALREADY_MARKED_SUCCESSED,
            response.Message);

        Assert.Equal(
            originalSuccessCount,
            answer.SuccessCount);

        Assert.Equal(
            originalUnsuccessCount,
            answer.UnsuccessCount);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);

        _unitOfWorkMock.Verify(
            x => x.SuccessedAnswersRepository.AddAsync(
                It.IsAny<SuccessedAnswer>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_ExistingUnsuccessfulMark_SwitchesToSuccessful()
    {
        // Arrange
        var user = EndpointTestData.User();
        var userId =user.Id;


        var answer = EndpointTestData.Answer(
            userId: Guid.NewGuid());

        var existingMark = SuccessedAnswer.Create(
            userId,
            answer.Id,
            false);

        answer.MarkAsUnsuccessful();

        var command = new MarkAnswerSuccessedCommand(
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

        Assert.True(existingMark.IsSuccessed);
        Assert.Equal(1, answer.SuccessCount);
        Assert.Equal(0, answer.UnsuccessCount);
        _unitOfWorkMock.Verify(
            x => x.SuccessedAnswersRepository.AddAsync(
                It.IsAny<SuccessedAnswer>()),
            Times.Never);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_ValidRequest_ReturnsCorrectResponseData()
    {
        // Arrange
        var user = EndpointTestData.User();
        var userId =user.Id;

        var answer = EndpointTestData.Answer(
            userId: Guid.NewGuid());

        var command = new MarkAnswerSuccessedCommand(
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
            .ReturnsAsync((SuccessedAnswer?)null);
        SuccessedAnswer? createdMark = null;

        _unitOfWorkMock
            .Setup(x => x.SuccessedAnswersRepository.AddAsync(
                It.IsAny<SuccessedAnswer>(),
                It.IsAny<CancellationToken>()))
            .Callback<SuccessedAnswer, CancellationToken>((mark, _) =>
            {
                createdMark = mark;
            });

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

        Assert.NotNull(createdMark);

        Assert.Equal(
            createdMark!.Id,
            response.Data.SuccessRecordId);

        Assert.Equal(
            answer.SuccessCount,
            response.Data.NewSuccessCount);

        Assert.Equal(
            answer.UnsuccessCount,
            response.Data.NewUnsuccessCount);
    }

    private MarkAnswerAsSuccessedCommandHandler CreateHandler()
    {
        return new MarkAnswerAsSuccessedCommandHandler(
            _unitOfWorkMock.Object,
            _responseHandlerMock.Object);
    }
}