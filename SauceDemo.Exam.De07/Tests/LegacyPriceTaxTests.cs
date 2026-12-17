using NUnit.Framework;
using SauceDemo.Exam.De07.Pages;
using SauceDemo.Exam.De07.TestData;

namespace SauceDemo.Exam.De07.Tests;

[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class LegacyPriceTaxTests : BaseTest
{
    [TestCaseSource(typeof(PriceTaxCase), nameof(PriceTaxCase.LoadCases))]
    public void CheckoutOverview_ShouldCalculateItemTotalTaxAndTotal(PriceTaxCase data)
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);
        var cartPage = new CartPage(Driver, Settings.TimeoutSeconds);
        var checkoutInfoPage = new CheckoutInfoPage(Driver, Settings.TimeoutSeconds);
        var overviewPage = new CheckoutOverviewPage(Driver, Settings.TimeoutSeconds);

        loginPage.Open(Settings.BaseUrl);
        Assert.That(loginPage.IsLoaded(), Is.True, "Login page did not load");
        loginPage.Login(Settings.Username, Settings.Password);

        Assert.That(inventoryPage.IsLoaded(), Is.True, "Inventory page did not load");
        var inventorySum = inventoryPage.AddItemsToCart(data.Items);
        Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo(data.Items.Count));
        inventoryPage.GoToCart();

        Assert.That(cartPage.IsLoaded(), Is.True, "Cart page did not load");
        var cartPrices = cartPage.GetItemPrices();
        cartPage.ProceedToCheckout();

        Assert.That(checkoutInfoPage.IsLoaded(), Is.True, "Checkout info page did not load");
        checkoutInfoPage.SubmitCustomerInfo(Settings.FirstName, Settings.LastName, Settings.PostalCode);

        Assert.That(overviewPage.IsLoaded(), Is.True, "Checkout overview page did not load");
        var expectedItemTotal = cartPrices.Sum();
        var expectedTax = Math.Round(expectedItemTotal * 0.08m, 2, MidpointRounding.AwayFromZero);
        var expectedTotal = expectedItemTotal + expectedTax;

        var actualItemTotal = overviewPage.GetItemTotal();
        var actualTax = overviewPage.GetTax();
        var actualTotal = overviewPage.GetTotal();

        TestContext.Progress.WriteLine(
            $"[{data.CaseName}] ItemTotal={actualItemTotal} (exp {expectedItemTotal}), Tax={actualTax} (exp {expectedTax}), Total={actualTotal} (exp {expectedTotal})");

        Assert.Multiple(() =>
        {
            Assert.That(expectedItemTotal, Is.EqualTo(inventorySum), "Cart sum mismatch with inventory sum");
            Assert.That(overviewPage.GetItemPrices().Sum(), Is.EqualTo(expectedItemTotal), "Overview item prices sum mismatch");
            Assert.That(actualItemTotal, Is.EqualTo(expectedItemTotal), "Item total mismatch");
            Assert.That(actualTax, Is.EqualTo(expectedTax), "Tax 8% mismatch");
            Assert.That(actualTotal, Is.EqualTo(expectedTotal), "Total mismatch");
        });
    }
}