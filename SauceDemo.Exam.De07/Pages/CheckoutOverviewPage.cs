using OpenQA.Selenium;

namespace SauceDemo.Exam.De07.Pages;

/// <summary>
/// Trang Checkout Overview - Bước 2 (/checkout-step-two.html).
/// Hiển thị Item total, Tax (8%) và Total để đối chiếu tính toán.
/// Toàn bộ locator đặt private, sử dụng data-test ổn định.
/// </summary>
public class CheckoutOverviewPage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _summaryItems = By.CssSelector("[data-test='inventory-item']");
    private readonly By _itemPrice = By.CssSelector("[data-test='inventory-item-price']");
    private readonly By _itemTotalLabel = By.CssSelector("[data-test='subtotal-label']");
    private readonly By _taxLabel = By.CssSelector("[data-test='tax-label']");
    private readonly By _totalLabel = By.CssSelector("[data-test='total-label']");
    private readonly By _finishButton = By.CssSelector("[data-test='finish']");
    private readonly By _cancelButton = By.CssSelector("[data-test='cancel']");

    public CheckoutOverviewPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public bool IsLoaded() => WaitUrlContains("checkout-step-two.html") && WaitVisible(_totalLabel).Displayed;

    public string GetPageTitle() => GetText(_pageTitle);

    public int GetItemCount() => WaitAllVisible(_summaryItems).Count;

    public IReadOnlyList<decimal> GetItemPrices()
    {
        IsLoaded();
        return Driver.FindElements(_itemPrice).Select(el => ParseDollarAmount(el.Text)).ToList();
    }

    public string GetItemTotalText() => GetText(_itemTotalLabel);

    public string GetTaxText() => GetText(_taxLabel);

    public string GetTotalText() => GetText(_totalLabel);

    public decimal GetItemTotal() => ParseDollarAmount(GetText(_itemTotalLabel), "Item total:");

    public decimal GetTax() => ParseDollarAmount(GetText(_taxLabel), "Tax:");

    public decimal GetTotal() => ParseDollarAmount(GetText(_totalLabel), "Total:");

    public void Finish() => Click(_finishButton);

    public void Cancel() => Click(_cancelButton);
}
