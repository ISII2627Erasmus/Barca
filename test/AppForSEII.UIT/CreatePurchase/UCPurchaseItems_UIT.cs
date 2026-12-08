using AppForSEII.UIT.Shared;
using Microsoft.Data.SqlClient;
using OpenQA.Selenium;
using System.Text.Json;

namespace AppForSEII.UIT.PurchaseItems;

public class UCPurchaseItems_UIT : UC_UIT
{
    private const string CustomerEmail = "petra@alu.uclm.es";
    private const string CustomerPassword = "Password1234%";
    private const string BasketballShoes = "Basketball Shoes";
    private const string Football = "Football";

    private readonly ListItemsForPurchase_PO _listItemsForPurchase;
    private readonly CreatePurchase_PO _createPurchase;
    private readonly DetailPurchase_PO _detailPurchase;

    public UCPurchaseItems_UIT(ITestOutputHelper output) : base(output)
    {
        _listItemsForPurchase = new ListItemsForPurchase_PO(_driver, output);
        _createPurchase = new CreatePurchase_PO(_driver, output);
        _detailPurchase = new DetailPurchase_PO(_driver, output);
    }

    [Theory]
    [InlineData(BasketballShoes, "16", "Female", "79.99 €", "M", "Nike", "Basketball", 2, "159.98 €")]
    [InlineData(Football, "Any age", "Male", "39.99 €", "5", "Adidas", "Football", 3, "119.97 €")]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_BasicFlow_CompletesPurchaseAndShowsDetails(
        string itemName,
        string recommendedAge,
        string gender,
        string price,
        string size,
        string brand,
        string sport,
        int quantity,
        string total)
    {

        var description = NewPurchaseDescription();

        try
        {
            OpenPurchaseItems();

            Assert.True(_listItemsForPurchase.CheckListOfItems(SeedItemRows()),
                "The catalogue should show each available seeded sport item.");

            CompletePurchaseFromCurrentList(
                itemName, recommendedAge, gender, price, size, brand, sport,
                quantity, total, description, wrapped: true,
                expectedRows: SeedItemRows());
        }
        finally
        {
            SetAllItemsStock(100);
        }
    }

    [Theory]
    [InlineData(BasketballShoes)]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_BasicFlow_AllowsOptionalPurchaseDescription(string itemName)
    {

        try
        {
            OpenPurchaseItems();
            PrepareCreatePurchase(itemName, "Female", "Basketball");
            FillValidPurchaseForm(string.Empty, wrapped: false);
            _createPurchase.SubmitPurchase();
            _createPurchase.WaitForConfirmationDialog();
            Assert.True(_createPurchase.IsConfirmationDialogDisplayed());
            _createPurchase.ConfirmPurchase();
            _detailPurchase.WaitForPage();

            Assert.True(_detailPurchase.HasPurchaseId(), "The created purchase should have an id in the URL.");
            Assert.True(_detailPurchase.CheckPurchaseSummary(string.Empty, wrapped: false, total: "79.99 €"),
                "A purchase without an optional description should still show the rest of its details.");
            Assert.True(_detailPurchase.CheckPurchasedItems(new List<string[]>
            {
                new[] { BasketballShoes, "16", "Female", "79.99 €", "M", "Nike", "Basketball", "1" }
            }));
        }
        finally
        {
            SetAllItemsStock(100);
        }
    }

