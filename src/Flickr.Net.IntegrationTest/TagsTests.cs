using Flickr.Net.IntegrationTest.Fixtures;

namespace Flickr.Net.IntegrationTest;

public class TagsTests(WireMockFixture fixture) : IClassFixture<WireMockFixture>
{
    [Fact]
    public async Task GetClustersAsync_ReturnsClusters()
    {
        fixture.Reset();
        fixture.StubFlickrMethod("flickr.tags.getClusters", """
            {"stat":"ok","clusters":{"source":"cat","total":"2","cluster":[{"total":"5","tag":[{"_content":"kitten"},{"_content":"pet"}]}]}}
            """);

        using var client = fixture.CreateClient();
        var result = await client.Tags.GetClustersAsync("cat", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal("cat", result.Source);
        Assert.Equal(2, result.Total);
        var cluster = Assert.Single(result.Values);
        Assert.Equal(5, cluster.Total);
        Assert.Equal(["kitten", "pet"], cluster.Tags.Select(t => t.Content));
    }

    [Fact]
    public async Task GetHotListAsync_ReturnsHottags()
    {
        fixture.Reset();
        fixture.StubFlickrMethod("flickr.tags.getHotList", """
            {"stat":"ok","hottags":{"period":"day","count":"2","tag":[{"score":"100","_content":"sunset"},{"score":"90","_content":"nature"}]}}
            """);

        using var client = fixture.CreateClient();
        var result = await client.Tags.GetHotListAsync(cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(["sunset", "nature"], result.Content!.Values.Select(t => t.Content));
    }

    [Fact]
    public async Task GetRelatedAsync_ReturnsTags()
    {
        fixture.Reset();
        fixture.StubFlickrMethod("flickr.tags.getRelated", """
            {"stat":"ok","tags":{"source":"cat","tag":[{"_content":"kitten"},{"_content":"pet"}]}}
            """);

        using var client = fixture.CreateClient();
        var result = await client.Tags.GetRelatedAsync("cat", cancellationToken: TestContext.Current.CancellationToken);

        Assert.NotNull(result);
        Assert.Equal(2, result.Values.Count);
    }

    [Fact]
    public async Task GetListUserRawAsync_ReturnsRawTags()
    {
        fixture.Reset();
        fixture.StubFlickrMethod("flickr.tags.getListUserRaw", """
            {"stat":"ok","tags":{"tag":[{"clean":"landscape","raw":[{"_content":"Landscape"}]}]}}
            """);

        using var client = fixture.CreateAuthenticatedClient();
        var result = await client.Tags.GetListUserRawAsync(cancellationToken: TestContext.Current.CancellationToken);

        var tag = Assert.Single(result.Values);
        Assert.Equal("landscape", tag.Clean);
        Assert.Equal("Landscape", Assert.Single(tag.Raw!).Content);
    }
}
