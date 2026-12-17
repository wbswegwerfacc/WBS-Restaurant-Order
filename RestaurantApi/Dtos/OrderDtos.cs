using System.ComponentModel.DataAnnotations;

namespace RestaurantApi.Dtos;

// Client sendet nur ID und Menge; Preise werden ausschließlich serverseitig aus der Datenbank berechnet
public record CreateOrderItemDto(
    [property: Required] Guid MenuItemId,
    [property: Range(1, 100)] int Quantity);

public record CreateOrderDto(
    [property: Required, MinLength(1)] List<CreateOrderItemDto> Items);

public record OrderSummaryDto(
    Guid Id,
    DateTimeOffset CreatedAt,
    int ItemCount,
    decimal TotalAmount);

public record OrderItemDto(
    Guid MenuItemId,
    string MenuItemName,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal);

public record OrderDetailDto(
    Guid Id,
    DateTimeOffset CreatedAt,
    decimal TotalAmount,
    List<OrderItemDto> Items);
