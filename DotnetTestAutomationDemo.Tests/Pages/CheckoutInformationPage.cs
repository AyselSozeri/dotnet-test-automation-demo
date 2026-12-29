using OpenQA.Selenium;

namespace DotnetTestAutomationDemo.Tests.Pages;

public class CheckoutInformationPage : BasePage
{
    private readonly By _firstNameInput = By.Id("first-name");
    private readonly By _lastNameInput = By.Id("last-name");
    private readonly By _postalCodeInput = By.Id("postal-code");
    private readonly By _continueButton = By.Id("continue");

    public CheckoutInformationPage(IWebDriver driver) : base(driver)
    {
    }

    public void FillInformation(string firstName, string lastName, string postalCode)
    {
        Type(_firstNameInput, firstName);
        Type(_lastNameInput, lastName);
        Type(_postalCodeInput, postalCode);
    }

    public CheckoutOverviewPage ClickContinue()        // DEĞİŞTİ: void yerine bir sonraki sayfa
    {
        Click(_continueButton);
        WaitForUrlContains("checkout-step-two.html");
        return new CheckoutOverviewPage(Driver);
    }
}