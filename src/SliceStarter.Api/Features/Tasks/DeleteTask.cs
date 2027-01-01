using Microsoft.EntityFrameworkCore;
using SliceStarter.Api.Infrastructure;

namespace SliceStarter.Api.Features.Tasks;

public static class DeleteTask
{
    public sealed class Handler(StarterDb db)
    {
        public async Task<IResult> Execute(Guid id, Guid version, CancellationToken ct)
        {
            var item = await db.Tasks.SingleOrDefaultAsync(x => x.Id == id, ct);
            if (item is null) return Results.NotFound();
            if (item.Version != version) return Conflict();
            db.Tasks.Remove(item);
            try { await db.SaveChangesAsync(ct); }
            catch (DbUpdateConcurrencyException) { return Conflict(); }
            return Results.NoContent();
        }

        private static IResult Conflict() => Results.Problem(
            statusCode: 409, title: "Task changed", detail: "Reload the task before deleting it.");
    }

    public static void Map(RouteGroupBuilder group) => group.MapDelete("/{id:guid}", (
        Guid id, Guid version, Handler handler, CancellationToken ct) => handler.Execute(id, version, ct))
        .WithName("DeleteTask").Produces(204).ProducesProblem(404).ProducesProblem(409);
}
