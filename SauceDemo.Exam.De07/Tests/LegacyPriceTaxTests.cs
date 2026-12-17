using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SauceDemo.Exam.De07.Tests;

// [LEGACY CODE - CẦN TÁI CẤU TRÚC]
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class LegacyPriceTaxTests
{
    private IWebDriver _driver = null!;

    [SetUp]
    public void Setup()
    {
        _driver = new ChromeDriver();
    }

    [Test]
    public void CheckTotal_Legacy()
    {
        _driver.Navigate().GoToUrl("https://www.saucedemo.com/");
        _driver.FindElement(By.Id("user-name")).SendKeys("standard_user");
        _driver.FindElement(By.Id("password")).SendKeys("secret_sauce");
        _driver.FindElement(By.Id("login-button")).Click();
        Thread.Sleep(1500);

        _driver.FindElement(By.Id("add-to-cart-sauce-labs-backpack")).Click();
        _driver.FindElement(By.ClassName("shopping_cart_link")).Click();
        _driver.FindElement(By.Id("checkout")).Click();
        _driver.FindElement(By.Id("first-name")).SendKeys("Test");
        _driver.FindElement(By.Id("last-name")).SendKeys("User");
        _driver.FindElement(By.Id("postal-code")).SendKeys("10000");
        _driver.FindElement(By.Id("continue")).Click();
        Thread.Sleep(1500);

        var totalText = _driver.FindElement(By.ClassName("summary_total_label")).Text;
        Assert.That(totalText, Is.EqualTo("Total: $32.39")); // Hardcode!
    }

    [TearDown]
    public void TearDown()
    {
        _driver?.Quit();
        _driver?.Dispose();
    }
}
