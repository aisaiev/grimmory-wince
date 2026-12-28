using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Grimmory.Models
{
    /// <summary>
    /// Login response model
    /// </summary>
    public class LoginResponse
    {
        [JsonProperty("accessToken")]
        public string AccessToken { get; set; }

        [JsonProperty("refreshToken")]
        public string RefreshToken { get; set; }

        [JsonProperty("isDefaultPassword")]
        public string IsDefaultPassword { get; set; }
    }

    /// <summary>
    /// Error response model
    /// </summary>
    public class ErrorResponse
    {
        [JsonProperty("message")]
        public string Message { get; set; }
    }

    /// <summary>
    /// Create physical book response model
    /// </summary>
    public class CreatePhysicalBookResponse
    {
        [JsonProperty("id")]
        public int Id { get; set; }
    }

    /// <summary>
    /// Book search response model
    /// </summary>
    public class BookResponse
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("metadata")]
        public BookMetadata Metadata { get; set; }

        [JsonProperty("readStatus")]
        public string ReadStatus { get; set; }

        /// <summary>1 to 10, shown as half stars (9 is 4.5 stars); null if not rated</summary>
        [JsonProperty("personalRating")]
        public int? PersonalRating { get; set; }

        [JsonProperty("libraryName")]
        public string LibraryName { get; set; }

        [JsonProperty("shelves")]
        public List<ShelfResponse> Shelves { get; set; }

        [JsonProperty("addedOn")]
        public string AddedOn { get; set; }

        [JsonProperty("dateFinished")]
        public string DateFinished { get; set; }

        [JsonProperty("isPhysical")]
        public bool? IsPhysical { get; set; }

        [JsonProperty("primaryFile")]
        public BookFileResponse PrimaryFile { get; set; }
    }

    /// <summary>
    /// Shelf the book is on
    /// </summary>
    public class ShelfResponse
    {
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>
    /// Main file of an electronic book
    /// </summary>
    public class BookFileResponse
    {
        [JsonProperty("bookType")]
        public string BookType { get; set; }
    }

    /// <summary>
    /// Page of books returned by the search endpoint
    /// </summary>
    public class BookPageResponse
    {
        [JsonProperty("content")]
        public List<BookResponse> Content { get; set; }
    }

    /// <summary>
    /// Facet values response model (used to list tags)
    /// </summary>
    public class FacetGroupsResponse
    {
        [JsonProperty("facets")]
        public List<FacetGroup> Facets { get; set; }
    }

    /// <summary>
    /// Single facet with its values
    /// </summary>
    public class FacetGroup
    {
        [JsonProperty("links")]
        public List<FacetValue> Links { get; set; }
    }

    /// <summary>
    /// Single facet value
    /// </summary>
    public class FacetValue
    {
        [JsonProperty("value")]
        public string Value { get; set; }
    }

    /// <summary>
    /// Book metadata model
    /// </summary>
    public class BookMetadata
    {
        [JsonProperty("bookId")]
        public int BookId { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("subtitle")]
        public string Subtitle { get; set; }

        [JsonProperty("publisher")]
        public string Publisher { get; set; }

        [JsonProperty("publishedDate")]
        public string PublishedDate { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("seriesName")]
        public string SeriesName { get; set; }

        [JsonProperty("seriesNumber")]
        public double? SeriesNumber { get; set; }

        [JsonProperty("pageCount")]
        public int? PageCount { get; set; }

        [JsonProperty("language")]
        public string Language { get; set; }

        [JsonProperty("categories")]
        public List<string> Categories { get; set; }

        [JsonProperty("isbn13")]
        public string Isbn13 { get; set; }

        [JsonProperty("isbn10")]
        public string Isbn10 { get; set; }

        [JsonProperty("authors")]
        public List<string> Authors { get; set; }

        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
    }

    /// <summary>
    /// ISBN lookup response model
    /// </summary>
    public class IsbnLookupResponse
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("subtitle")]
        public string Subtitle { get; set; }

        [JsonProperty("publisher")]
        public string Publisher { get; set; }

        [JsonProperty("publishedDate")]
        public string PublishedDate { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("isbn13")]
        public string Isbn13 { get; set; }

        [JsonProperty("isbn10")]
        public string Isbn10 { get; set; }

        [JsonProperty("pageCount")]
        public int PageCount { get; set; }

        [JsonProperty("language")]
        public string Language { get; set; }

        [JsonProperty("goodreadsId")]
        public string GoodreadsId { get; set; }

        [JsonProperty("goodreadsRating")]
        public double GoodreadsRating { get; set; }

        [JsonProperty("goodreadsReviewCount")]
        public int GoodreadsReviewCount { get; set; }

        [JsonProperty("authors")]
        public List<string> Authors { get; set; }

        [JsonProperty("categories")]
        public List<string> Categories { get; set; }

        [JsonProperty("provider")]
        public string Provider { get; set; }

        [JsonProperty("thumbnailUrl")]
        public string ThumbnailUrl { get; set; }
    }
}