    [Theory]
    [InlineData("Female", "", BasketballShoes, "16", "Female", "79.99 €", "M", "Nike", "Basketball")]
    [InlineData("Male", "", Football, "Any age", "Male", "39.99 €", "5", "Adidas", "Football")]
    [InlineData("", "Basketball", BasketballShoes, "16", "Female", "79.99 €", "M", "Nike", "Basketball")]
    [InlineData("", "Football", Football, "Any age", "Male", "39.99 €", "5", "Adidas", "Football")]
    [InlineData("Female", "Basketball", BasketballShoes, "16", "Female", "79.99 €", "M", "Nike", "Basketball")]
    [InlineData("Male", "Football", Football, "Any age", "Male", "39.99 €", "5", "Adidas", "Football")]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_AF2_FilteringThenBasicFlow_CompletesMatchingPurchase(
        string genderFilter,
        string sportFilter,
        string itemName,
        string recommendedAge,
        string gender,
        string price,
        string size,
        string brand,
        string sport)
    {

        var description = NewPurchaseDescription();

        try
        {
            OpenPurchaseItems();
            _listItemsForPurchase.SearchItems(genderFilter, sportFilter);

            var expectedRows = new List<string[]>
            {
                ItemListRow(itemName, recommendedAge, gender, price, size, sport)
            };

            Assert.True(_listItemsForPurchase.CheckListOfItems(expectedRows),
                "The selected gender and sport filters should return only matching items.");

            CompletePurchaseFromCurrentList(
                itemName, recommendedAge, gender, price, size, brand, sport,
                quantity: 1,
                total: price,
                description: description,
                wrapped: false,
                expectedRows: expectedRows,
                genderFilter: genderFilter,
                sportFilter: sportFilter);
        }
        finally
        {
            SetAllItemsStock(100);
        }
    }

    [Theory]
    [InlineData(BasketballShoes, "Female", "16", "79.99 €", "M", "Nike", "Basketball")]
    [InlineData(Football, "Male", "Any age", "39.99 €", "5", "Adidas", "Football")]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_AF3_EmptySelectionReturnsToListThenAllowsPurchase(
        string itemName,
        string gender,
        string recommendedAge,
        string price,
        string size,
        string brand,
        string sportName)
    {

        var description = NewPurchaseDescription();

        try
        {
            OpenPurchaseItems();
            Assert.True(_listItemsForPurchase.CheckSaveSelectionDisabled(),
                "The user cannot save an empty selection.");

            _listItemsForPurchase.ShowPurchaseCart();
            Assert.True(_listItemsForPurchase.CheckEmptyPurchaseCart(),
                "The empty cart should be clearly identified.");
            _listItemsForPurchase.ShowPurchaseCart();

            // Exercise the guard as well as the disabled button: a direct URL
            // visit without a selection must return the user to step 2.
            _driver.Navigate().GoToUrl(_URI + "purchases/createpurchase");
            _listItemsForPurchase.WaitForItemsToLoad();
            Assert.EndsWith("/purchases/listitemsforpurchase", new Uri(_driver.Url).AbsolutePath.TrimEnd('/'));

            CompletePurchaseFromCurrentList(
                itemName, recommendedAge, gender, price, size, brand, sportName,
                quantity: 1, total: price, description: description, wrapped: false,
                expectedRows: SeedItemRows(), genderFilter: string.Empty, sportFilter: string.Empty);
        }
        finally
        {
            SetAllItemsStock(100);
        }
    }

    [Theory]
    [InlineData("street", "", "123 University Street")]
    [InlineData("city", "", "Albacete")]
    [InlineData("province", "", "Albacete")]
    [InlineData("creditCardNumber", "", "4111111111111111")]
    [InlineData("ccv", "", "123")]
    [InlineData("expirationDate", "", "future")]
    [InlineData("street", "ab", "123 University Street")]
    [InlineData("city", "ab", "Albacete")]
    [InlineData("province", "ab", "Albacete")]
    [InlineData("creditCardNumber", "123", "4111111111111111")]
    [InlineData("ccv", "12", "123")]
    [InlineData("expirationDate", "13/30", "future")]
    [InlineData("expirationDate", "13/30", "future-long")]
    [InlineData("expirationDate", "01/20", "future")]
    [InlineData("quantity", "0", "1")]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_AF4_InvalidPurchaseDataIsRejectedThenCorrected(
        string field,
        string invalidValue,
        string validValue)
    {

        var description = NewPurchaseDescription();

        try
        {
            OpenPurchaseItems();
            PrepareCreatePurchase(BasketballShoes, "Female", "Basketball");
            FillValidPurchaseForm(description, wrapped: true);
            _createPurchase.SetFieldValue(field, invalidValue);

            _createPurchase.SubmitPurchase();

            Assert.False(string.IsNullOrWhiteSpace(_createPurchase.ReturnValidationError()),
                $"Invalid value '{invalidValue}' for {field} should be rejected.");
            Assert.False(_createPurchase.IsConfirmationDialogDisplayed(),
                "The confirmation dialog must not open while form data is invalid.");
            Assert.Contains("/purchases/createpurchase", new Uri(_driver.Url).AbsolutePath);

            _createPurchase.SetFieldValue(field, validValue);
            _createPurchase.SubmitPurchase();
            ConfirmPurchaseAndCheckDetails(
                description, wrapped: true, total: "79.99 €",
                itemName: BasketballShoes, recommendedAge: "16", gender: "Female",
                price: "79.99 €", size: "M", brand: "Nike", sport: "Basketball", quantity: 1);
        }
        finally
        {
            SetAllItemsStock(100);
        }
    }

