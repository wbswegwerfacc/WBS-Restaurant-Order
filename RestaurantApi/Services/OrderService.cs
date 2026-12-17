using Microsoft.EntityFrameworkCore;
using RestaurantApi.Data;
using RestaurantApi.Dtos;
using RestaurantApi.Models;

namespace RestaurantApi.Services;

public class OrderService(ApplicationDbContext db)
{
    public async Task<(OrderDetailDto? Order, string? Error)> CreateAsync(
        CreateOrderDto dto,
        CancellationToken ct = default)
    {
        // Doppelte Artikel-IDs innerhalb derselben Bestellung zusammenfassen
        var requested = dto.Items
            .GroupBy(i => i.MenuItemId)
            .Select(g => new { MenuItemId = g.Key, Quantity = g.Sum(x => x.Quantity) })
            .ToList();

        // Alle angefragten Menü-Artikel in einer Abfrage laden und Existenz prüfen
        var ids = requested.Select(r => r.MenuItemId).ToList();
        var menuItems = await db.MenuItems
            .AsNoTracking()
            .Where(m => ids.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, ct);

        var missing = ids.Where(id => !menuItems.ContainsKey(id)).ToList();
        if (missing.Count > 0)
            return (null, $"Menu item(s) not found: {string.Join(", ", missing)}");

        // Preise und Summen ausschließlich serverseitig aus der DB berechnen (Preishistorie in UnitPrice sichern)
        var order = new Order();
        foreach (var entry in requested)
        {
            var menuItem = menuItems[entry.MenuItemId];
            var lineTotal = menuItem.Price * entry.Quantity;
            order.Items.Add(new OrderItem
            {
                MenuItemId = menuItem.Id,
                Quantity = entry.Quantity,
                UnitPrice = menuItem.Price,
                LineTotal = lineTotal
            });
        }

        order.TotalAmount = order.Items.Sum(i => i.LineTotal);

        // Bestellung und alle Positionen gemeinsam in einer Transaktion speichern
        db.Orders.Add(order);
        await db.SaveChangesAsync(ct);

        var detail = new OrderDetailDto(
            order.Id,
            order.CreatedAt,
            order.TotalAmount,
            order.Items.Select(i => new OrderItemDto(
                i.MenuItemId,
                menuItems[i.MenuItemId].Name,
                i.Quantity,
                i.UnitPrice,
                i.LineTotal)).ToList());

        return (detail, null);
    }

    // Projektion direkt in der Datenbank in kompakte Bestellübersichten
    public async Task<List<OrderSummaryDto>> GetAllAsync(CancellationToken ct = default) =>
        await db.Orders
            .AsNoTracking()
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrderSummaryDto(
                o.Id,
                o.CreatedAt,
                o.Items.Sum(i => i.Quantity),
                o.TotalAmount))
            .ToListAsync(ct);

    // Projektion der vollständigen Bestellung inkl. Artikelnamen und Preisen
    public async Task<OrderDetailDto?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await db.Orders
            .AsNoTracking()
            .Where(o => o.Id == id)
            .Select(o => new OrderDetailDto(
                o.Id,
                o.CreatedAt,
                o.TotalAmount,
                o.Items.Select(i => new OrderItemDto(
                    i.MenuItemId,
                    i.MenuItem.Name,
                    i.Quantity,
                    i.UnitPrice,
                    i.LineTotal)).ToList()))
            .FirstOrDefaultAsync(ct);
}
