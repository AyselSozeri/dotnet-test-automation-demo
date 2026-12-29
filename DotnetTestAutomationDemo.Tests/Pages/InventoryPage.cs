using OpenQA.Selenium;

namespace DotnetTestAutomationDemo.Tests.Pages;

public class InventoryPage : BasePage
{
    private readonly By _pageTitle = By.ClassName("title");
    private readonly By _addBackpackButton = By.Id("add-to-cart-sauce-labs-backpack");
    private readonly By _cartBadge = By.ClassName("shopping_cart_badge");
    private readonly By _cartLink = By.ClassName("shopping_cart_link");      // YENİ: sepet ikonu/bağlantısı

    public InventoryPage(IWebDriver driver) : base(driver)
    {
    }

    public string GetPageTitle()
    {
        return GetText(_pageTitle);
    }

    public void AddBackpackToCart()
    {
        Click(_addBackpackButton);
    }

    public int GetCartBadgeCount()
    {
        return int.Parse(GetText(_cartBadge));
    }

    public CartPage OpenCart()                         // YENİ: sepeti aç
    {
        Click(_cartLink);
        WaitForUrlContains("cart.html");                               // Sepet ikonuna tıkla
        return new CartPage(Driver);                   // Sepet sayfası nesnesini döndür
    }
}