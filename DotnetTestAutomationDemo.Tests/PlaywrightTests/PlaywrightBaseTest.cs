using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework.Interfaces;

namespace DotnetTestAutomationDemo.Tests.PlaywrightTests;

public abstract class PlaywrightBaseTest : PageTest                          // PageTest'in üstüne ortak mantık ekliyoruz
{
    [SetUp]
    public async Task StartTracing()
    {
        await Context.Tracing.StartAsync(new TracingStartOptions             // Her testten önce iz kaydını başlat
        {
            Screenshots = true,                                              // Her adımda ekran görüntüsü al
            Snapshots = true,                                                // Sayfanın HTML durumunu (DOM) kaydet
            Sources = true                                                   // Test kodunu da ekle
        });
    }

    [TearDown]
    public async Task StopTracing()
    {
        var failed = TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed;   // Test kırıldı mı?

        string? tracePath = null;                                            // Varsayılan: kaydetme
        if (failed)
        {
            var safeName = string.Concat(TestContext.CurrentContext.Test.Name                 // Dosya adındaki yasak
                .Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));          // karakterleri _ yap
            tracePath = Path.Combine(TestContext.CurrentContext.WorkDirectory, "Traces", $"{safeName}.zip");
        }

        await Context.Tracing.StopAsync(new TracingStopOptions { Path = tracePath });         // Path null ise kayıt atılır, doluysa zip kaydedilir
    }
}