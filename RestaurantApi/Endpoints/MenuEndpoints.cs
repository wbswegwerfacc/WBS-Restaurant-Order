using RestaurantApi.Dtos;
using RestaurantApi.Services;

namespace RestaurantApi.Endpoints;

public static class MenuEndpoints
{
    public static IEndpointRouteBuilder MapMenuEndpoints(this IEndpointRouteBuilder app)
    {
        // Gruppiert alle Menü-Routen unter /menu mit eigenem OpenAPI-Tag
        var group = app.MapGroup("/menu").WithTags("Menu");

        group.MapGet("/", async (
            string? q,
            string? category,
            decimal? minPrice,
            decimal? maxPrice,
            MenuService service,
            CancellationToken ct) =>
        {
            var items = await service.GetAllAsync(q, category, minPrice, maxPrice, ct);
            return Results.Ok(items);
        })
        .WithName("GetMenu")
        .WithSummary("List menu items with optional search and filter parameters")
        .Produces<List<MenuItemDto>>(StatusCodes.Status200OK);

        // Route-Constraint {id:guid} blockiert ungültige IDs bereits vor dem Handler
        group.MapGet("/{id:guid}", async (Guid id, MenuService service, CancellationToken ct) =>
        {
            var item = await service.GetByIdAsync(id, ct);
            return item is null
                ? Results.Problem(title: "Menu item not found", statusCode: StatusCodes.Status404NotFound)
                : Results.Ok(item);
        })
        .WithName("GetMenuItem")
        .WithSummary("Get a single menu item by ID")
        .Produces<MenuItemDto>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateMenuItemDto dto, MenuService service, CancellationToken ct) =>
        {
            var created = await service.CreateAsync(dto, ct);
            return Results.Created($"/menu/{created.Id}", created);
        })
        .WithName("CreateMenuItem")
        .WithSummary("Create a new menu item")
        .Produces<MenuItemDto>(StatusCodes.Status201Created)
        .ProducesValidationProblem();

        group.MapPut("/{id:guid}", async (Guid id, UpdateMenuItemDto dto, MenuService service, CancellationToken ct) =>
        {
            var updated = await service.UpdateAsync(id, dto, ct);
            return updated is null
                ? Results.Problem(title: "Menu item not found", statusCode: StatusCodes.Status404NotFound)
                : Results.Ok(updated);
        })
        .WithName("UpdateMenuItem")
        .WithSummary("Update an existing menu item")
        .Produces<MenuItemDto>(StatusCodes.Status200OK)
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapDelete("/{id:guid}", async (Guid id, MenuService service, CancellationToken ct) =>
        {
            var (found, inUse) = await service.DeleteAsync(id, ct);
            if (!found)
                return Results.Problem(title: "Menu item not found", statusCode: StatusCodes.Status404NotFound);
            if (inUse)
                return Results.Problem(title: "Menu item is referenced by existing orders", statusCode: StatusCodes.Status400BadRequest);

            return Results.NoContent();
        })
        .WithName("DeleteMenuItem")
        .WithSummary("Delete a menu item by ID")
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }
}