    [Theory]
    [InlineData(BasketballShoes, "Female", "Basketball", "16", "79.99 €", "M", "Nike", "Basketball")]
    [InlineData(Football, "Male", "Football", "Any age", "39.99 €", "5", "Adidas", "Football")]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_AF5_StockChangedAtSaveShowsErrorAndKeepsForm(
        string itemName,
        string gender,
        string sport,
        string recommendedAge,
        string price,
        string size,
        string brand,
        string sportName)
    {

        var description = NewPurchaseDescription();

        try
        {
            OpenPurchaseItems();
            PrepareCreatePurchase(itemName, gender, sport);
            FillValidPurchaseForm(description, wrapped: false);

            // The form contains a valid stock snapshot, then the stock is changed before confirmation.
            SetAllItemsStock(0);
            _createPurchase.SubmitPurchase();
            _createPurchase.WaitForConfirmationDialog();
            Assert.True(_createPurchase.IsConfirmationDialogDisplayed(),
                "Valid purchase details should reach the confirmation step.");
            _createPurchase.ConfirmPurchase();

            Assert.Contains("stock", _createPurchase.ReturnValidationError(), StringComparison.OrdinalIgnoreCase);
            Assert.Contains("/purchases/createpurchase", new Uri(_driver.Url).AbsolutePath);
            Assert.True(_createPurchase.CheckFormItemDetails(
                itemName, recommendedAge, gender, size, brand, sportName, price),
                "The selected item and entered form should remain available for correction.");
            Assert.False(_createPurchase.IsConfirmationDialogDisplayed());
        }
        finally
        {
            SetAllItemsStock(100);
        }
    }

    [Theory]
    [InlineData("Other", "")]
    [InlineData("Female", "Football")]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_AF2_NoMatchingFilters_ShowEmptyResults(string gender, string sport)
    {
        OpenPurchaseItems();
        _listItemsForPurchase.SearchItems(gender, sport);

        Assert.True(_listItemsForPurchase.CheckNoMatchingItemsMessage(),
            "A no-match message should be shown for filters with no results.");
        Assert.True(_listItemsForPurchase.CheckSaveSelectionDisabled(),
            "Saving should remain unavailable when no item is selected.");
    }

    [Theory]
    [InlineData(0)]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_AF1_NoAvailableItems_InformsUser(int unavailableStock)
    {
        Assert.Equal(0, unavailableStock);

        try
        {
            OpenPurchaseItems(unavailableStock);
            Assert.True(_listItemsForPurchase.CheckNoAvailableItemsMessage(),
                "The user should be informed when the entire catalogue is out of stock.");
            Assert.True(_listItemsForPurchase.CheckSaveSelectionDisabled());
        }
        finally
        {
            SetAllItemsStock(100);
        }
    }

    [Theory]
    [InlineData(BasketballShoes, "Female", "Basketball")]
    [InlineData(Football, "Male", "Football")]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_AF_RemoveSelectedItem_EmptiesCartAndDisablesSave(string itemName, string gender, string sport)
    {

        try
        {
            OpenPurchaseItems();
            _listItemsForPurchase.SearchItems(gender, sport);
            _listItemsForPurchase.SelectItems(new List<string> { itemName });
            _listItemsForPurchase.ModifyPurchaseCart(itemName);

            Assert.True(_listItemsForPurchase.CheckEmptyPurchaseCart(),
                "The cart should be empty after its only item is removed.");
            Assert.True(_listItemsForPurchase.CheckSaveSelectionDisabled(),
                "Saving should be unavailable after the selected item is removed.");
        }
        finally
        {
            SetAllItemsStock(100);
        }
    }

