using DotnetTestAutomationDemo.Tests.Pages;

namespace DotnetTestAutomationDemo.Tests;

[TestFixture]
public class CartTests : BaseTest
{
    private InventoryPage _inventoryPage = null!;

    [SetUp]
    public void SetUp()
    {
        var loginPage = new LoginPage(Driver);                // Sadece SetUp'ta kullanılacağı için yerel değişken
        _inventoryPage = new InventoryPage(Driver);

        loginPage.Open();
        loginPage.Login("standard_user", "secret_sauce");     // Test ürün sayfasında başlar
    }

    [Test]
    public void AddBackpack_OpenCart_ShowsBackpackInCart()
    {
        _inventoryPage.AddBackpackToCart();                   // 1. Çantayı sepete ekle
        var cartPage = _inventoryPage.OpenCart();             // 2. Sepeti aç (CartPage nesnesi döner)

        Assert.That(cartPage.GetFirstItemName(), Is.EqualTo("Sauce Labs Backpack"));   // 3. Sepetteki ürün adı doğru mu?
    }
}