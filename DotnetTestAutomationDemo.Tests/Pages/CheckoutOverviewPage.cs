using OpenQA.Selenium;

namespace DotnetTestAutomationDemo.Tests.Pages;

public class CheckoutOverviewPage : BasePage           // Sipariş özeti sayfası
{
    private readonly By _finishButton = By.Id("finish");     // Finish butonu

    public CheckoutOverviewPage(IWebDriver driver) : base(driver)
    {
    }

    public CheckoutCompletePage ClickFinish()          // Finish'e bas, onay sayfasına geç
    {
        Click(_finishButton);
        WaitForUrlContains("checkout-complete.html");
        return new CheckoutCompletePage(Driver);       // Yeni sayfanın nesnesini döndür
    }
}