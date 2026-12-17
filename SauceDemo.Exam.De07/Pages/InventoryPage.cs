using OpenQA.Selenium;

namespace SauceDemo.Exam.De07.Pages;

/// <summary>
/// Trang danh sách sản phẩm (/inventory.html).
/// Toàn bộ locator đặt private, sử dụng data-test ổn định.
/// </summary>
public class InventoryPage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _inventoryList = By.CssSelector("[data-test='inventory-list']");
    private readonly By _inventoryItems = By.CssSelector("[data-test='inventory-item']");
    private readonly By _itemPrice = By.CssSelector("[data-test='inventory-item-price']");
    private readonly By _cartLink = By.CssSelector("[data-test='shopping-cart-link']");
    private readonly By _cartBadge = By.CssSelector("[data-test='shopping-cart-badge']");
    private readonly By _sortDropdown = By.CssSelector("[data-test='product-sort-container']");

    public InventoryPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    private static By AddToCartLocator(string itemSlug) =>
        By.CssSelector($"[data-test='add-to-cart-{itemSlug}']");

    private static By RemoveFromCartLocator(string itemSlug) =>
        By.CssSelector($"[data-test='remove-{itemSlug}']");

    public bool IsLoaded() => WaitUrlContains("inventory.html") && WaitVisible(_inventoryList).Displayed;

    public string GetPageTitle() => GetText(_pageTitle);

    public decimal GetItemPrice(string itemSlug)
    {
        var items = WaitAllVisible(_inventoryItems);
        var addLocator = AddToCartLocator(itemSlug);
        var removeLocator = RemoveFromCartLocator(itemSlug);

        foreach (var item in items)
        {
            if (item.FindElements(addLocator).Count > 0 || item.FindElements(removeLocator).Count > 0)
            {
                var priceText = item.FindElement(_itemPrice).Text;
                return ParseDollarAmount(priceText);
            }
        }

        throw new NoSuchElementException($"Không tìm thấy sản phẩm với slug '{itemSlug}' trên trang Inventory.");
    }

    public decimal AddItemToCart(string itemSlug)
    {
        var price = GetItemPrice(itemSlug);
        Click(AddToCartLocator(itemSlug));
        WaitVisible(RemoveFromCartLocator(itemSlug));
        return price;
    }

    public decimal AddItemsToCart(IEnumerable<string> itemSlugs)
    {
        decimal total = 0m;
        foreach (var slug in itemSlugs)
        {
            total += AddItemToCart(slug);
        }

        return total;
    }

    public void RemoveItemFromCart(string itemSlug)
    {
        Click(RemoveFromCartLocator(itemSlug));
        WaitVisible(AddToCartLocator(itemSlug));
    }

    public int GetCartBadgeCount()
    {
        if (!IsDisplayed(_cartBadge))
        {
            return 0;
        }

        return int.Parse(GetText(_cartBadge));
    }

    public void SortBy(string sortValue) => SelectByValue(_sortDropdown, sortValue);

    public void GoToCart() => Click(_cartLink);
}
