using System.Globalization;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Exam.De07.Pages;

/// <summary>
/// Lớp cơ sở cho Page Object Model (Câu 1).
/// Cung cấp các hàm tìm phần tử kèm chờ tường minh (WebDriverWait) dùng chung
/// để không sử dụng Thread.Sleep trong toàn bộ dự án.
/// </summary>
public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected BasePage(IWebDriver driver, int timeoutSeconds = 10)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        Wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
    }

    protected IWebElement WaitExists(By locator)
    {
        return Wait.Until(d => d.FindElement(locator));
    }

    protected IWebElement WaitVisible(By locator)
    {
        return Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            return el.Displayed ? el : null!;
        });
    }

    protected IReadOnlyCollection<IWebElement> WaitAllVisible(By locator)
    {
        return Wait.Until(d =>
        {
            var elements = d.FindElements(locator);
            if (elements.Count == 0)
            {
                return null!;
            }

            foreach (var el in elements)
            {
                if (!el.Displayed)
                {
                    return null!;
                }
            }

            return elements;
        });
    }

    protected IWebElement WaitClickable(By locator)
    {
        return Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            return (el.Displayed && el.Enabled) ? el : null!;
        });
    }

    protected bool WaitInvisible(By locator)
    {
        return Wait.Until(d =>
        {
            var elements = d.FindElements(locator);
            return elements.Count == 0 || !elements[0].Displayed;
        });
    }

    protected bool WaitUrlContains(string urlPart)
    {
        return Wait.Until(d => d.Url.Contains(urlPart, StringComparison.OrdinalIgnoreCase));
    }

    protected void Click(By locator) => WaitClickable(locator).Click();

    protected void Type(By locator, string text)
    {
        var el = WaitVisible(locator);
        el.Clear();
        el.SendKeys(text);
    }

    protected string GetText(By locator) => WaitVisible(locator).Text;

    protected string? GetAttribute(By locator, string attributeName) => WaitExists(locator).GetAttribute(attributeName);

    protected bool IsDisplayed(By locator)
    {
        var elements = Driver.FindElements(locator);
        return elements.Count > 0 && elements[0].Displayed;
    }

    protected void SelectByValue(By locator, string value)
    {
        var select = new SelectElement(WaitClickable(locator));
        select.SelectByValue(value);
    }

    protected void SelectByText(By locator, string text)
    {
        var select = new SelectElement(WaitClickable(locator));
        select.SelectByText(text);
    }

    protected static decimal ParseDollarAmount(string rawText, string prefix = "")
    {
        var cleaned = rawText.Trim();
        if (!string.IsNullOrEmpty(prefix) && cleaned.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            cleaned = cleaned[prefix.Length..].Trim();
        }

        cleaned = cleaned.Replace("$", "", StringComparison.Ordinal).Trim();
        return decimal.Parse(cleaned, NumberStyles.Number, CultureInfo.InvariantCulture);
    }
}
