using Microsoft.EntityFrameworkCore;
using RestaurantApi.Models;

namespace RestaurantApi.Data;

public static class DbSeeder
{
    // Legt einmalig 9 Start-Artikel an, falls die Speisekarte noch leer ist
    public static async Task SeedAsync(ApplicationDbContext db, CancellationToken ct = default)
    {
        if (await db.MenuItems.AnyAsync(ct))
            return;

        db.MenuItems.AddRange(
            new MenuItem { Name = "Margherita", Description = "Tomatensauce, Mozzarella, Basilikum", Category = "Pizza", Price = 9.50m },
            new MenuItem { Name = "Salami", Description = "Tomatensauce, Mozzarella, Salami", Category = "Pizza", Price = 11.00m },
            new MenuItem { Name = "Funghi", Description = "Tomatensauce, Mozzarella, Champignons", Category = "Pizza", Price = 10.50m },
            new MenuItem { Name = "Spaghetti Bolognese", Description = "Hausgemachte Fleischsauce", Category = "Pasta", Price = 11.50m },
            new MenuItem { Name = "Penne Arrabbiata", Description = "Scharfe Tomatensauce, Knoblauch", Category = "Pasta", Price = 10.00m },
            new MenuItem { Name = "Caesar Salad", Description = "Römersalat, Parmesan, Croutons", Category = "Salat", Price = 8.90m },
            new MenuItem { Name = "Bruschetta", Description = "Geröstetes Brot, Tomaten, Basilikum", Category = "Vorspeise", Price = 6.50m },
            new MenuItem { Name = "Tiramisu", Description = "Mascarpone, Espresso, Kakao", Category = "Dessert", Price = 6.00m },
            new MenuItem { Name = "Hauslimonade", Description = "Zitrone, Minze, 0.4l", Category = "Getränk", Price = 3.90m }
        );

        await db.SaveChangesAsync(ct);
    }
}
