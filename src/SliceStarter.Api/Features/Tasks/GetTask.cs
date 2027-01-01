using Microsoft.EntityFrameworkCore;
using SliceStarter.Api.Infrastructure;

namespace SliceStarter.Api.Features.Tasks;

public static class GetTask
{
    public sealed class Handler(StarterDb db)
    {
        public Task<TaskView?> Execute(Guid id, CancellationToken ct) =>
            db.Tasks.AsNoTracking().Where(x => x.Id == id)
                .Select(x => new TaskView(x.Id, x.Title, x.Description, x.Completed, x.CreatedAt, x.Version))
                .SingleOrDefaultAsync(ct);
    }

    public static void Map(RouteGroupBuilder group) => group.MapGet("/{id:guid}", async (
        Guid id, Handler handler, CancellationToken ct) =>
    {
        var item = await handler.Execute(id, ct);
        return item is null ? Results.NotFound() : Results.Ok(item);
    }).WithName("GetTask").Produces<TaskView>().ProducesProblem(404);
}