    [Theory]
    [InlineData(BasketballShoes, Football)]
    [InlineData(Football, BasketballShoes)]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_AF_ClearPurchaseCart_RemovesAllSelectedItems(string firstItem, string secondItem)
    {

        try
        {
            OpenPurchaseItems();
            _listItemsForPurchase.SearchItems(string.Empty, string.Empty);
            _listItemsForPurchase.SelectItems(new List<string> { firstItem, secondItem });
            _listItemsForPurchase.ClearPurchaseCart();

            Assert.True(_listItemsForPurchase.CheckEmptyPurchaseCart(),
                "The cart should be empty after clearing it.");
            Assert.True(_listItemsForPurchase.CheckSaveSelectionDisabled(),
                "Saving should be unavailable after clearing the cart.");
        }
        finally
        {
            SetAllItemsStock(100);
        }
    }

    [Theory]
    [InlineData("Other", "")]
    [InlineData("Male", "Football")]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_AF_ClearFilters_RestoresAvailableItems(string gender, string sport)
    {

        try
        {
            OpenPurchaseItems();
            _listItemsForPurchase.SearchItems(gender, sport);
            _listItemsForPurchase.ClearFilters();

            Assert.True(_listItemsForPurchase.CheckListOfItems(SeedItemRows()),
                "Clearing filters should restore all available seeded items.");
        }
        finally
        {
            SetAllItemsStock(100);
        }
    }

    [Theory]
    [InlineData(BasketballShoes)]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_PurchaseConfirmationCanBeCancelled(string itemName)
    {

        try
        {
            OpenPurchaseItems();
            PrepareCreatePurchase(itemName, "Female", "Basketball");
            FillValidPurchaseForm(NewPurchaseDescription(), wrapped: false);
            _createPurchase.SubmitPurchase();
            _createPurchase.WaitForConfirmationDialog();
            Assert.True(_createPurchase.IsConfirmationDialogDisplayed());
            _createPurchase.CancelConfirmation();

            Assert.Contains("/purchases/createpurchase", new Uri(_driver.Url).AbsolutePath);
            Assert.True(_createPurchase.CheckFormItemDetails(
                itemName, "16", "Female", "M", "Nike", "Basketball", "79.99 €"));
        }
        finally
        {
            SetAllItemsStock(100);
        }
    }

    private void OpenPurchaseItems(int availableStock = 100)
    {
        SetAllItemsStock(availableStock);
        Perform_login(CustomerEmail, CustomerPassword);

        var purchaseItemsLink = By.Id("CreatePurchase");
        _listItemsForPurchase.WaitForBeingClickable(purchaseItemsLink);
        _driver.FindElement(purchaseItemsLink).Click();
        _listItemsForPurchase.WaitForItemsToLoad();
    }

    private static void SetAllItemsStock(int quantity)
    {
        if (quantity != 0 && quantity != 100)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        var repositoryDirectory = FindRepositoryDirectory();
        var settingsPath = Path.Combine(repositoryDirectory, "src", "AppForSEII.API", "appsettings.json");
        using var settings = JsonDocument.Parse(File.ReadAllText(settingsPath));
        var connectionString = settings.RootElement.GetProperty("ConnectionStrings")
            .GetProperty("DefaultConnection").GetString()
            ?? throw new InvalidOperationException("The DefaultConnection setting is missing.");

        var scriptPath = Path.Combine(repositoryDirectory, "test", "AppForSEII.UIT", "CreatePurchase",
            $"dbo.Items.QuantityAvailableForPurchase{quantity}.sql");
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        using var command = new SqlCommand(File.ReadAllText(scriptPath), connection);
        command.ExecuteNonQuery();
    }

    private static string FindRepositoryDirectory()
    {
        foreach (var startPath in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            var directory = new DirectoryInfo(startPath);
            while (directory is not null)
            {
                if (File.Exists(Path.Combine(directory.FullName, "src", "AppForSEII.API", "appsettings.json")))
                    return directory.FullName;

                directory = directory.Parent;
            }
        }

        throw new DirectoryNotFoundException("Could not find the API appsettings.json file.");
    }

