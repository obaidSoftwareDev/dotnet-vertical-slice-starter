using FluentValidation;
using Microsoft.EntityFrameworkCore;
using SliceStarter.Api.Infrastructure;

namespace SliceStarter.Api.Features.Tasks;

public static class UpdateTask
{
    public sealed record Command(string Title, string? Description, bool Completed, Guid Version);
    public sealed class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(160);
            RuleFor(x => x.Description).MaximumLength(2000);
            RuleFor(x => x.Version).NotEmpty();
        }
    }

    public sealed class Handler(StarterDb db)
    {
        public async Task<IResult> Execute(Guid id, Command command, CancellationToken ct)
        {
            var item = await db.Tasks.SingleOrDefaultAsync(x => x.Id == id, ct);
            if (item is null) return Results.NotFound();
            if (item.Version != command.Version) return Conflict();
            item.Title = command.Title.Trim();
            item.Description = command.Description?.Trim();
            item.Completed = command.Completed;
            item.Version = Guid.NewGuid();
            try { await db.SaveChangesAsync(ct); }
            catch (DbUpdateConcurrencyException) { return Conflict(); }
            return Results.Ok(TaskView.From(item));
        }

        private static IResult Conflict() => Results.Problem(
            statusCode: 409, title: "Task changed", detail: "Reload the task and retry with its current version.");
    }

    public static void Map(RouteGroupBuilder group) => group.MapPut("/{id:guid}", async (
        Guid id, Command command, Handler handler, IValidator<Command> validator, CancellationToken ct) =>
    {
        var invalid = await CommandValidation.Validate(command, validator, ct);
        return invalid ?? await handler.Execute(id, command, ct);
    }).WithName("UpdateTask").Produces<TaskView>().ProducesValidationProblem()
        .ProducesProblem(404).ProducesProblem(409);
}
