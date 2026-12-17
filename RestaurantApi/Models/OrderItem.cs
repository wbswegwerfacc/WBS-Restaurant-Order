namespace RestaurantApi.Models;

// Datenbank-Entität für eine einzelne Bestellposition
public class OrderItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public Guid MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; } = null!;
    public int Quantity { get; set; }

    // Kopie des Artikelpreises zum Bestellzeitpunkt, damit spätere Preisänderungen alte Bestellungen nicht verfälschen
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}
