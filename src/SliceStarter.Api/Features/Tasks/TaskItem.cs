namespace SliceStarter.Api.Features.Tasks;

public sealed class TaskItem
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Title { get; set; }
    public string? Description { get; set; }
    public bool Completed { get; set; }
    // Align to milliseconds so the created response matches the persisted timestamp.
    public DateTimeOffset CreatedAt { get; init; } =
        DateTimeOffset.FromUnixTimeMilliseconds(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
    public Guid Version { get; set; } = Guid.NewGuid();
}