    private void FillValidPurchaseForm(string description, bool wrapped) =>
        _createPurchase.FillInPurchaseInfo(
            "123 University Street", "Albacete", "Albacete", "4111111111111111",
            "123", CreatePurchase_PO.FutureExpirationDate(), description, wrapped);

    private void PrepareCreatePurchase(string itemName, string gender, string sport)
    {
        _listItemsForPurchase.SearchItems(gender, sport);
        _listItemsForPurchase.SelectItems(new List<string> { itemName });
        _listItemsForPurchase.ShowPurchaseCart();
        Assert.True(_listItemsForPurchase.CheckSaveSelectionEnabled(),
            "The selected item should enable saving the selection.");
        _listItemsForPurchase.SaveSelection();
        _createPurchase.WaitForPage();
    }

    private void CompletePurchaseFromCurrentList(
        string itemName,
        string recommendedAge,
        string gender,
        string price,
        string size,
        string brand,
        string sport,
        int quantity,
        string total,
        string description,
        bool wrapped,
        List<string[]> expectedRows,
        string genderFilter = "",
        string sportFilter = "")
    {
        _listItemsForPurchase.SearchItems(genderFilter, sportFilter);
        Assert.True(_listItemsForPurchase.CheckListOfItems(expectedRows),
            "The list should contain the expected items before selection.");

        _listItemsForPurchase.SelectItems(new List<string> { itemName });
        _listItemsForPurchase.ShowPurchaseCart();
        Assert.True(_listItemsForPurchase.CheckPurchaseCartItems(new List<string[]>
        {
            new[] { itemName, recommendedAge, gender, price, size, brand, sport }
        }), "The cart should show the selected item's purchase details.");
        Assert.True(_listItemsForPurchase.CheckPurchaseCartPrice(price),
            "The estimated cart total should include the selected item.");
        Assert.True(_listItemsForPurchase.CheckItemAddDisabled(itemName),
            "An item already selected should not be added a second time.");
        _listItemsForPurchase.SaveSelection();
        _createPurchase.WaitForPage();

        _createPurchase.SetQuantity(itemName, quantity);
        Assert.True(_createPurchase.CheckFormItemDetails(
            itemName, recommendedAge, gender, size, brand, sport, price));
        Assert.True(_createPurchase.CheckFormTotal(total),
            "The form total should reflect the chosen quantity.");
        FillValidPurchaseForm(description, wrapped);
        _createPurchase.SubmitPurchase();
        ConfirmPurchaseAndCheckDetails(
            description, wrapped, total, itemName, recommendedAge, gender,
            price, size, brand, sport, quantity);
    }

    private void ConfirmPurchaseAndCheckDetails(
        string description,
        bool wrapped,
        string total,
        string itemName,
        string recommendedAge,
        string gender,
        string price,
        string size,
        string brand,
        string sport,
        int quantity)
    {
        _createPurchase.WaitForConfirmationDialog();
        Assert.True(_createPurchase.IsConfirmationDialogDisplayed(),
            "Valid purchase details should open the confirmation dialog.");
        Assert.True(_createPurchase.ConfirmationMessageContains(total),
            "The confirmation should show the total to be charged.");
        _createPurchase.ConfirmPurchase();
        _detailPurchase.WaitForPage();

        Assert.True(_detailPurchase.CheckPurchaseSummary(description, wrapped, total),
            "The purchase detail should show the customer, date, description, gift status, and total.");
        Assert.True(_detailPurchase.CheckPurchasedItems(new List<string[]>
        {
            new[] { itemName, recommendedAge, gender, price, size, brand, sport, quantity.ToString() }
        }), "The receipt should show item details and the purchased quantity.");
        Assert.True(_detailPurchase.HasPurchaseId(),
            "The detail page should be opened with the created purchase id in its query string.");
    }

    private static List<string[]> SeedItemRows() => new()
    {
        ItemListRow(BasketballShoes, "16", "Female", "79.99 €", "M", "Basketball"),
        ItemListRow(Football, "Any age", "Male", "39.99 €", "5", "Football")
    };

    private static string[] ItemListRow(
        string name, string recommendedAge, string gender, string price, string size, string sport) =>
        new[] { name, recommendedAge, gender, price, size, sport };

    private static string NewPurchaseDescription() => $"UIT purchase {Guid.NewGuid():N}";
}
