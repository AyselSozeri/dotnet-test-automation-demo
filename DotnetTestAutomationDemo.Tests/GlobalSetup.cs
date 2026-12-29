using DotnetTestAutomationDemo.Tests.Utils;

namespace DotnetTestAutomationDemo.Tests;                  // Testlerimizle AYNI namespace: hepsini kapsar

[SetUpFixture]                                             // NUnit'e: bu sınıf tüm testlerin öncesi/sonrası içindir
public class GlobalSetup
{
    [OneTimeTearDown]                                      // Tüm testler bittikten sonra BİR KEZ çalışır
    public void WriteReport()
    {
        ReportManager.Flush();                             // Sonuçları HTML dosyasına yaz
        TestContext.Progress.WriteLine($"Rapor: {ReportManager.FilePath}");   // Rapor yolunu terminalde göster
    }
}