using Microsoft.EntityFrameworkCore;
using RestaurantApi.Data;
using RestaurantApi.Dtos;
using RestaurantApi.Models;

namespace RestaurantApi.Services;

public class MenuService(ApplicationDbContext db)
{
    // Baut die SQL-Abfrage schrittweise aus den optionalen Filterparametern zusammen
    public async Task<List<MenuItemDto>> GetAllAsync(
        string? q,
        string? category,
        decimal? minPrice,
        decimal? maxPrice,
        CancellationToken ct = default)
    {
        IQueryable<MenuItem> query = db.MenuItems.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            query = query.Where(m => m.Name.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            var cat = category.Trim().ToLower();
            query = query.Where(m => m.Category.ToLower() == cat);
        }

        if (minPrice.HasValue)
            query = query.Where(m => m.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(m => m.Price <= maxPrice.Value);

        return await query
            .OrderBy(m => m.Category)
            .ThenBy(m => m.Name)
            .Select(m => new MenuItemDto(m.Id, m.Name, m.Description, m.Category, m.Price, m.IsAvailable))
            .ToListAsync(ct);
    }

    public async Task<MenuItemDto?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await db.MenuItems
            .AsNoTracking()
            .Where(m => m.Id == id)
            .Select(m => new MenuItemDto(m.Id, m.Name, m.Description, m.Category, m.Price, m.IsAvailable))
            .FirstOrDefaultAsync(ct);

    public async Task<MenuItemDto> CreateAsync(CreateMenuItemDto dto, CancellationToken ct = default)
    {
        var item = new MenuItem
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim(),
            Category = dto.Category.Trim(),
            Price = dto.Price,
            IsAvailable = dto.IsAvailable
        };

        db.MenuItems.Add(item);
        await db.SaveChangesAsync(ct);

        return new MenuItemDto(item.Id, item.Name, item.Description, item.Category, item.Price, item.IsAvailable);
    }

    public async Task<MenuItemDto?> UpdateAsync(Guid id, UpdateMenuItemDto dto, CancellationToken ct = default)
    {
        var item = await db.MenuItems.FindAsync([id], ct);
        if (item is null)
            return null;

        item.Name = dto.Name.Trim();
        item.Description = dto.Description?.Trim();
        item.Category = dto.Category.Trim();
        item.Price = dto.Price;
        item.IsAvailable = dto.IsAvailable;

        await db.SaveChangesAsync(ct);

        return new MenuItemDto(item.Id, item.Name, item.Description, item.Category, item.Price, item.IsAvailable);
    }

    // Prüft vor dem Löschen, ob der Artikel in bestehenden Bestellungen verwendet wird
    public async Task<(bool Found, bool InUse)> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var item = await db.MenuItems.FindAsync([id], ct);
        if (item is null)
            return (false, false);

        var isReferenced = await db.OrderItems.AnyAsync(i => i.MenuItemId == id, ct);
        if (isReferenced)
            return (true, true);

        db.MenuItems.Remove(item);
        await db.SaveChangesAsync(ct);
        return (true, false);
    }
}
