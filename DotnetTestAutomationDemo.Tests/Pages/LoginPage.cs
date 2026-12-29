using OpenQA.Selenium;
using DotnetTestAutomationDemo.Tests.Utils;

namespace DotnetTestAutomationDemo.Tests.Pages;

public class LoginPage : BasePage
{

    private readonly By _usernameInput = By.Id("user-name");
    private readonly By _passwordInput = By.Id("password");
    private readonly By _loginButton = By.Id("login-button");
    private readonly By _errorMessage = By.CssSelector("[data-test='error']");   // YENİ: kırmızı hata mesajı

    public LoginPage(IWebDriver driver) : base(driver)
    {
    }

    public void Open()
    {
        Driver.Navigate().GoToUrl(TestSettings.BaseUrl);     // DEĞİŞTİ: adres artık ayar dosyasından
    }

    public void Login(string username, string password)
    {
        Type(_usernameInput, username);
        Type(_passwordInput, password);
        Click(_loginButton);
    }

    public string GetErrorMessage()                    // YENİ: hata mesajının yazısını oku
    {
        return GetText(_errorMessage);
    }
}