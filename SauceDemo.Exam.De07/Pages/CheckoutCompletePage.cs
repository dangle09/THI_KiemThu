using OpenQA.Selenium;

namespace SauceDemo.Exam.De07.Pages;

/// <summary>
/// Trang hoàn tất đặt hàng (/checkout-complete.html).
/// Toàn bộ locator đặt private, sử dụng data-test ổn định.
/// </summary>
public class CheckoutCompletePage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _completeHeader = By.CssSelector("[data-test='complete-header']");
    private readonly By _completeText = By.CssSelector("[data-test='complete-text']");
    private readonly By _backHomeButton = By.CssSelector("[data-test='back-to-products']");

    public CheckoutCompletePage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public bool IsLoaded() => WaitUrlContains("checkout-complete.html") && WaitVisible(_completeHeader).Displayed;

    public string GetPageTitle() => GetText(_pageTitle);

    public string GetCompleteHeader() => GetText(_completeHeader);

    public string GetCompleteText() => GetText(_completeText);

    public void BackToProducts() => Click(_backHomeButton);
}
