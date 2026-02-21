using MediatR;
using NearMiss.Reporting.Features.Categories.Commands;
using NearMiss.Reporting.Features.Categories.DTOs;
using NearMiss.Reporting.Features.Categories.Queries;

namespace NearMiss.Reporting.Features.Categories.API;

public static class CategoryEndpoints
{
    public static void MapCategoryEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/categories").WithTags("Categories");

        g.MapGet("/", async (IMediator m, CancellationToken ct) =>
            Results.Ok(await m.Send(new GetAllCategoriesQuery(), ct)))
            .WithName("GetAllCategories");

        g.MapGet("/active", async (IMediator m, CancellationToken ct) =>
            Results.Ok(await m.Send(new GetActiveCategoriesQuery(), ct)))
            .WithName("GetActiveCategories");

        g.MapGet("/{id:guid}", async (Guid id, IMediator m, CancellationToken ct) =>
        {
            var result = await m.Send(new GetCategoryByIdQuery { Id = id }, ct);
            return result is null ? Results.NotFound() : Results.Ok(result);
        }).WithName("GetCategoryById");

        g.MapPost("/", async (CreateCategoryRequest r, IMediator m, CancellationToken ct) =>
        {
            var result = await m.Send(new CreateCategoryCommand { Name = r.Name, Description = r.Description, Color = r.Color, Icon = r.Icon, DisplayOrder = r.DisplayOrder }, ct);
            return Results.Created($"/api/categories/{result.Id}", result);
        }).WithName("CreateCategory");

        g.MapDelete("/{id:guid}", async (Guid id, IMediator m, CancellationToken ct) =>
        {
            await m.Send(new DeleteCategoryCommand { Id = id }, ct);
            return Results.NoContent();
        }).WithName("DeleteCategory");
    }
}
