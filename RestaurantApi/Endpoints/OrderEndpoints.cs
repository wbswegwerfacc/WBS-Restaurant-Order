using RestaurantApi.Dtos;
using RestaurantApi.Services;

namespace RestaurantApi.Endpoints;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        // Gruppiert alle Bestell-Routen unter /orders
        var group = app.MapGroup("/orders").WithTags("Orders");

        group.MapGet("/", async (OrderService service, CancellationToken ct) =>
            Results.Ok(await service.GetAllAsync(ct)))
            .WithName("GetOrders")
            .WithSummary("List all orders as summaries")
            .Produces<List<OrderSummaryDto>>(StatusCodes.Status200OK);

        group.MapGet("/{id:guid}", async (Guid id, OrderService service, CancellationToken ct) =>
        {
            var order = await service.GetByIdAsync(id, ct);
            return order is null
                ? Results.Problem(title: "Order not found", statusCode: StatusCodes.Status404NotFound)
                : Results.Ok(order);
        })
        .WithName("GetOrder")
        .WithSummary("Get full order details by ID")
        .Produces<OrderDetailDto>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateOrderDto dto, OrderService service, CancellationToken ct) =>
        {
            var (order, error) = await service.CreateAsync(dto, ct);
            if (error is not null)
                return Results.Problem(title: "Invalid order", detail: error, statusCode: StatusCodes.Status400BadRequest);

            return Results.Created($"/orders/{order!.Id}", order);
        })
        .WithName("CreateOrder")
        .WithSummary("Create a new order from menu items and quantities")
        .Produces<OrderDetailDto>(StatusCodes.Status201Created)
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status400BadRequest);

        return app;
    }
}
