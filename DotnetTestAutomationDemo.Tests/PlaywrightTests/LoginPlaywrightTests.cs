using System.Text.RegularExpressions;                          // Regex için (URL kontrolünde kullanacağız)
using DotnetTestAutomationDemo.Tests.Utils;
using Microsoft.Playwright.NUnit;                              // PageTest sınıfı burada

namespace DotnetTestAutomationDemo.Tests.PlaywrightTests;

public class LoginPlaywrightTests : PlaywrightBaseTest                   // PageTest: bize hazır "Page" (sekme) verir, işi bitince kapatır
{
    [Test]
    public async Task ValidUser_Login_GoesToInventoryPage()    // async Task: Playwright .NET'te her işlem asenkron
    {
        await Page.GotoAsync(TestSettings.BaseUrl);                        // Siteyi aç (adres appsettings'den)

        await Page.Locator("#user-name").FillAsync("standard_user");       // Kutuya yaz (Selenium: SendKeys)
        await Page.Locator("#password").FillAsync("secret_sauce");         // Şifreyi yaz
        await Page.Locator("#login-button").ClickAsync();                  // Login'e tıkla

        await Expect(Page).ToHaveURLAsync(new Regex("inventory.html"));    // Adres inventory.html içerene kadar BEKLER ve kontrol eder
    }

    [TestCase("locked_out_user", "secret_sauce", "locked out")]            // YENİ: 4 farklı veri, aynı test
    [TestCase("standard_user", "wrong_password", "do not match")]
    [TestCase("", "secret_sauce", "Username is required")]
    [TestCase("standard_user", "", "Password is required")]
    public async Task InvalidCredentials_ShowsErrorMessage(string username, string password, string expectedError)   // YENİ
    {
        await Page.GotoAsync(TestSettings.BaseUrl);                        // Siteyi aç

        await Page.Locator("#user-name").FillAsync(username);              // Kullanıcı adını yaz (boş olabilir)
        await Page.Locator("#password").FillAsync(password);               // Şifreyi yaz (boş olabilir)
        await Page.Locator("#login-button").ClickAsync();                  // Login'e tıkla

        await Expect(Page.Locator("[data-test='error']"))                  // Hata kutusunu bul
            .ToContainTextAsync(expectedError);                            // İçinde beklenen yazı olana kadar BEKLER, kontrol eder
    }
}