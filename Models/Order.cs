// =====================================================
// MODELLER FÖR ORDERSYSTEM - SPARAR KÖP I DATABASEN
// =====================================================
using CustomUserManagement.Areas.Identity.Data;
namespace CustomUserManagement.Models
{
    // Huvudorder - en kund kan ha många order (1-n relation)
    public class Order
    {
        public int Id { get; set; }                    // Primärnyckel, auto-genereras av EF Core

        // Kunduppgifter från checkout-formuläret
        public string CustomerName { get; set; } = string.Empty;  // Kundens fulla namn
        public string Address { get; set; } = string.Empty;       // Leveransadress
        public string City { get; set; } = string.Empty;          // Stad
        public string ZipCode { get; set; } = string.Empty;       // Postnummer

        public decimal TotalAmount { get; set; }     // Totalbelopp för hela ordern (kr)
        public DateTime OrderDate { get; set; } = DateTime.Now;  // När ordern skapades

        public string UserId { get; set; } = string.Empty;
        public string ApplicationUser User { get; set; } = null!;

        // Lista med alla produkter i denna order (1-n relation)
        public List<OrderItem> OrderItems { get; set; } = new(); // Orderdetaljer
}

    // En rad i en order - kopplar produkt till order
    public class OrderItem
    {
        public int Id { get; set; }                    // Primärnyckel för denna order-rad

        public int OrderId { get; set; }               // Foreign key till Order-tabellen
        public Order Order { get; set; } = null!;      // Navigation property tillbaka till Order

        // Produktinformation (kopieras från CartItem när order skapas)
        public int ProductId { get; set; }             // Original produkt-ID
        public string ProductName { get; set; } = string.Empty;  // Produktnamn vid köptillfället
        public decimal Price { get; set; }             // Pris vid köptillfället (kan ändras senare)
        public int Quantity { get; set; }              // Antal av produkten
    }
}
