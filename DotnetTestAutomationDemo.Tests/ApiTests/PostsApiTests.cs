using System.Net;                                                  // HttpStatusCode (200, 404 gibi kodlar) için
using System.Net.Http.Json;                                        // JSON gövde göndermek ve okumak için
using DotnetTestAutomationDemo.Tests.Models;                       // Post modelimiz
using DotnetTestAutomationDemo.Tests.Utils;                        // TestSettings için

namespace DotnetTestAutomationDemo.Tests.ApiTests;

public class PostsApiTests
{
    private HttpClient _client = null!;                                      // Sunucuya istek atan nesne

    [SetUp]
    public void Setup()
    {
        _client = new HttpClient { BaseAddress = new Uri(TestSettings.ApiBaseUrl) };   // Adres ayar dosyasından
        _client.DefaultRequestHeaders.UserAgent.ParseAdd("DotnetTestAutomationDemo");  // "Ben bir istemciyim" etiketi
    }

    [TearDown]
    public void TearDown()
    {
        _client.Dispose();                                                   // İstemciyi kapat
    }

    [Test]
    public async Task GetPost_ById_ReturnsCorrectPost()
    {
        var response = await _client.GetAsync("/posts/1");                   // GET isteği at: 1 numaralı gönderiyi iste

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));     // Durum kodu 200 mü?

        var post = await response.Content.ReadFromJsonAsync<Post>();         // JSON'u doğrudan Post nesnesine çevir
        Assert.That(post, Is.Not.Null);                                      // Çevrilebildi mi?

        Assert.Multiple(() =>
        {
            Assert.That(post!.Id, Is.EqualTo(1));                            // id 1 mi?
            Assert.That(post.UserId, Is.EqualTo(1));                         // userId 1 mi?
            Assert.That(post.Title, Is.Not.Empty);                           // title boş değil mi?
        });
    }

    [Test]
    public async Task GetAllPosts_ReturnsListOf100Posts()
    {
        var response = await _client.GetAsync("/posts");                     // Tüm gönderileri iste

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));     // 200 mü?

        var posts = await response.Content.ReadFromJsonAsync<List<Post>>();  // JSON listesini Post listesine çevir

        Assert.That(posts, Has.Count.EqualTo(100));                          // Listede 100 gönderi var mı?
    }

    [Test]
    public async Task GetPost_NonExistingId_Returns404()
    {
        var response = await _client.GetAsync("/posts/9999");                // Olmayan bir gönderiyi iste

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));   // 404 dönmeli
    }

    [Test]
    public async Task CreatePost_WithValidData_Returns201AndEchoesData()
    {
        var newPost = new { title = "Test baslik", body = "Test icerik", userId = 1 };   // Göndereceğimiz veri

        var response = await _client.PostAsync("/posts", JsonContent.Create(newPost));   // POST at: veriyi JSON'a çevirip gövdeye koy

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));   // 201 Created dönmeli

        var created = await response.Content.ReadFromJsonAsync<Post>();      // Cevabı Post nesnesine çevir
        Assert.That(created, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(created!.Title, Is.EqualTo("Test baslik"));          // Gönderdiğimiz başlık geri geldi mi?
            Assert.That(created.Body, Is.EqualTo("Test icerik"));            // İçerik geri geldi mi?
            Assert.That(created.UserId, Is.EqualTo(1));                      // userId geri geldi mi?
            Assert.That(created.Id, Is.EqualTo(101));                        // Sunucu yeni id atadı mı? (100 kayıt vardı, yenisi 101)
        });
    }
}