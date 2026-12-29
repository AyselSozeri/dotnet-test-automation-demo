using DotnetTestAutomationDemo.Tests.Pages;

namespace DotnetTestAutomationDemo.Tests;

[TestFixture]
public class LoginTests : BaseTest
{
    private LoginPage _loginPage = null!;

    [SetUp]
    public void SetUp()
    {
        _loginPage = new LoginPage(Driver);
        _loginPage.Open();
    }

    [Test]
    public void LoginPage_Opens_HasCorrectTitle()
    {
        Assert.That(Driver.Title, Is.EqualTo("Swag Labs"));
    }

    [Test]
    public void Login_ValidUser_GoesToInventoryPage()
    {
        _loginPage.Login("standard_user", "secret_sauce");

        Assert.That(Driver.Url, Does.Contain("inventory.html"));
    }

    [TestCase("locked_out_user", "secret_sauce", "locked out")]           // Kilitli kullanıcı
    [TestCase("standard_user", "wrong_password", "do not match")]         // Yanlış şifre
    [TestCase("", "secret_sauce", "Username is required")]                // Kullanıcı adı boş
    [TestCase("standard_user", "", "Password is required")]               // Şifre boş
    public void Login_InvalidCredentials_ShowsErrorMessage(string username, string password, string expectedMessagePart)
    {
        _loginPage.Login(username, password);

        Assert.That(_loginPage.GetErrorMessage(), Does.Contain(expectedMessagePart));   // Hata mesajı beklenen parçayı içermeli
    }
}