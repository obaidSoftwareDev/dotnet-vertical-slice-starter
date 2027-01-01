using Microsoft.EntityFrameworkCore;
using SliceStarter.Api.Infrastructure;

namespace SliceStarter.Api.Features.Tasks;

public static class ListTasks
{
    public sealed record Page(int PageNumber, int PageSize, int Total, IReadOnlyList<TaskView> Items);
    public sealed class Handler(StarterDb db)
    {
        public async Task<Page> Execute(int page, int size, bool? completed, CancellationToken ct)
        {
            var query = db.Tasks.AsNoTracking();
            if (completed.HasValue) query = query.Where(x => x.Completed == completed.Value);
            var total = await query.CountAsync(ct);
            var items = await query.OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id)
                .Skip((page - 1) * size).Take(size)
                .Select(x => new TaskView(x.Id, x.Title, x.Description, x.Completed, x.CreatedAt, x.Version))
                .ToListAsync(ct);
            return new Page(page, size, total, items);
        }
    }

    public static void Map(RouteGroupBuilder group) => group.MapGet("", async (
        int? page, int? size, bool? completed, Handler handler, CancellationToken ct) =>
    {
        var p = page ?? 1;
        var s = size ?? 25;
        if (p < 1 || p > 100_000 || s < 1 || s > 100)
            return Results.ValidationProblem(new Dictionary<string, string[]> {
                ["pagination"] = ["Page must be 1–100000 and size must be 1–100."]
            });
        return Results.Ok(await handler.Execute(p, s, completed, ct));
    }).WithName("ListTasks").Produces<Page>().ProducesValidationProblem();
}
