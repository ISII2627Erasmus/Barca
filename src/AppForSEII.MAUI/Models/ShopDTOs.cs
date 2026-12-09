namespace AppForSEII.MAUI.Models;

public class ItemsForPurchaseDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int? RecommendedAge { get; set; }
    // The API sends enums as strings ("Male", "Female").
    public string? Gender { get; set; }
    public string? Size { get; set; }
    public string SportName { get; set; } = string.Empty;
    public int QuantityAvailableForPurchase { get; set; }
}

public class PurchaseItemDTO
{
    public int ItemId { get; set; }
    public int Quantity { get; set; }
}

public class PurchaseForCreateDTO
{
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Province { get; set; } = string.Empty;
    public string CreditCardNumber { get; set; } = string.Empty;
    public string CCV { get; set; } = string.Empty;
    public string ExpirationDate { get; set; } = string.Empty;
    public List<PurchaseItemDTO> PurchaseItems { get; set; } = new();
    public string CustomerUserName { get; set; } = string.Empty;
    public string? PurchaseDescription { get; set; }
    public bool Wrapped { get; set; }
}

public class PurchaseDetailDTO
{
    public int Id { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal TotalPrice { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerSurname { get; set; }
}
