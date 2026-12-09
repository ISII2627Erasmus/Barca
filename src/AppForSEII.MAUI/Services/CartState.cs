using AppForSEII.MAUI.Models;

namespace AppForSEII.MAUI.Services;

public class CartLine
{
    public ItemsForPurchaseDTO Item { get; init; } = null!;
    public int Quantity { get; set; }
    public decimal LineTotal => Item.Price * Quantity;
}

public class CartState
{
    public List<CartLine> Lines { get; } = new();

    public event Action? OnChange;

    public int Count => Lines.Sum(l => l.Quantity);

    public decimal Subtotal => Lines.Sum(l => l.LineTotal);

    public void Add(ItemsForPurchaseDTO item, int quantity)
    {
        var line = Lines.FirstOrDefault(l => l.Item.Id == item.Id);
        if (line == null)
            Lines.Add(new CartLine { Item = item, Quantity = 0 });

        line = Lines.First(l => l.Item.Id == item.Id);
        // Never more than the stock the API says is available.
        line.Quantity = Math.Min(line.Quantity + quantity, item.QuantityAvailableForPurchase);
        OnChange?.Invoke();
    }

    public void Remove(int itemId)
    {
        Lines.RemoveAll(l => l.Item.Id == itemId);
        OnChange?.Invoke();
    }

    public void Clear()
    {
        Lines.Clear();
        OnChange?.Invoke();
    }
}
