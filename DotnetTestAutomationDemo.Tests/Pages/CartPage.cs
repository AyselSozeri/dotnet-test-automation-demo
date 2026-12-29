using OpenQA.Selenium;

namespace DotnetTestAutomationDemo.Tests.Pages;

public class CartPage : BasePage
{
    private readonly By _firstItemName = By.ClassName("inventory_item_name");
    private readonly By _checkoutButton = By.Id("checkout");

    public CartPage(IWebDriver driver) : base(driver)
    {
    }

    public string GetFirstItemName()
    {
        return GetText(_firstItemName);
    }

    public CheckoutInformationPage ClickCheckout()     // DEĞİŞTİ: void yerine bir sonraki sayfa
    {
        Click(_checkoutButton);
        WaitForUrlContains("checkout-step-one.html");
        return new CheckoutInformationPage(Driver);
    }
}