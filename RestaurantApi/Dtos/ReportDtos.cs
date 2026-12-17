namespace RestaurantApi.Dtos;

public record TopItemDto(
    Guid MenuItemId,
    string Name,
    int TotalQuantity);

public record DailyReportDto(
    DateOnly Date,
    int OrderCount,
    decimal TotalRevenue,
    List<TopItemDto> TopItems);
