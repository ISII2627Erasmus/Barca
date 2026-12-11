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

        //Act
        InitialStepsForPurchaseItems_UIT();
        // Selects gender and sport, then clicks Search, we get Item list, cart is empty still
        _listItemsForPurchase.SearchItems(genderFilter, sportFilter);

        _listItemsForPurchase.SelectItems(new List<string> { itemName });
        _listItemsForPurchase.SaveSelection();

        _createPurchase.SetQuantity(itemName, quantity);
        _createPurchase.FillInPurchaseInfo(
            "123 University Street", "Albacete", "Albacete", "4111111111111111",
            "123", CreatePurchase_PO.FutureExpirationDate(), description, wrapped);
        _createPurchase.SubmitPurchase();

        _createPurchase.PressOkModalDialog();

        //Assert
        Assert.True(_detailPurchase.CheckPurchaseSummary(CustomerName, description, wrapped, total, purchaseItems));
    }

    [Fact]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_CartShowsSelectedItemsAndPrice()
    {
        //Arrange
        var expectedItems = new List<string[]>
        {
            new[] { BasketballShoes, "16", "Female", "79.99 €", "M", "Nike", "Basketball" }
        };

        //Act
        InitialStepsForPurchaseItems_UIT();
        //Finds the Basketball Shoes row and clicks Add, in cart we have Bshoes
        _listItemsForPurchase.SelectItems(new List<string> { BasketballShoes });
        _listItemsForPurchase.ShowPurchaseCart();

        //Assert
        //this checks if the bodytable of the page  includes expected items and has total of 79.99
        Assert.True(_listItemsForPurchase.CheckPurchaseCart(expectedItems, "79.99 €")); 
    }

    [Fact]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_CheckoutShowsItemDetailsAndConfirmationTotal()
    {
        //Arrange
        InitialStepsForPurchaseItems_UIT();

        //Act
        _listItemsForPurchase.SelectItems(new List<string> { BasketballShoes });
        _listItemsForPurchase.SaveSelection(); // clicks Save selection and takes the browser to checkout
        _createPurchase.SetQuantity(BasketballShoes, 2);
        _createPurchase.FillInPurchaseInfo("123 University Street", "Albacete", "Albacete",
            "4111111111111111", "123", CreatePurchase_PO.FutureExpirationDate(), "", false);
        _createPurchase.SubmitPurchase();

        //Assert
        Assert.True(_createPurchase.CheckCheckoutSummary(BasketballShoes, "16", "Female",
            "M", "Nike", "Basketball", "79.99 €", "159.98 €"));
    }

    [Theory]
    [InlineData("", "", true, true)]
    [InlineData("Female", "", true, false)]
    [InlineData("Male", "", false, true)]
    [InlineData("", "Basketball", true, false)]
    [InlineData("", "Football", false, true)]
    [InlineData("Female", "Basketball", true, false)]
    [InlineData("Male", "Football", false, true)]
    [Trait("LevelTesting", "Functional Testing")]
    public void UC1_AF2_ShowsMatchingItems(string gender, string sport, bool expectShoes, bool expectFootball)
    {
        //Arrange
        var expectedItems = new List<string[]>();
        if (expectShoes)
            expectedItems.Add(new[] { BasketballShoes, "16", "Female", "79.99 €", "M", "Basketball" });
        if (expectFootball)
            expectedItems.Add(new[] { Football, "Any age", "Male", "39.99 €", "5", "Football" });

        //Act
        InitialStepsForPurchaseItems_UIT();
        _listItemsForPurchase.SearchItems(gender, sport);

        //Assert
        Assert.True(_listItemsForPurchase.CheckListOfItems(expectedItems));
    }

    [Fact(Skip = "Run dbo.Items.QuantityAvailableForPurchase0.sql, enable this case and run it alone. Restore stock with the 100 script.")]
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
        _listItemsForPurchase.ShowPurchaseCart();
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
        _createPurchase.PressOkModalDialog();

        //Assert
        var receiptMatches = _detailPurchase.CheckPurchaseSummary(CustomerName, "Test purchase", false, "79.99 €", purchaseItems);
        Assert.Equal((expectedError, true), (actualError, receiptMatches));
    }

    [Theory(Skip = "Run each row alone under the debugger. Apply the 100 script before selection and the 0 script at the breakpoint below.")]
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
        _listItemsForPurchase.ShowPurchaseCart();
        _listItemsForPurchase.SaveSelection();
        _createPurchase.FillInPurchaseInfo(
            "123 University Street", "Albacete", "Albacete", "4111111111111111",
            "123", CreatePurchase_PO.FutureExpirationDate(), "Test purchase", false);

        // Break on SubmitPurchase below and run dbo.Items.QuantityAvailableForPurchase0.sql.
        // After the case, restore stock with dbo.Items.QuantityAvailableForPurchase100.sql.

        _createPurchase.SubmitPurchase();
        _createPurchase.PressOkModalDialog();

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
