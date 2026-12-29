using System.Text.RegularExpressions;
using DotnetTestAutomationDemo.Tests.Utils;
using Microsoft.Playwright.NUnit;

namespace DotnetTestAutomationDemo.Tests.PlaywrightTests;

public class CheckoutPlaywrightTests : PlaywrightBaseTest
{
    [SetUp]                                                                   // Her testten önce çalışır
    public async Task LoginBeforeEachTest()
    {
        await Page.GotoAsync(TestSettings.BaseUrl);                           // Siteyi aç
        await Page.Locator("#user-name").FillAsync("standard_user");          // Giriş yap
        await Page.Locator("#password").FillAsync("secret_sauce");
        await Page.Locator("#login-button").ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex("inventory.html"));       // Ürün sayfasına geldiğimizi doğrula
    }

    [Test]
    public async Task AddBackpack_Checkout_ShowsThankYouMessage()
    {
        await Page.Locator("#add-to-cart-sauce-labs-backpack").ClickAsync();           // Sırt çantasını sepete ekle
        await Expect(Page.Locator(".shopping_cart_badge")).ToHaveTextAsync("1");       // Sepet rozeti 1 olmalı

        await Page.Locator(".shopping_cart_link").ClickAsync();                        // Sepete git
        await Expect(Page).ToHaveURLAsync(new Regex("cart.html"));                     // YENİ: sepet sayfasına geçtiğimizi doğrula
        await Expect(Page.Locator(".cart_item .inventory_item_name"))                  // DEĞİŞTİ: sadece sepetteki ürünün adı
            .ToHaveTextAsync("Sauce Labs Backpack");

        await Page.Locator("#checkout").ClickAsync();                                  // Ödemeye geç
        await Page.Locator("#first-name").FillAsync("Test");                           // Bilgi formunu doldur
        await Page.Locator("#last-name").FillAsync("User");
        await Page.Locator("#postal-code").FillAsync("12345");
        await Page.Locator("#continue").ClickAsync();                                  // Devam

        await Page.Locator("#finish").ClickAsync();                                    // Siparişi tamamla

        await Expect(Page.Locator(".complete-header"))                                 // Teşekkür mesajı
            .ToHaveTextAsync("Thank you for your order!");    }
}