using FluentValidation;

namespace SliceStarter.Api.Infrastructure;

public static class CommandValidation
{
    public static async Task<IResult?> Validate<T>(T request, IValidator<T> validator,
        CancellationToken cancellationToken)
    {
        var result = await validator.ValidateAsync(request, cancellationToken);
        if (result.IsValid) return null;
        return Results.ValidationProblem(result.Errors.GroupBy(x => x.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(x => x.ErrorMessage).Distinct().ToArray()));
    }
}
