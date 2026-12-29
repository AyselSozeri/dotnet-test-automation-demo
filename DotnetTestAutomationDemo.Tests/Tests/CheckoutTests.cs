using DotnetTestAutomationDemo.Tests.Pages;

namespace DotnetTestAutomationDemo.Tests;

[TestFixture]
public class CheckoutTests : BaseTest
{
    [Test]
    public void CompleteCheckout_WithBackpack_ShowsThankYouMessage()
    {
        // 1. Giriş yap
        var loginPage = new LoginPage(Driver);
        loginPage.Open();
        loginPage.Login("standard_user", "secret_sauce");

        // 2. Ürünü sepete ekle
        var inventoryPage = new InventoryPage(Driver);
        inventoryPage.AddBackpackToCart();

        // 3. Sepete git, checkout'a bas
        var cartPage = inventoryPage.OpenCart();
        var infoPage = cartPage.ClickCheckout();

        // 4. Bilgileri doldur, devam et
        infoPage.FillInformation("Test", "User", "12345");
        var overviewPage = infoPage.ClickContinue();

        // 5. Siparişi tamamla
        var completePage = overviewPage.ClickFinish();

        // 6. Onay mesajını doğrula
        Assert.That(completePage.GetCompleteHeaderText(), Is.EqualTo("Thank you for your order!"));
    }
}