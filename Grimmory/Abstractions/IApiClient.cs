using System.Collections.Generic;
using System.Drawing;
using Grimmory.Models;

namespace Grimmory.Abstractions
{
    internal interface IApiClient
    {
        string AccessToken { get; }
        void SetServerAddress(string serverAddress);
        ApiResult Login(string username, string password);
        BookApiResult FindBookByIsbn(string isbn);
        TagsApiResult GetAllTags();
        Image GetBookCover(int bookId);
        CreateBookApiResult CreatePhysicalBook(int libraryId, string isbn, IsbnLookupResponse metadata);
        BookApiResult GetBookById(int bookId);
        ApiResult UpdateBookStatus(List<int> bookIds, string status);
        ApiResult UpdateBookRating(int bookId, int rating);
        IsbnLookupApiResult LookupIsbn(string isbn);
        ApiResult UpdateBookSubtitle(int bookId, string subtitle);
        ApiResult UpdateBookTags(int bookId, List<string> tags);
    }
}
