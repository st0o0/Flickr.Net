using System.Net;
using System.Web;
using Flickr.Net.Configuration;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace Flickr.Net.IntegrationTest.Fixtures;

public sealed class WireMockFixture : IAsyncLifetime
{
    private WireMockServer _server = null!;

    public string ServerUrl => _server.Url!;

    public ValueTask InitializeAsync()
    {
        _server = WireMockServer.Start();
        return ValueTask.CompletedTask;
    }

    public ValueTask DisposeAsync()
    {
        _server.Stop();
        _server.Dispose();
        return ValueTask.CompletedTask;
    }

    public FlickrClient CreateClient(string apiKey = "test-api-key", string? sharedSecret = null, TimeProvider? timeProvider = null)
    {
        var config = new FlickrConfiguration
        {
            ApiKey = apiKey,
            SharedSecret = sharedSecret!
        };

        return new FlickrClient(config)
        {
            BaseUri = new Uri(ServerUrl + "/services/rest/"),
            UploadUrl = ServerUrl + "/services/upload/",
            ReplaceUrl = ServerUrl + "/services/replace/",
            AuthUrl = ServerUrl + "/services/auth/",
            TimeProvider = timeProvider ?? TimeProvider.System
        };
    }

    public FlickrClient CreateAuthenticatedClient(
        string apiKey = "test-api-key",
        string sharedSecret = "test-secret",
        string oauthToken = "test-oauth-token",
        string oauthTokenSecret = "test-oauth-token-secret",
        TimeProvider? timeProvider = null)
    {
        var client = CreateClient(apiKey, sharedSecret, timeProvider);
        client.FlickrSettings.OAuthAccessToken = oauthToken;
        client.FlickrSettings.OAuthAccessTokenSecret = oauthTokenSecret;
        return client;
    }

    public void StubFlickrMethod(string methodName, string responseJson)
    {
        _server
            .Given(Request.Create()
                .WithPath("/services/rest/")
                .UsingPost()
                .WithBody(body => body?.Contains($"method={Uri.EscapeDataString(methodName)}") == true
                               || body?.Contains($"method={methodName}") == true))
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBody(responseJson));
    }

    public void StubFlickrError(string methodName, int code, string message)
    {
        var errorJson = $$"""{"stat":"fail","code":{{code}},"message":"{{message}}"}""";
        StubFlickrMethod(methodName, errorJson);
    }

    public void StubUpload(string responseXml)
    {
        _server
            .Given(Request.Create()
                .WithPath("/services/upload/")
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "text/xml")
                .WithBody(responseXml));
    }

    public void StubReplace(string responseXml)
    {
        _server
            .Given(Request.Create()
                .WithPath("/services/replace/")
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "text/xml")
                .WithBody(responseXml));
    }

    public void StubHttpError(int statusCode)
    {
        _server
            .Given(Request.Create()
                .WithPath("/services/rest/")
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(statusCode)
                .WithBody("Server Error"));
    }

    public void Reset() => _server.Reset();

    public IReadOnlyList<WireMock.Logging.ILogEntry> LogEntries => _server.LogEntries.ToList();

    /// <summary>
    /// Asserts that exactly one POST to the REST endpoint was sent for <paramref name="methodName"/>
    /// and that its form body carries every expected parameter with the given value.
    /// </summary>
    public void AssertRestRequest(string methodName, params (string Name, string Value)[] expectedParameters)
    {
        var matching = LogEntries
            .Where(entry => entry.RequestMessage?.Path == "/services/rest/"
                            && entry.RequestMessage.Method == "POST"
                            && HttpUtility.ParseQueryString(entry.RequestMessage.Body ?? string.Empty)["method"] == methodName)
            .ToList();

        var sent = Assert.Single(matching);
        var form = HttpUtility.ParseQueryString(sent.RequestMessage!.Body!);

        foreach (var (name, value) in expectedParameters)
        {
            Assert.Equal(value, form[name]);
        }
    }
}
