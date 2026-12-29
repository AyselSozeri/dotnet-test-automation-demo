using DotnetTestAutomationDemo.Tests.Utils;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace DotnetTestAutomationDemo.Tests.Pages;

public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    private readonly WebDriverWait _wait;

    protected BasePage(IWebDriver driver)
    {
        Driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(TestSettings.TimeoutSeconds));   // Süre artık appsettings.json'dan
        _wait.IgnoreExceptionTypes(                                  // Bu iki hata olursa pes etme, tekrar dene
            typeof(StaleElementReferenceException),                  // eleman eskidi
            typeof(ElementClickInterceptedException));               // tıklama başka bir şey tarafından engellendi
    }

    protected void WaitForUrlContains(string urlPart)                // YENİ: adres şunu içerene kadar bekle
    {
        _wait.Until(d => d.Url.Contains(urlPart));
    }

    protected IWebElement Find(By locator)
    {
        _wait.Until(d => d.FindElement(locator).Displayed);
        return Driver.FindElement(locator);
    }

    protected void Click(By locator)                                 // DEĞİŞTİ: bul + tıkla tek seferde, hata olursa baştan dene
    {
        _wait.Until(d =>
        {
            var element = d.FindElement(locator);
            if (!element.Displayed || !element.Enabled) return false;
            element.Click();
            return true;
        });
    }

    protected void Type(By locator, string text)                     // DEĞİŞTİ: bul + yaz tek seferde
    {
        _wait.Until(d =>
        {
            var element = d.FindElement(locator);
            if (!element.Displayed || !element.Enabled) return false;
            element.SendKeys(text);
            return true;
        });
    }

    protected string GetText(By locator)                             // DEĞİŞTİ: bul + oku tek seferde
    {
        return _wait.Until(d =>
        {
            var element = d.FindElement(locator);
            return element.Displayed ? element.Text : null;
        })!;
    }
}