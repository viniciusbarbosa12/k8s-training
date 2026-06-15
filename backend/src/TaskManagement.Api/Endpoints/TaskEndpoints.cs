using TaskManagement.Application.Models;
using TaskManagement.Application.Services;

namespace TaskManagement.Api.Endpoints;

public static class TaskEndpoints
{
    public static RouteGroupBuilder MapTaskEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/tasks")
            .WithTags("Tasks");

        group.MapGet("", async (ITaskService taskService, CancellationToken cancellationToken) =>
        {
            var tasks = await taskService.GetAllAsync(cancellationToken);

            return Results.Ok(tasks);
        });

        group.MapGet("/{id:guid}", async (
            Guid id,
            ITaskService taskService,
            CancellationToken cancellationToken) =>
        {
            var task = await taskService.GetByIdAsync(id, cancellationToken);

            return task is null ? Results.NotFound() : Results.Ok(task);
        });

        group.MapPost("", async (
            CreateTaskRequest request,
            ITaskService taskService,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var task = await taskService.CreateAsync(request, cancellationToken);

                return Results.Created($"/tasks/{task.Id}", task);
            }
            catch (ArgumentException exception)
            {
                return Results.BadRequest(new { error = exception.Message });
            }
        });

        group.MapDelete("/{id:guid}", async (
            Guid id,
            ITaskService taskService,
            CancellationToken cancellationToken) =>
        {
            var deleted = await taskService.DeleteAsync(id, cancellationToken);

            return deleted ? Results.NoContent() : Results.NotFound();
        });

        return group;
    }
}
