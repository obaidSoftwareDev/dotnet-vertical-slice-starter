using FluentValidation;

namespace SliceStarter.Api.Features.Tasks;

public static class TaskSlices
{
    public static IServiceCollection AddTaskSlices(this IServiceCollection services)
    {
        services.AddScoped<CreateTask.Handler>();
        services.AddScoped<IValidator<CreateTask.Command>, CreateTask.Validator>();
        services.AddScoped<ListTasks.Handler>();
        services.AddScoped<GetTask.Handler>();
        services.AddScoped<UpdateTask.Handler>();
        services.AddScoped<IValidator<UpdateTask.Command>, UpdateTask.Validator>();
        services.AddScoped<DeleteTask.Handler>();
        return services;
    }

    public static IEndpointRouteBuilder MapTaskSlices(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/tasks").WithTags("Tasks");
        CreateTask.Map(group);
        ListTasks.Map(group);
        GetTask.Map(group);
        UpdateTask.Map(group);
        DeleteTask.Map(group);
        return endpoints;
    }
}
