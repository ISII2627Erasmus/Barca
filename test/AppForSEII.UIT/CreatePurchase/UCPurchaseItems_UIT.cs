using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.PurchaseItems;

public class UCPurchaseItems_UIT : UC_UIT
{
    private readonly ListItemsForPurchase_PO _listItemsForPurchase;

    public UCPurchaseItems_UIT(ITestOutputHelper output) : base(output)
    {
        _listItemsForPurchase = new ListItemsForPurchase_PO(_driver, output);
    }

    private void Precondition_perform_login()
    {
        Perform_login("petra@alu.uclm.es", "Password1234%");
    }

    private void InitialStepsForPurchaseItems_UIT()
    {
        Precondition_perform_login();

        // Open the purchase item list from the navigation menu.
        var purchaseItemsLink = By.Id("CreatePurchase");
        _listItemsForPurchase.WaitForBeingClickable(purchaseItemsLink);
        _driver.FindElement(purchaseItemsLink).Click();
        _listItemsForPurchase.WaitForItemsToLoad();
    }

    [Theory]
    [InlineData("Basketball Shoes", "Female", "Basketball", "16", "79.99 €", "M", "10", "Nike")]
    [InlineData("Football", "Male", "Football", "Any age", "39.99 €", "5", "20", "Adidas")]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_BasicFlow_SelectItemsAndReviewPurchaseCart(
        string itemName,
        string gender,
        string sport,
        string recommendedAge,
        string price,
        string size,
        string availableQuantity,
        string brand)
    {
        // Arrange
        var expectedItem = new List<string[]>
        {
            new[] { itemName, recommendedAge, gender, price, size, sport, availableQuantity }
        };
        var expectedCartItem = new List<string[]>
        {
            new[] { itemName, recommendedAge, gender, price, size, brand, sport }
        };

        // Act
        InitialStepsForPurchaseItems_UIT();
        _listItemsForPurchase.SearchItems(gender, sport);
        bool itemIsAvailable = _listItemsForPurchase.CheckListOfItems(expectedItem);
        _listItemsForPurchase.SelectItems(new List<string> { itemName });
        _listItemsForPurchase.ShowPurchaseCart();

        // Assert
        Assert.True(itemIsAvailable, "The selected sport item should be available in the results.");
        Assert.True(_listItemsForPurchase.CheckItemAddDisabled(itemName), "An item already in the cart cannot be added twice.");
        Assert.True(_listItemsForPurchase.CheckPurchaseCartItems(expectedCartItem), "The selected item should appear in the purchase cart.");
        Assert.True(_listItemsForPurchase.CheckPurchaseCartPrice(price), "The cart should show the selected item's estimated total.");

        _listItemsForPurchase.SaveSelection();
        Assert.Equal("/purchases/createpurchase", new Uri(_driver.Url).AbsolutePath.TrimEnd('/'));
    }

    [Theory]
    [InlineData("Other", "")]
    [InlineData("Other", "Basketball")]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_AF_FilterWithNoMatchingItems_ShowsEmptyResults(string gender, string sport)
    {
        // Arrange and Act
        InitialStepsForPurchaseItems_UIT();
        _listItemsForPurchase.SearchItems(gender, sport);

        // Assert
        Assert.True(_listItemsForPurchase.CheckNoItemsMessage(), "An empty-results message should be shown when no item matches the filter.");
        Assert.True(_listItemsForPurchase.CheckSaveSelectionDisabled(), "Saving should be unavailable when the cart is empty.");
    }

    [Theory]
    [InlineData("Basketball Shoes", "Female", "Basketball")]
    [InlineData("Football", "Male", "Football")]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_AF_RemoveSelectedItem_EmptiesCartAndDisablesSave(string itemName, string gender, string sport)
    {
        // Arrange and Act
        InitialStepsForPurchaseItems_UIT();
        _listItemsForPurchase.SearchItems(gender, sport);
        _listItemsForPurchase.SelectItems(new List<string> { itemName });
        _listItemsForPurchase.ModifyPurchaseCart(itemName);

        // Assert
        Assert.True(_listItemsForPurchase.CheckEmptyPurchaseCart(), "The cart should be empty after its only item is removed.");
        Assert.True(_listItemsForPurchase.CheckSaveSelectionDisabled(), "Saving should be unavailable after the cart becomes empty.");
    }

    [Theory]
    [InlineData("Basketball Shoes", "Football")]
    [InlineData("Football", "Basketball Shoes")]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_AF_ClearPurchaseCart_RemovesAllSelectedItems(string firstItem, string secondItem)
    {
        // Arrange and Act
        InitialStepsForPurchaseItems_UIT();
        _listItemsForPurchase.SearchItems(string.Empty, string.Empty);
        _listItemsForPurchase.SelectItems(new List<string> { firstItem, secondItem });
        _listItemsForPurchase.ClearPurchaseCart();

        // Assert
        Assert.True(_listItemsForPurchase.CheckEmptyPurchaseCart(), "The cart should be empty after clearing it.");
        Assert.True(_listItemsForPurchase.CheckSaveSelectionDisabled(), "Saving should be unavailable after clearing the cart.");
    }

    [Theory]
    [InlineData("Other", "")]
    [InlineData("Male", "Football")]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_AF_ClearFilters_RestoresAvailableItems(string gender, string sport)
    {
        // Arrange and Act
        InitialStepsForPurchaseItems_UIT();
        _listItemsForPurchase.SearchItems(gender, sport);
        _listItemsForPurchase.SearchItems(string.Empty, string.Empty);

        // Assert
        Assert.True(_listItemsForPurchase.CheckListOfItems(new List<string[]>
        {
            new[] { "Basketball Shoes", "16", "Female", "79.99 €", "M", "Basketball", "10" },
            new[] { "Football", "Any age", "Male", "39.99 €", "5", "Football", "20" }
        }), "Clearing the filters should restore the available items.");
    }
}
