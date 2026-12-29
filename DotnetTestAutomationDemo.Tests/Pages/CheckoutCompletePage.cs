using OpenQA.Selenium;

namespace DotnetTestAutomationDemo.Tests.Pages;

public class CheckoutCompletePage : BasePage           // "Thank you for your order!" sayfası
{
    private readonly By _completeHeader = By.ClassName("complete-header");   // Onay başlığı

    public CheckoutCompletePage(IWebDriver driver) : base(driver)
    {
    }

    public string GetCompleteHeaderText()              // Başlık yazısını oku
    {
        return GetText(_completeHeader);
    }
}