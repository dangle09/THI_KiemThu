using NUnit.Framework;
using SauceDemo.Exam.De07.Pages;

namespace SauceDemo.Exam.De07.Tests;

/// <summary>
/// Phiên bản đã thẩm định và sửa chuẩn từ bản nháp AI (Câu 5 / Y7).
/// Đã loại bỏ: Thread.Sleep, locator bịa ([data-test='tax-amount']), công thức thuế sai (10%)
/// và thao tác Driver/By trực tiếp trong Test; chuyển sang chuẩn POM + BaseTest + WebDriverWait.
/// </summary>
[TestFixture]
public class AI_Generated_PriceTaxDraft : BaseTest
{
    [Test]
    public void VerifyTaxCalculation_FixedFromAIDraft()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);
        var cartPage = new CartPage(Driver, Settings.TimeoutSeconds);
        var checkoutInfoPage = new CheckoutInfoPage(Driver, Settings.TimeoutSeconds);
        var overviewPage = new CheckoutOverviewPage(Driver, Settings.TimeoutSeconds);

        loginPage.Open(Settings.BaseUrl);
        Assert.That(loginPage.IsLoaded(), Is.True, "Trang đăng nhập phải hiển thị.");

        loginPage.Login("standard_user", "secret_sauce");
        Assert.That(inventoryPage.IsLoaded(), Is.True, "Trang Inventory phải tải xong sau khi đăng nhập.");

        var itemSlugs = new[] { "sauce-labs-backpack", "sauce-labs-bike-light" };
        decimal expectedItemTotal = inventoryPage.AddItemsToCart(itemSlugs);

        inventoryPage.GoToCart();
        Assert.That(cartPage.IsLoaded(), Is.True, "Trang giỏ hàng phải tải xong.");
        cartPage.ProceedToCheckout();

        Assert.That(checkoutInfoPage.IsLoaded(), Is.True, "Trang Checkout Step One phải tải xong.");
        checkoutInfoPage.SubmitCustomerInfo("Test", "User", "10000");

        Assert.That(overviewPage.IsLoaded(), Is.True, "Trang Checkout Overview phải tải xong.");

        decimal actualItemTotal = overviewPage.GetItemTotal();
        decimal actualTax = overviewPage.GetTax();
        decimal actualTotal = overviewPage.GetTotal();

        decimal expectedTax = Math.Round(expectedItemTotal * 0.08m, 2, MidpointRounding.AwayFromZero);
        decimal expectedTotal = expectedItemTotal + expectedTax;

        Assert.Multiple(() =>
        {
            Assert.That(actualItemTotal, Is.EqualTo(expectedItemTotal),
                "Item total trên Checkout Overview phải khớp tổng giá các sản phẩm đã thêm.");
            Assert.That(actualTax, Is.EqualTo(expectedTax),
                "Tax phải bằng 8% Item total làm tròn 2 chữ số thập phân (MidpointRounding.AwayFromZero).");
            Assert.That(actualTotal, Is.EqualTo(expectedTotal),
                "Total phải bằng chính xác Item total + Tax.");
        });
    }
}
