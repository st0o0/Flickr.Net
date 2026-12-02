using Flickr.Net.IntegrationTest.Fixtures;

namespace Flickr.Net.IntegrationTest;

public class OAuthTests(WireMockFixture fixture) : IClassFixture<WireMockFixture>
{
    [Fact]
    public async Task CheckTokenAsync_Returns_OAuth()
    {
        fixture.Reset();
        fixture.StubFlickrMethod("flickr.auth.oauth.checkToken", """
            {
              "stat": "ok",
              "oauth": {
                "token": "test-token",
                "perms": "write",
                "user": {
                  "nsid": "user1",
                  "username": "testuser",
                  "fullname": "Test User"
                }
              }
            }
            """);

        using var client = fixture.CreateAuthenticatedClient();
        var result = await client.OAuth.CheckTokenAsync(cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal("test-token", result.Token);
        Assert.Equal(Enums.AuthLevel.Write, result.Perms);
        Assert.Equal("user1", (string)result.User!.Id);
        Assert.Equal("testuser", result.User.UserName);
        Assert.Equal("Test User", result.User.FullName);
    }

    [Fact]
    public async Task CheckTokenAsync_Signs_With_TimeProvider_Timestamp()
    {
        fixture.Reset();
        fixture.StubFlickrMethod("flickr.auth.oauth.checkToken", """{"stat":"ok","oauth":{"token":"test-token","perms":"write"}}""");

        // 2024-01-15T00:00:00Z
        using var client = fixture.CreateAuthenticatedClient(timeProvider: new FixedTimeProvider(new DateTimeOffset(2024, 1, 15, 0, 0, 0, TimeSpan.Zero)));
        await client.OAuth.CheckTokenAsync(cancellationToken: TestContext.Current.CancellationToken);

        fixture.AssertRestRequest("flickr.auth.oauth.checkToken");
        var logEntry = Assert.Single(fixture.LogEntries);
        var authorization = Assert.Single(logEntry.RequestMessage!.Headers!["Authorization"]);
        Assert.Contains("oauth_timestamp=\"1705276800\"", authorization);
    }
}
