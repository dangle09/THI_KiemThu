using OpenQA.Selenium;

namespace SauceDemo.Exam.De07.Pages;

/// <summary>
/// Trang giỏ hàng (/cart.html).
/// Toàn bộ locator đặt private, sử dụng data-test ổn định.
/// </summary>
public class CartPage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _cartItems = By.CssSelector("[data-test='inventory-item']");
    private readonly By _itemName = By.CssSelector("[data-test='inventory-item-name']");
    private readonly By _itemPrice = By.CssSelector("[data-test='inventory-item-price']");
    private readonly By _continueShoppingButton = By.CssSelector("[data-test='continue-shopping']");
    private readonly By _checkoutButton = By.CssSelector("[data-test='checkout']");

    public CartPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    private static By RemoveButtonLocator(string itemSlug) =>
        By.CssSelector($"[data-test='remove-{itemSlug}']");

    public bool IsLoaded() => WaitUrlContains("cart.html") && WaitVisible(_checkoutButton).Displayed;

    public string GetPageTitle() => GetText(_pageTitle);

    public int GetItemCount()
    {
        IsLoaded();
        return Driver.FindElements(_cartItems).Count;
    }

    public IReadOnlyList<string> GetItemNames()
    {
        IsLoaded();
        return Driver.FindElements(_itemName).Select(el => el.Text).ToList();
    }

    public IReadOnlyList<decimal> GetItemPrices()
    {
        IsLoaded();
        return Driver.FindElements(_itemPrice).Select(el => ParseDollarAmount(el.Text)).ToList();
    }

    public void RemoveItem(string itemSlug) => Click(RemoveButtonLocator(itemSlug));

    public void ContinueShopping() => Click(_continueShoppingButton);

    public void ProceedToCheckout() => Click(_checkoutButton);
}
