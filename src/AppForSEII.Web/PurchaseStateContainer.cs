using AppForSEII.Web.API;

namespace AppForSEII.Web;

/// <summary>
/// Holds a user's selected purchase items for the lifetime of their Blazor circuit.
/// </summary>
public class PurchaseStateContainer
{
    public List<ItemsForPurchaseDTO> SelectedItems { get; private set; } = new();

    public int SelectedCount => SelectedItems.Count;

    // At this stage, each selected item contributes one unit. The next purchase step
    // can collect the final quantity and recalculate the total.
    public decimal TotalPrice => SelectedItems.Sum(item => Convert.ToDecimal(item.Price));

    public bool AddItem(ItemsForPurchaseDTO item)
    {
        if (SelectedItems.Any(selected => selected.Id == item.Id))
            return false;

        SelectedItems.Add(item);
        return true;
    }

    public void RemoveItem(int itemId)
    {
        SelectedItems.RemoveAll(item => item.Id == itemId);
    }

    public void ClearCart()
    {
        SelectedItems.Clear();
    }
}
