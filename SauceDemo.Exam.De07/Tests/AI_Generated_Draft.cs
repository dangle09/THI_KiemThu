using NUnit.Framework;
using OpenQA.Selenium;

namespace SauceDemo.Exam.De07.Tests;

// [AI GENERATED DRAFT - CẦN THẨM ĐỊNH & BẮT LỖI AI (Y7)]
public class AI_Generated_PriceTaxDraft
{
    public void VerifyTaxCalculation_AIDraft(IWebDriver driver, decimal itemTotal)
    {
        Thread.Sleep(1500); // AI lỗi 1: Thread.Sleep

        // AI lỗi 2: Bịa locator [data-test='tax-amount'] (thực tế: [data-test='tax-label'])
        var taxText = driver.FindElement(By.CssSelector("[data-test='tax-amount']")).Text;
        var actualTax = decimal.Parse(taxText.Replace("Tax: $", ""));

        // AI lỗi 3: Sai công thức thuế (AI tính 10%, thực tế SauceDemo là 8%)
        var expectedTax = Math.Round(itemTotal * 0.10m, 2);
        Assert.That(actualTax, Is.EqualTo(expectedTax));
    }
}
