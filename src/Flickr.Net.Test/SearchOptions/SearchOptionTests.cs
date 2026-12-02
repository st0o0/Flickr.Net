using Flickr.Net.Enums;
using Flickr.Net.Internals.Extensions;

namespace Flickr.Net.Test.SearchOptions;

public class SearchOptionTests
{
    [Fact]
    public void PartialSearchOptionsToDictionary()
    {
        var uploadDate = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc);

        var options = new PartialSearchOptions
        {
            Extras = PhotoSearchExtras.All,
            MaxTakenDate = DateTime.UnixEpoch,
            MinTakenDate = DateTime.UnixEpoch,
            MaxUploadDate = uploadDate,
            MinUploadDate = uploadDate,
            Page = 2,
            PerPage = 3,
            PrivacyFilter = PrivacyFilter.PublicPhotos,
            SortOrder = PhotoSearchSortOrder.Relevance
        };

        var result = options.ToDictionary();

        Assert.Equal("1705276800", result["min_uploaded_date"]);
        Assert.Equal("1705276800", result["max_uploaded_date"]);
        Assert.Equal("1970-01-01 00:00:00", result["min_taken_date"]);
        Assert.Equal("1970-01-01 00:00:00", result["max_taken_date"]);
        Assert.NotEmpty(result["extras"]);
        Assert.NotEmpty(result["sort"]);
        Assert.NotEmpty(result["per_page"]);
        Assert.Equal("3", result["per_page"]);
        Assert.NotEmpty(result["page"]);
        Assert.Equal("2", result["page"]);
        Assert.NotEmpty(result["privacy_filter"]);
    }

    [Fact]
    public void PhotoSearchOptionsToDictionary()
    {
        var uploadDate = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc);

        var options = new PhotoSearchOptions
        {
            Extras = PhotoSearchExtras.All,
            MaxTakenDate = DateTime.UnixEpoch,
            MinTakenDate = DateTime.UnixEpoch,
            MaxUploadDate = uploadDate,
            MinUploadDate = uploadDate,
            Page = 2,
            PerPage = 3,
            PrivacyFilter = PrivacyFilter.PublicPhotos,
            SortOrder = PhotoSearchSortOrder.Relevance
        };

        var result = options.ToDictionary();

        Assert.NotEmpty(result["min_upload_date"]);
        Assert.Equal("1705276800", result["min_upload_date"]);
        Assert.NotEmpty(result["max_upload_date"]);
        Assert.Equal("1705276800", result["max_upload_date"]);
        Assert.Equal("1970-01-01 00:00:00", result["min_taken_date"]);
        Assert.Equal("1970-01-01 00:00:00", result["max_taken_date"]);
        Assert.NotEmpty(result["extras"]);
        Assert.NotEmpty(result["sort"]);
        Assert.NotEmpty(result["per_page"]);
        Assert.Equal("3", result["per_page"]);
        Assert.NotEmpty(result["page"]);
        Assert.Equal("2", result["page"]);
        Assert.NotEmpty(result["privacy_filter"]);
    }

    [Fact]
    public void Tests()
    {
        const PhotoSearchExtras t = PhotoSearchExtras.DateUploaded;
        Assert.False(t.HasFlag(PhotoSearchExtras.License));
        Assert.True(PhotoSearchExtras.All.HasFlag(t));
    }
}
