using DotnetTestAutomationDemo.Tests.Pages;

namespace DotnetTestAutomationDemo.Tests;

[TestFixture]
public class InventoryTests : BaseTest                  // ": BaseTest" = Chrome aç/kapa işi buradan gelir
{
    private LoginPage _loginPage = null!;
    private InventoryPage _inventoryPage = null!;

    [SetUp]
    public void SetUp()                                 // BaseTest'in [SetUp]'ından SONRA çalışır (Chrome zaten açık)
    {
        _loginPage = new LoginPage(Driver);             // Driver, BaseTest'ten geliyor
        _inventoryPage = new InventoryPage(Driver);

        _loginPage.Open();
        _loginPage.Login("standard_user", "secret_sauce");
    }

    [Test]
    public void InventoryPage_AfterLogin_ShowsProductsTitle()
    {
        Assert.That(_inventoryPage.GetPageTitle(), Is.EqualTo("Products"));
    }

    [Test]
    public void AddBackpack_ToCart_ShowsOneInBadge()
    {
        _inventoryPage.AddBackpackToCart();

        Assert.That(_inventoryPage.GetCartBadgeCount(), Is.EqualTo(1));
    }
}