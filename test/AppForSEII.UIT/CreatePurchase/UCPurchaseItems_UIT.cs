using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.PurchaseItems;

public class UCPurchaseItems_UIT : UC_UIT
{
    private const string CustomerEmail = "petra@alu.uclm.es";
    private const string CustomerName = "Petra Peric";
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

    // On a reused database, dbo.Items.QuantityAvailableForPurchase100.sql replenishes stock.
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
        //Arrange
        var purchaseItems = new List<string[]>
        {
            new[] { itemName, recommendedAge, gender, price, size, brand, sport, quantity.ToString() }
        };

        var expectedCatalogue = new List<string[]>
        {
            new[] { BasketballShoes, "16", "Female", "79.99 €", "M", "Basketball" },
            new[] { Football, "Any age", "Male", "39.99 €", "5", "Football" }
        };
        if (genderFilter != "" || sportFilter != "")
            expectedCatalogue = new List<string[]> { new[] { itemName, recommendedAge, gender, price, size, sport } };

        //Act
        InitialStepsForPurchaseItems_UIT();
        _listItemsForPurchase.SearchItems(genderFilter, sportFilter);
        bool catalogueMatches = _listItemsForPurchase.CheckListOfItems(expectedCatalogue);

        _listItemsForPurchase.SelectItems(new List<string> { itemName });
        _listItemsForPurchase.SaveSelection();

        _createPurchase.SetQuantity(itemName, quantity);
        _createPurchase.FillInPurchaseInfo(
            "123 University Street", "Albacete", "Albacete", "4111111111111111",
            "123", CreatePurchase_PO.FutureExpirationDate(), description, wrapped);
        _createPurchase.SubmitPurchase();
        bool checkoutMatches = _createPurchase.CheckCheckoutSummary(itemName, recommendedAge, gender,
            size, brand, sport, price, total);
        _createPurchase.ConfirmPurchase();

