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
    [InlineData("", "", BasketballShoes, "16", "Female", "79.99 €", "M", "Nike", "Basketball", 2, "159.98 €", "Basketball purchase", true)]
    [InlineData("", "", Football, "Any age", "Male", "39.99 €", "5", "Adidas", "Football", 3, "119.97 €", "Football purchase", false)]
    [InlineData("", "", BasketballShoes, "16", "Female", "79.99 €", "M", "Nike", "Basketball", 1, "79.99 €", "", false)]
    [InlineData("Female", "", BasketballShoes, "16", "Female", "79.99 €", "M", "Nike", "Basketball", 1, "79.99 €", "Filtered purchase", false)]
    [InlineData("Male", "", Football, "Any age", "Male", "39.99 €", "5", "Adidas", "Football", 1, "39.99 €", "Filtered purchase", false)]
    [InlineData("", "Basketball", BasketballShoes, "16", "Female", "79.99 €", "M", "Nike", "Basketball", 1, "79.99 €", "Filtered purchase", false)]
    [InlineData("", "Football", Football, "Any age", "Male", "39.99 €", "5", "Adidas", "Football", 1, "39.99 €", "Filtered purchase", false)]
    [InlineData("Female", "Basketball", BasketballShoes, "16", "Female", "79.99 €", "M", "Nike", "Basketball", 1, "79.99 €", "Filtered purchase", false)]
    [InlineData("Male", "Football", Football, "Any age", "Male", "39.99 €", "5", "Adidas", "Football", 1, "39.99 €", "Filtered purchase", false)]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_BasicFlow_AF2_Filtering_CompletesPurchase(
        string genderFilter,
        string sportFilter,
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
        bool wrapped)
    {
        // Arrange
        try
        {
            InitialStepsForPurchaseItems_UIT();
            _listItemsForPurchase.SearchItems(genderFilter, sportFilter);

            var expectedItems = new List<string[]>
            {
                new[] { BasketballShoes, "16", "Female", "79.99 €", "M", "Basketball" },
                new[] { Football, "Any age", "Male", "39.99 €", "5", "Football" }
            };

            if (!string.IsNullOrEmpty(genderFilter) || !string.IsNullOrEmpty(sportFilter))
            {
                expectedItems = new List<string[]>
                {
                    new[] { itemName, recommendedAge, gender, price, size, sport }
                };
            }

            // Act
            Assert.True(_listItemsForPurchase.CheckListOfItems(expectedItems),
                "The list should show all items or only the items matching the selected filters.");
            _listItemsForPurchase.SelectItems(new List<string> { itemName });
            _listItemsForPurchase.ShowPurchaseCart();

            Assert.True(_listItemsForPurchase.CheckPurchaseCartItems(new List<string[]>
            {
                new[] { itemName, recommendedAge, gender, price, size, brand, sport }
            }));
            Assert.True(_listItemsForPurchase.CheckPurchaseCartPrice(price));
            _listItemsForPurchase.SaveSelection();
            _createPurchase.WaitForPage();

            _createPurchase.SetQuantity(itemName, quantity);
            Assert.True(_createPurchase.CheckFormItemDetails(
                itemName, recommendedAge, gender, size, brand, sport, price));
            Assert.True(_createPurchase.CheckFormTotal(total));
            _createPurchase.FillInPurchaseInfo(
                "123 University Street", "Albacete", "Albacete", "4111111111111111",
                "123", CreatePurchase_PO.FutureExpirationDate(), description, wrapped);
            _createPurchase.SubmitPurchase();

            // Assert
            _createPurchase.WaitForConfirmationDialog();
            Assert.True(_createPurchase.IsConfirmationDialogDisplayed());
            Assert.True(_createPurchase.ConfirmationMessageContains(total));
            _createPurchase.ConfirmPurchase();
            _detailPurchase.WaitForPage();

            Assert.True(_detailPurchase.CheckPurchaseSummary(description, wrapped, total));
            Assert.True(_detailPurchase.CheckPurchasedItems(new List<string[]>
            {
                new[] { itemName, recommendedAge, gender, price, size, brand, sport, quantity.ToString() }
            }));
            Assert.True(_detailPurchase.HasPurchaseId());
        }
        finally
        {
            SetAllItemsStock(100);
        }
    }

    [Fact]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_AF1_NoAvailableItems_InformsUser()
    {
        try
        {
            InitialStepsForPurchaseItems_UIT(0);

            // Assert
            Assert.True(_listItemsForPurchase.CheckNoAvailableItemsMessage());
            Assert.True(_listItemsForPurchase.CheckSaveSelectionDisabled());
        }
        finally
        {
            SetAllItemsStock(100);
        }
    }

    [Fact]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_AF3_NoItemsSelected_ReturnsToAvailableItems()
    {
        try
        {
            InitialStepsForPurchaseItems_UIT();

            // Act
            Assert.True(_listItemsForPurchase.CheckSaveSelectionDisabled());
            _listItemsForPurchase.ShowPurchaseCart();

            // Assert
            Assert.True(_listItemsForPurchase.CheckEmptyPurchaseCart());

            // Opening the form without a selection must return to the item list.
            _driver.Navigate().GoToUrl(_URI + "purchases/createpurchase");
            _listItemsForPurchase.WaitForItemsToLoad();
            Assert.Equal("/purchases/listitemsforpurchase",
                new Uri(_driver.Url).AbsolutePath.TrimEnd('/'));
        }
        finally
        {
            SetAllItemsStock(100);
        }
    }

    [Theory]
    [InlineData("street", "", "123 University Street")]
    [InlineData("street", "ab", "123 University Street")]
    [InlineData("city", "", "Albacete")]
    [InlineData("city", "ab", "Albacete")]
    [InlineData("province", "", "Albacete")]
    [InlineData("province", "ab", "Albacete")]
    [InlineData("creditCardNumber", "", "4111111111111111")]
    [InlineData("creditCardNumber", "123", "4111111111111111")]
    [InlineData("ccv", "", "123")]
    [InlineData("ccv", "12", "123")]
    [InlineData("expirationDate", "", "future")]
    [InlineData("expirationDate", "13/30", "future")]
    [InlineData("expirationDate", "13/30", "future-long")]
    [InlineData("expirationDate", "01/20", "future")]
    [InlineData("quantity", "0", "1")]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_AF4_InvalidPurchaseDataIsRejectedThenCorrected(
        string field, string invalidValue, string validValue)
    {
        try
        {
            InitialStepsForPurchaseItems_UIT();
            _listItemsForPurchase.SearchItems("Female", "Basketball");
            _listItemsForPurchase.SelectItems(new List<string> { BasketballShoes });
            _listItemsForPurchase.ShowPurchaseCart();
            _listItemsForPurchase.SaveSelection();
            _createPurchase.WaitForPage();
            _createPurchase.FillInPurchaseInfo(
                "123 University Street", "Albacete", "Albacete", "4111111111111111",
                "123", CreatePurchase_PO.FutureExpirationDate(), "Test purchase", false);

            // Act
            _createPurchase.SetFieldValue(field, invalidValue);
            _createPurchase.SubmitPurchase();

            // Assert
            Assert.NotEmpty(_createPurchase.ReturnValidationError());
            Assert.False(_createPurchase.IsConfirmationDialogDisplayed());
            Assert.Equal("/purchases/createpurchase",
                new Uri(_driver.Url).AbsolutePath.TrimEnd('/'));

            _createPurchase.SetFieldValue(field, validValue);
            _createPurchase.SubmitPurchase();
            _createPurchase.WaitForConfirmationDialog();
            Assert.True(_createPurchase.IsConfirmationDialogDisplayed());
            _createPurchase.ConfirmPurchase();
            _detailPurchase.WaitForPage();

            Assert.True(_detailPurchase.CheckPurchaseSummary("Test purchase", false, "79.99 €"));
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
    [InlineData(BasketballShoes, "Female", "Basketball", "16", "79.99 €", "M", "Nike", "Basketball")]
    [InlineData(Football, "Male", "Football", "Any age", "39.99 €", "5", "Adidas", "Football")]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_AF5_NotEnoughStockShowsErrorAndKeepsPurchaseForm(
        string itemName,
        string gender,
        string sportFilter,
        string recommendedAge,
        string price,
        string size,
        string brand,
        string sport)
    {
        try
        {
            InitialStepsForPurchaseItems_UIT();
            _listItemsForPurchase.SearchItems(gender, sportFilter);
            _listItemsForPurchase.SelectItems(new List<string> { itemName });
            _listItemsForPurchase.ShowPurchaseCart();
            _listItemsForPurchase.SaveSelection();
            _createPurchase.WaitForPage();
            _createPurchase.FillInPurchaseInfo(
                "123 University Street", "Albacete", "Albacete", "4111111111111111",
                "123", CreatePurchase_PO.FutureExpirationDate(), "Test purchase", false);

            // The stock changes after the items were selected.
            SetAllItemsStock(0);

            // Act
            _createPurchase.SubmitPurchase();
            _createPurchase.WaitForConfirmationDialog();
            Assert.True(_createPurchase.IsConfirmationDialogDisplayed());
            _createPurchase.ConfirmPurchase();

            // Assert
            Assert.Contains("stock", _createPurchase.ReturnValidationError(), StringComparison.OrdinalIgnoreCase);
            Assert.Equal("/purchases/createpurchase",
                new Uri(_driver.Url).AbsolutePath.TrimEnd('/'));
            Assert.True(_createPurchase.CheckFormItemDetails(
                itemName, recommendedAge, gender, size, brand, sport, price));
            Assert.False(_createPurchase.IsConfirmationDialogDisplayed());
        }
        finally
        {
            SetAllItemsStock(100);
        }
    }

    private void InitialStepsForPurchaseItems_UIT(int availableStock = 100)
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
}
