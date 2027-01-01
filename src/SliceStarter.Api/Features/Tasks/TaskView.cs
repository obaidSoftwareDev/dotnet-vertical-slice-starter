namespace SliceStarter.Api.Features.Tasks;

public sealed record TaskView(Guid Id, string Title, string? Description, bool Completed,
    DateTimeOffset CreatedAt, Guid Version)
{
    public static TaskView From(TaskItem item) =>
        new(item.Id, item.Title, item.Description, item.Completed, item.CreatedAt, item.Version);
}
