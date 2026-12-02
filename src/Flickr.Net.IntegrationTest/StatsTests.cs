using Flickr.Net.IntegrationTest.Fixtures;

namespace Flickr.Net.IntegrationTest;

public class StatsTests(WireMockFixture fixture) : IClassFixture<WireMockFixture>
{
    // 2024-01-15T00:00:00Z
    private static readonly DateTime _statsDate = new(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc);
    private const string StatsTimestamp = "1705276800";

    [Fact]
    public async Task GetPhotoStatsAsync_ReturnsStats()
    {
        fixture.Reset();
        fixture.StubFlickrMethod("flickr.stats.getPhotoStats", """
            {"stat":"ok","stats":{"views":"100","comments":"5","favorites":"10"}}
            """);

        using var client = fixture.CreateAuthenticatedClient();
        var result = await client.Stats.GetPhotoStatsAsync(_statsDate, "p1", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(100, result.Views);
        Assert.Equal(5, result.Comments);
        Assert.Equal(10, result.Favorites);

        fixture.AssertRestRequest("flickr.stats.getPhotoStats", ("date", StatsTimestamp), ("photo_id", "p1"));
    }

    [Fact]
    public async Task GetTotalViewsAsync_ReturnsViews()
    {
        fixture.Reset();
        fixture.StubFlickrMethod("flickr.stats.getTotalViews", """
            {"stat":"ok","stats":{"total":{"views":1000},"photos":{"views":500},"photostream":{"views":300},"sets":{"views":100},"collections":{"views":100}}}
            """);

        using var client = fixture.CreateAuthenticatedClient();
        var result = await client.Stats.GetTotalViewsAsync(_statsDate, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(1000, result.Total!.Views);
        Assert.Equal(500, result.Photos!.Views);
        Assert.Equal(300, result.Photostream!.Views);
        Assert.Equal(100, result.Sets!.Views);
        Assert.Equal(100, result.Collections!.Views);

        fixture.AssertRestRequest("flickr.stats.getTotalViews", ("date", StatsTimestamp));
    }

    [Fact]
    public async Task GetCsvFilesAsync_ReturnsCSVFiles()
    {
        fixture.Reset();
        fixture.StubFlickrMethod("flickr.stats.getCSVFiles", """
            {"stat":"ok","stats":{"csvfile":[{"href":"http://example.com/stats.csv","type":"daily","date":"2024-01-01"}]}}
            """);

        using var client = fixture.CreateAuthenticatedClient();
        var result = await client.Stats.GetCsvFilesAsync(cancellationToken: TestContext.Current.CancellationToken);

        Assert.NotNull(result);
    }
}
