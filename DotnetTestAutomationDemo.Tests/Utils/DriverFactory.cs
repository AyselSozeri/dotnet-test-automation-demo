using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace DotnetTestAutomationDemo.Tests.Utils;

public static class DriverFactory
{
    public static IWebDriver Create()
    {
        return TestSettings.Browser.ToLowerInvariant() switch
        {
            "chrome" => CreateChrome(),
            _ => throw new NotSupportedException($"Browser '{TestSettings.Browser}' is not supported.")
        };
    }

    private static IWebDriver CreateChrome()
    {
        var options = new ChromeOptions();

        // YENİ: Chrome'un şifre yöneticisi ve "şifren sızdı" uyarılarını kapat
        options.AddUserProfilePreference("credentials_enable_service", false);
        options.AddUserProfilePreference("profile.password_manager_enabled", false);
        options.AddUserProfilePreference("profile.password_manager_leak_detection", false);

        if (TestSettings.Headless)
        {
            options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1920,1080");
        }
        else
        {
            options.AddArgument("--start-maximized");
        }

        return new ChromeDriver(options);
    }
}