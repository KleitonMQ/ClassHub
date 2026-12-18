using ClassHub.Application.Behaviors;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace ClassHub.Application.Tests.Behaviors;

public class ValidationBehaviorTests
{
    [Fact]
    public async Task Handle_WithoutValidators_ShouldCallNextAndReturnResponse()
    {
        var behavior = new ValidationBehavior<SampleRequest, int>([]);
        var nextCalls = 0;
        RequestHandlerDelegate<int> next = _ =>
        {
            nextCalls++;
            return Task.FromResult(42);
        };

        var result = await behavior.Handle(
            new SampleRequest("valid"),
            next,
            CancellationToken.None);

        Assert.Equal(42, result);
        Assert.Equal(1, nextCalls);
    }

    [Fact]
    public async Task Handle_WithValidRequest_ShouldCallNextOnce()
    {
        var validator = new InlineValidator<SampleRequest>();
        validator.RuleFor(x => x.Value).NotEmpty();
        var behavior = new ValidationBehavior<SampleRequest, int>([validator]);
        var nextCalls = 0;
        RequestHandlerDelegate<int> next = _ =>
        {
            nextCalls++;
            return Task.FromResult(7);
        };

        var result = await behavior.Handle(
            new SampleRequest("valid"),
            next,
            CancellationToken.None);

        Assert.Equal(7, result);
        Assert.Equal(1, nextCalls);
    }

    [Fact]
    public async Task Handle_WithMultipleValidationFailures_ShouldAggregateErrorsAndSkipNext()
    {
        var firstValidator = new InlineValidator<SampleRequest>();
        firstValidator.RuleFor(x => x.Value)
            .Must(_ => false)
            .WithMessage("Falha do primeiro validator.");

        var secondValidator = new InlineValidator<SampleRequest>();
        secondValidator.RuleFor(x => x.Value)
            .Must(_ => false)
            .WithMessage("Falha do segundo validator.");

        var behavior = new ValidationBehavior<SampleRequest, int>(
            [firstValidator, secondValidator]);
        var nextCalls = 0;
        RequestHandlerDelegate<int> next = _ =>
        {
            nextCalls++;
            return Task.FromResult(0);
        };

        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => behavior.Handle(
                new SampleRequest("invalid"),
                next,
                CancellationToken.None));

        Assert.Equal(2, exception.Errors.Count());
        Assert.Contains(exception.Errors, x => x.ErrorMessage == "Falha do primeiro validator.");
        Assert.Contains(exception.Errors, x => x.ErrorMessage == "Falha do segundo validator.");
        Assert.Equal(0, nextCalls);
    }

    [Fact]
    public async Task Handle_ShouldPassCancellationTokenToValidatorsAndNext()
    {
        using var cancellationSource = new CancellationTokenSource();
        var expectedToken = cancellationSource.Token;
        CancellationToken validatorToken = default;

        var validator = new InlineValidator<SampleRequest>();
        validator.RuleFor(x => x.Value)
            .MustAsync((_, token) =>
            {
                validatorToken = token;
                return Task.FromResult(true);
            });

        var behavior = new ValidationBehavior<SampleRequest, CancellationToken>(
            [validator]);
        var nextToken = default(CancellationToken);
        RequestHandlerDelegate<CancellationToken> next = token =>
        {
            nextToken = token;
            return Task.FromResult(token);
        };

        var result = await behavior.Handle(
            new SampleRequest("valid"),
            next,
            expectedToken);

        Assert.Equal(expectedToken, validatorToken);
        Assert.Equal(expectedToken, nextToken);
        Assert.Equal(expectedToken, result);
    }

    private sealed record SampleRequest(string Value);
}
