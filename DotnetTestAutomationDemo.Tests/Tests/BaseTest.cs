using AventStack.ExtentReports;
using DotnetTestAutomationDemo.Tests.Utils;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;

namespace DotnetTestAutomationDemo.Tests;

public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    private ExtentTest _reportTest = null!;                                  // YENİ: raporda bu teste ait kart

    [SetUp]
    public void BaseSetUp()
    {
        _reportTest = ReportManager.CreateTest(TestContext.CurrentContext.Test.Name);   // YENİ: rapora test kartı aç
        Driver = DriverFactory.Create();       // Ayarlara göre tarayıcıyı fabrika oluşturur
    }

    [TearDown]
    public void BaseTearDown()
    {
        var status = TestContext.CurrentContext.Result.Outcome.Status;       // YENİ: testin sonucu

        if (status == TestStatus.Failed)
        {
            var screenshotFile = SaveScreenshot();                           // Ekran görüntüsü al (artık dosya adını döndürüyor)
            _reportTest.Fail(TestContext.CurrentContext.Result.Message)      // YENİ: hata mesajını rapora yaz
                       .AddScreenCaptureFromPath(Path.Combine("..", "Screenshots", screenshotFile));   // YENİ: resmi rapora ekle
        }
        else if (status == TestStatus.Passed)
        {
            _reportTest.Pass("Test başarılı");                               // YENİ: geçtiyse rapora yaz
        }
        else
        {
            _reportTest.Skip("Test atlandı");                                // YENİ: diğer durumlar (atlanan vb.)
        }

        Driver.Quit();
        Driver.Dispose();
    }

    private string SaveScreenshot()                                          // DEĞİŞTİ: void yerine string döndürür
    {
        var folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "Screenshots");   // Klasör yolu
        Directory.CreateDirectory(folder);                                                     // Yoksa oluştur

        var safeName = string.Concat(TestContext.CurrentContext.Test.Name                      // Test adındaki ( " , gibi
            .Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));               // dosya adında yasak karakterleri _ yap

        var fileName = $"{safeName}_{DateTime.Now:HHmmss}.png";                                // Dosya adı: test adı + saat
        var path = Path.Combine(folder, fileName);

        ((ITakesScreenshot)Driver).GetScreenshot().SaveAsFile(path);                           // Ekran görüntüsünü PNG kaydet
        TestContext.AddTestAttachment(path);                                                   // Test sonucuna ek olarak bağla
        return fileName;                                                                       // YENİ: dosya adını geri ver
    }
}