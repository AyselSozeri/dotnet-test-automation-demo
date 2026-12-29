using AventStack.ExtentReports;                                  // Rapor ana sınıfları
using AventStack.ExtentReports.Reporter;                         // HTML üreten "Spark" raporlayıcı

namespace DotnetTestAutomationDemo.Tests.Utils;

public static class ReportManager
{
    private static readonly string ReportFile = Path.Combine(    // Rapor dosyasının yolu:
        TestContext.CurrentContext.WorkDirectory,                // bin\Debug\net10.0 klasörü
        "Reports", "TestReport.html");                           // ...\Reports\TestReport.html

    private static readonly ExtentReports Extent = CreateExtent();   // Sınıf ilk kullanıldığında BİR KEZ oluşur

    public static string FilePath => ReportFile;                 // Dışarıdan rapor yolunu okumak için

    private static ExtentReports CreateExtent()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(ReportFile)!);   // Reports klasörü yoksa oluştur

        var spark = new ExtentSparkReporter(ReportFile);         // HTML dosyasını yazacak raporlayıcı
        spark.Config.DocumentTitle = "Test Automation Report";   // Tarayıcı sekmesi başlığı
        spark.Config.ReportName = "SauceDemo UI Tests";          // Rapor sayfasındaki başlık

        var extent = new ExtentReports();                        // Ana rapor nesnesi
        extent.AttachReporter(spark);                            // HTML raporlayıcıyı bağla
        extent.AddSystemInfo("Browser", TestSettings.Browser);   // Rapor üstüne bilgi: hangi tarayıcı
        extent.AddSystemInfo("Base URL", TestSettings.BaseUrl);  // ve hangi adres test edildi
        return extent;
    }

    public static ExtentTest CreateTest(string name)             // Rapora yeni bir test satırı ekler
    {
        return Extent.CreateTest(name);
    }

    public static void Flush()                                   // Bellekteki sonuçları HTML dosyasına yazar
    {
        Extent.Flush();
    }
}