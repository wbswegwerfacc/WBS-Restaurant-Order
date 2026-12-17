using System.ComponentModel.DataAnnotations;

namespace RestaurantApi.Dtos;

// DTOs trennen die API-Schnittstelle vom Datenbankmodell; DataAnnotations werden via AddValidation() automatisch geprüft
public record MenuItemDto(
    Guid Id,
    string Name,
    string? Description,
    string Category,
    decimal Price,
    bool IsAvailable);

public record CreateMenuItemDto(
    [property: Required, StringLength(100, MinimumLength = 1)] string Name,
    [property: StringLength(300)] string? Description,
    [property: Required, StringLength(50, MinimumLength = 1)] string Category,
    [property: Range(0.01, 10000)] decimal Price,
    bool IsAvailable = true);

public record UpdateMenuItemDto(
    [property: Required, StringLength(100, MinimumLength = 1)] string Name,
    [property: StringLength(300)] string? Description,
    [property: Required, StringLength(50, MinimumLength = 1)] string Category,
    [property: Range(0.01, 10000)] decimal Price,
    bool IsAvailable = true);
