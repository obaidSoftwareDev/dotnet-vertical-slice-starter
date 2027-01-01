using FluentValidation;
using SliceStarter.Api.Infrastructure;

namespace SliceStarter.Api.Features.Tasks;

public static class CreateTask
{
    public sealed record Command(string Title, string? Description);
    public sealed class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(160);
            RuleFor(x => x.Description).MaximumLength(2000);
        }
    }

    public sealed class Handler(StarterDb db)
    {
        public async Task<TaskView> Execute(Command request, CancellationToken cancellationToken)
        {
            var item = new TaskItem { Title = request.Title.Trim(), Description = request.Description?.Trim() };
            db.Tasks.Add(item);
            await db.SaveChangesAsync(cancellationToken);
            return TaskView.From(item);
        }
    }

    public static void Map(RouteGroupBuilder group) => group.MapPost("", async (
        Command command, Handler handler, IValidator<Command> validator, CancellationToken ct) =>
    {
        var invalid = await CommandValidation.Validate(command, validator, ct);
        if (invalid is not null) return invalid;
        var item = await handler.Execute(command, ct);
        return Results.CreatedAtRoute("GetTask", new { id = item.Id }, item);
    }).WithName("CreateTask").Produces<TaskView>(201).ProducesValidationProblem();
}
