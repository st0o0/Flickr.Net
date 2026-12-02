using Flickr.Net.IntegrationTest.Fixtures;

namespace Flickr.Net.IntegrationTest;

public class GalleriesTests(WireMockFixture fixture) : IClassFixture<WireMockFixture>
{
    [Fact]
    public async Task GetInfoAsync_ReturnsGalleryInfo()
    {
        fixture.Reset();
        fixture.StubFlickrMethod("flickr.galleries.getInfo", """
            {"stat":"ok","gallery":{"id":"gallery1","url":"http://example.com","title":{"_content":"Test Gallery"},"description":{"_content":"desc"}}}
            """);

        using var client = fixture.CreateClient();
        var result = await client.Galleries.GetInfoAsync("gallery1", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal("gallery1", (string)result.Id);
        Assert.Equal("http://example.com", result.Url);
        Assert.Equal("Test Gallery", result.Title.Content);
        Assert.Equal("desc", result.Description.Content);
    }

    [Fact]
    public async Task GetListAsync_ReturnsGalleries()
    {
        fixture.Reset();
        fixture.StubFlickrMethod("flickr.galleries.getList", """
            {"stat":"ok","galleries":{"page":1,"pages":1,"perpage":10,"total":1,"user_id":"user1","gallery":[{"id":"g1","title":{"_content":"Gallery 1"}}]}}
            """);

        using var client = fixture.CreateClient();
        var result = await client.Galleries.GetListAsync("user1", cancellationToken: TestContext.Current.CancellationToken);

        Assert.NotNull(result);
        Assert.Single(result.Values);
    }

    [Fact]
    public async Task AddPhotoAsync_Succeeds()
    {
        fixture.Reset();
        fixture.StubFlickrMethod("flickr.galleries.addPhoto", """{"stat":"ok"}""");

        using var client = fixture.CreateClient();
        await client.Galleries.AddPhotoAsync("gallery1", "p1", "Nice photo!", cancellationToken: TestContext.Current.CancellationToken);

        fixture.AssertRestRequest("flickr.galleries.addPhoto", ("gallery_id", "gallery1"), ("photo_id", "p1"), ("comment", "Nice photo!"));
    }

    [Fact]
    public async Task GetPhotosAsync_ReturnsGalleryPhotos()
    {
        fixture.Reset();
        fixture.StubFlickrMethod("flickr.galleries.getPhotos", """
            {"stat":"ok","photos":{"page":1,"pages":1,"perpage":10,"total":1,"photo":[{"id":"p1"}]}}
            """);

        using var client = fixture.CreateClient();
        var result = await client.Galleries.GetPhotosAsync("gallery1", cancellationToken: TestContext.Current.CancellationToken);

        Assert.NotNull(result);
        Assert.Single(result.Values);
    }
}
