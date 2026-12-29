using Microsoft.Extensions.Configuration;

namespace DotnetTestAutomationDemo.Tests.Utils;

public static class TestSettings
{
    private static readonly IConfiguration Config = new ConfigurationBuilder()           // Ayar dosyasını okuyan nesne
        .SetBasePath(Path.Combine(AppContext.BaseDirectory, "Config"))                   // Dosya, derlenen klasörün içindeki Config'de
        .AddJsonFile("appsettings.json", optional: false)                                // 1. kaynak: JSON dosyası (dosya yoksa hata ver)
        .AddEnvironmentVariables(prefix: "TEST_")                                        // YENİ: 2. kaynak: TEST_ ile başlayan ortam değişkenleri (JSON'u ezer)
        .Build();

    public static string BaseUrl =>                                                      // UI testlerinin adresi
        Config["BaseUrl"] ?? throw new InvalidOperationException("BaseUrl appsettings.json içinde bulunamadı");

    public static string ApiBaseUrl =>                                                   // API testlerinin adresi
        Config["ApiBaseUrl"] ?? throw new InvalidOperationException("ApiBaseUrl appsettings.json içinde bulunamadı");

    public static string Browser => Config["Browser"] ?? "chrome";                       // Yoksa chrome
    public static bool Headless => bool.Parse(Config["Headless"] ?? "false");            // Yoksa görünür mod
    public static int TimeoutSeconds => int.Parse(Config["TimeoutSeconds"] ?? "10");     // Yoksa 10 saniye
}