        //Assert
        bool receiptMatches = _detailPurchase.CheckPurchaseSummary(CustomerName, description, wrapped, total, purchaseItems);
        Assert.Equal((true, true, true), (catalogueMatches, checkoutMatches, receiptMatches));
    }

    [Fact(Skip = "Run dbo.Items.QuantityAvailableForPurchase0.sql, enable this case and run it alone. Restore stock with the 100 script.")]
    // [Fact]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_AF1_NoAvailableItems_InformsUser()
    {
        //Arrange
        const string expectedMessage = "There are no items currently available for purchase.";

        //Act
        InitialStepsForPurchaseItems_UIT();

        //Assert
        Assert.Equal((expectedMessage, true),
            _listItemsForPurchase.GetNoAvailableItemsSummary());
    }

    [Fact]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_AF3_NoItemsSelected_ReturnsToAvailableItems()
    {
        //Arrange
        InitialStepsForPurchaseItems_UIT();

        //Act
        // Opening the form without a selection must return to the item list.
        _driver.Navigate().GoToUrl(_URI + "purchases/createpurchase");
        _listItemsForPurchase.WaitForItemList();
        _listItemsForPurchase.ShowPurchaseCart();

        //Assert
        Assert.True(_listItemsForPurchase.CheckEmptyPurchaseCart());
    }

    [Fact]
    public void UC1_BasicFlow_AF2andAF4()
    {
        //Arrange
        string expectedError = "The Province field is required.";
        //Act
        InitialStepsForPurchaseItems_UIT();

        _listItemsForPurchase.SearchItems("", "Basketball");
        _listItemsForPurchase.SelectItems(new List<string> { BasketballShoes });
        _listItemsForPurchase.SaveSelection();

        _createPurchase.FillInPurchaseInfo(
            "123 University Street", "Albacete", "", "4111111111111111",
            "123", CreatePurchase_PO.FutureExpirationDate(), "description", false);
        _createPurchase.SubmitPurchase();

        //Assert
        Assert.Equal(expectedError, _createPurchase.GetErrorMessage());
    }

    [Theory]
    [InlineData("Basketball", BasketballShoes, 1, "Basketball purchase", false)]
    [InlineData("Football", Football, 1, "Football purchase",  false)]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_BasicFlow_AF2AF4(
        string sportFilter,
        string itemName,
        int quantity,
        string description,
        bool wrapped)
    {
        //Arrange
        var expectedError = "The Province field is required.";
        //Act
        InitialStepsForPurchaseItems_UIT();
        _listItemsForPurchase.SearchItems("", sportFilter);
        _listItemsForPurchase.SelectItems(new List<string> { itemName });
        _listItemsForPurchase.SaveSelection();
        _createPurchase.SetQuantity(itemName, quantity);
        _createPurchase.Fillstreet("123 University Street");
        _createPurchase.Fillcity("Albacete");
        _createPurchase.FillcreditCardNumber("4111111111111111");
        _createPurchase.FillCcv("123");
        _createPurchase.FillexpirationDate(CreatePurchase_PO.FutureExpirationDate());
        _createPurchase.Filldescription(description);
        _createPurchase.FillWrapped(wrapped);
        _createPurchase.SubmitPurchase();

        //Assert
        Assert.Equal(expectedError, _createPurchase.GetErrorMessage());
    }

    [Theory]
    [InlineData("street", "", "123 University Street", "The Street field is required.")]
    [InlineData("street", "ab", "123 University Street", "The field Street must be a string with a minimum length of 3 and a maximum length of 255.")]
    [InlineData("city", "", "Albacete", "The City field is required.")]
    [InlineData("city", "ab", "Albacete", "The field City must be a string with a minimum length of 3 and a maximum length of 255.")]
    [InlineData("province", "", "Albacete", "The Province field is required.")]
    [InlineData("province", "ab", "Albacete", "The field Province must be a string with a minimum length of 3 and a maximum length of 255.")]
    [InlineData("creditCardNumber", "", "4111111111111111", "The CreditCardNumber field is required.")]
    [InlineData("creditCardNumber", "123", "4111111111111111", "Enter a valid credit card number.")]
    [InlineData("ccv", "", "123", "The Ccv field is required.")]
    [InlineData("ccv", "12", "123", "The field Ccv must match the regular expression '^\\d{3,4}$'.")]
    [InlineData("expirationDate", "", "future", "The ExpirationDate field is required.")]
    [InlineData("expirationDate", "13/30", "future", "The field ExpirationDate must match the regular expression '^(0[1-9]|1[0-2])/([0-9]{2}|[0-9]{4})$'.")]
    [InlineData("expirationDate", "13/30", "future-long", "The field ExpirationDate must match the regular expression '^(0[1-9]|1[0-2])/([0-9]{2}|[0-9]{4})$'.")]
    [InlineData("expirationDate", "01/20", "future", "The card expiration date must be this month or later.")]
    [InlineData("quantity", "0", "1", "Correct the item quantities before saving the purchase.")]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_AF4_InvalidPurchaseDataIsRejectedThenCorrected(
        string field, string invalidValue, string validValue, string expectedError)
    {
        //Arrange
        var purchaseItems = new List<string[]>
        {
            new[] { BasketballShoes, "16", "Female", "79.99 €", "M", "Nike", "Basketball", "1" }
        };

        //Act
        InitialStepsForPurchaseItems_UIT();
        _listItemsForPurchase.SearchItems("Female", "Basketball");
        _listItemsForPurchase.SelectItems(new List<string> { BasketballShoes });
        _listItemsForPurchase.SaveSelection(); // clicks Save selection and takes the browser to checkout
        _createPurchase.FillInPurchaseInfo(
            "123 University Street", "Albacete", "Albacete", "4111111111111111",
            "123", CreatePurchase_PO.FutureExpirationDate(), "Test purchase", false);

        _createPurchase.SetFieldValue(field, invalidValue);
        _createPurchase.SubmitPurchase();

        var actualError = _createPurchase.GetErrorMessage();

        _createPurchase.SetFieldValue(field, validValue);
        _createPurchase.SubmitPurchase();
        // From Page Object we have a method to press OK in modal dialog, we use it to confirm the purchase
        _createPurchase.ConfirmPurchase();

        //Assert
        var receiptMatches = _detailPurchase.CheckPurchaseSummary(CustomerName, "Test purchase", false, "79.99 €", purchaseItems);
        Assert.Equal((expectedError, true), (actualError, receiptMatches));
    }

    [Theory(Skip = "Run each row alone under the debugger. Apply the 100 script before selection and the 0 script at the breakpoint below.")]
    // [Theory]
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
        //Arrange
        InitialStepsForPurchaseItems_UIT();

        //Act
        _listItemsForPurchase.SearchItems(gender, sportFilter);
        _listItemsForPurchase.SelectItems(new List<string> { itemName });
        _listItemsForPurchase.SaveSelection();
        _createPurchase.FillInPurchaseInfo(
            "123 University Street", "Albacete", "Albacete", "4111111111111111",
            "123", CreatePurchase_PO.FutureExpirationDate(), "Test purchase", false);

        // Break on SubmitPurchase below(on line 199) and run dbo.Items.QuantityAvailableForPurchase0.sql. 
        // So that Stock is zero and purchase process gives an error,
        // I guess this flow is when a user has the purchase form open and meanwhile another user buys the last item in stock.
        // After the case, restore stock with dbo.Items.QuantityAvailableForPurchase100.sql.

        _createPurchase.SubmitPurchase();
        _createPurchase.ConfirmPurchase();

        //Assert
        Assert.Equal(($"There is not enough stock for {itemName}.", true),
            _createPurchase.GetStockErrorSummary(itemName, recommendedAge, gender, size, brand, sport, price));
    }

    private void InitialStepsForPurchaseItems_UIT()
    {
        Perform_login(CustomerEmail, CustomerPassword);
        _listItemsForPurchase.OpenFromMenu(CustomerEmail);
    }
}
