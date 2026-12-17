using OpenQA.Selenium;

namespace SauceDemo.Exam.De07.Pages;

/// <summary>
/// Trang nhập thông tin khách hàng khi Checkout Bước 1 (/checkout-step-one.html).
/// Toàn bộ locator đặt private, sử dụng data-test ổn định.
/// </summary>
public class CheckoutInfoPage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _firstNameInput = By.CssSelector("[data-test='firstName']");
    private readonly By _lastNameInput = By.CssSelector("[data-test='lastName']");
    private readonly By _postalCodeInput = By.CssSelector("[data-test='postalCode']");
    private readonly By _continueButton = By.CssSelector("[data-test='continue']");
    private readonly By _cancelButton = By.CssSelector("[data-test='cancel']");
    private readonly By _errorBanner = By.CssSelector("[data-test='error']");

    public CheckoutInfoPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public bool IsLoaded() => WaitUrlContains("checkout-step-one.html") && WaitVisible(_firstNameInput).Displayed;

    public string GetPageTitle() => GetText(_pageTitle);

    public void FillCustomerInfo(string firstName, string lastName, string postalCode)
    {
        Type(_firstNameInput, firstName);
        Type(_lastNameInput, lastName);
        Type(_postalCodeInput, postalCode);
    }

    public void Continue() => Click(_continueButton);

    public void SubmitCustomerInfo(string firstName, string lastName, string postalCode)
    {
        FillCustomerInfo(firstName, lastName, postalCode);
        Continue();
    }

    public void Cancel() => Click(_cancelButton);

    public string GetErrorMessage() => GetText(_errorBanner);

    public bool IsErrorDisplayed() => IsDisplayed(_errorBanner);
}
