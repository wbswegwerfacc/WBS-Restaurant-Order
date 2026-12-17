using Microsoft.EntityFrameworkCore;
using RestaurantApi.Data;
using RestaurantApi.Dtos;

namespace RestaurantApi.Services;

public class ReportService(ApplicationDbContext db)
{
    public async Task<DailyReportDto> GetDailyReportAsync(DateOnly date, CancellationToken ct = default)
    {
        // UTC-Zeitfenster [00:00, nächster Tag 00:00) für den gewählten Tag
        var start = new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
        var end = start.AddDays(1);

        // Anzahl Bestellungen und Gesamtumsatz direkt in SQLite aggregieren (Cast auf double für SQLite SUM)
        var summary = await db.Orders
            .AsNoTracking()
            .Where(o => o.CreatedAt >= start && o.CreatedAt < end)
            .GroupBy(_ => 1)
            .Select(g => new
            {
                OrderCount = g.Count(),
                TotalRevenue = g.Sum(o => (double)o.TotalAmount)
            })
            .FirstOrDefaultAsync(ct);

        // Top-3-Artikel nach verkaufter Gesamtmenge direkt per GROUP BY / ORDER BY / LIMIT in SQLite ermitteln
        var topItems = await db.OrderItems
            .AsNoTracking()
            .Where(i => i.Order.CreatedAt >= start && i.Order.CreatedAt < end)
            .GroupBy(i => new { i.MenuItemId, i.MenuItem.Name })
            .OrderByDescending(g => g.Sum(x => x.Quantity))
            .Take(3)
            .Select(g => new TopItemDto(
                g.Key.MenuItemId,
                g.Key.Name,
                g.Sum(x => x.Quantity)))
            .ToListAsync(ct);

        return new DailyReportDto(
            date,
            summary?.OrderCount ?? 0,
            Math.Round((decimal)(summary?.TotalRevenue ?? 0.0), 2),
            topItems);
    }
}
