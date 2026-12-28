using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Text;
using Grimmory.Models;
using Newtonsoft.Json;

namespace Grimmory.Services
{
    static class ApiService
    {
        private const int RequestTimeoutMs = 10000;

        // The server asks several metadata sites in turn, and downloads the cover of a new book
        private const int SlowRequestTimeoutMs = 60000;
        private const int SearchPageSize = 20;
        private const int TagPageSize = 100; // server maximum
        private const int MaxTagPages = 10;

        private static readonly object SessionLock = new object();
        private static string _serverAddress = String.Empty;

        // Credentials of the current session, kept in memory to log in again when the token expires
        private static string _username;
        private static string _password;

        public static string AccessToken { get; private set; }

        public static string ServerAddress
        {
            get { return _serverAddress; }
            set
            {
                lock (SessionLock)
                {
                    // Never send one server's token or password to another
                    if (_serverAddress != value)
                        ClearSession();

                    _serverAddress = value;
                }
            }
        }

        static ApiService()
        {
            AccessToken = String.Empty;
        }

        public static ApiResult Login(string username, string password)
        {
            try
            {
                Authenticate(username, password);
                return new ApiResult(true, null);
            }
            catch (WebException ex)
            {
                return new ApiResult(false, ReadWebExceptionMessage(ex));
            }
            catch (Exception ex)
            {
                return new ApiResult(false, SanitizeErrorMessage(ex.Message));
            }
        }

        private static void Authenticate(string username, string password)
        {
            lock (SessionLock)
            {
                HttpWebRequest request = CreateRequest("/api/v1/auth/login", "POST");
                WriteJsonBody(request, new LoginRequest { Username = username, Password = password });

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    LoginResponse authData = ReadJsonResponse<LoginResponse>(response);
                    if (authData == null || string.IsNullOrEmpty(authData.AccessToken))
                    {
                        throw new InvalidOperationException("Token is empty");
                    }

                    AccessToken = authData.AccessToken;
                    _username = username;
                    _password = password;
                }
            }
        }

        private static void ClearSession()
        {
            AccessToken = String.Empty;
            _username = null;
            _password = null;
        }

        /// <summary>
        /// Log in again after the server rejected a token. Does nothing if another
        /// request has already replaced that token.
        /// </summary>
        private static void RenewSession(string rejectedToken)
        {
            lock (SessionLock)
            {
                if (!string.IsNullOrEmpty(AccessToken) && AccessToken != rejectedToken)
                    return;

                if (string.IsNullOrEmpty(_username))
                    throw new InvalidOperationException("Session expired. Please connect again.");

                try
                {
                    Authenticate(_username, _password);
                }
                catch (WebException ex)
                {
                    if (IsUnauthorized(ex))
                    {
                        // The password no longer works. Retrying on every scan would only
                        // trigger the server's login rate limit.
                        ex.Response.Close();
                        ClearSession();
                        throw new InvalidOperationException("Session expired and the saved login was rejected. Check the password and connect again.");
                    }

                    throw;
                }
            }
        }

        private static bool IsUnauthorized(WebException ex)
        {
            HttpWebResponse response = ex.Response as HttpWebResponse;
            return response != null && response.StatusCode == HttpStatusCode.Unauthorized;
        }

        /// <summary>
        /// Send an authenticated request. If the token has expired, log in again and
        /// repeat the request once. A 401 means the server has not processed it, so
        /// repeating is safe for updates too.
        /// </summary>
        private static HttpWebResponse SendAuthorized(string path, string method, object payload)
        {
            return SendAuthorized(path, method, payload, RequestTimeoutMs);
        }

        private static HttpWebResponse SendAuthorized(string path, string method, object payload, int timeoutMs)
        {
            string token = AccessToken;

            try
            {
                return SendWithToken(path, method, payload, token, timeoutMs);
            }
            catch (WebException ex)
            {
                if (!IsUnauthorized(ex))
                    throw;

                // Release the connection: only a few are allowed per server
                ex.Response.Close();
            }

            RenewSession(token);
            return SendWithToken(path, method, payload, AccessToken, timeoutMs);
        }

        private static HttpWebResponse SendWithToken(string path, string method, object payload, string token, int timeoutMs)
        {
            HttpWebRequest request = CreateRequest(path, method);
            request.Timeout = timeoutMs;
            request.Headers.Add("Authorization", "Bearer " + token);

            if (payload != null)
            {
                WriteJsonBody(request, payload);
            }

            return (HttpWebResponse)request.GetResponse();
        }

        /// <summary>
        /// Find a book by ISBN using the server-side search.
        /// Also matches books stored under the other form (ISBN-10 or ISBN-13).
        /// Succeeds with a null book if nothing matches.
        /// </summary>
        public static BookApiResult FindBookByIsbn(string isbn)
        {
            if (string.IsNullOrEmpty(AccessToken))
            {
                return new BookApiResult(false, "Not authenticated", null);
            }

            try
            {
                string normalized = IsbnHelper.Normalize(isbn);
                string alternative = IsbnHelper.GetAlternative(normalized);

                // Stored ISBNs may contain hyphens, which a plain search misses. The server passes
                // "%" through to SQL LIKE, so "9%7%8..." finds them. Tried last, as a fallback.
                string[] queries = new string[]
                {
                    normalized,
                    alternative,
                    AllowSeparators(normalized),
                    AllowSeparators(alternative)
                };

                foreach (string query in queries)
                {
                    if (query.Length == 0)
                        continue;

                    BookResponse book = SearchExactIsbn(query, normalized, alternative);
                    if (book != null)
                    {
                        return new BookApiResult(true, null, book);
                    }
                }

                return new BookApiResult(true, null, null);
            }
            catch (WebException ex)
            {
                return new BookApiResult(false, ReadWebExceptionMessage(ex), null);
            }
            catch (Exception ex)
            {
                return new BookApiResult(false, SanitizeErrorMessage(ex.Message), null);
            }
        }

        private static string AllowSeparators(string isbn)
        {
            StringBuilder pattern = new StringBuilder(isbn.Length * 2);
            for (int i = 0; i < isbn.Length; i++)
            {
                if (i > 0)
                    pattern.Append('%');
                pattern.Append(isbn[i]);
            }
            return pattern.ToString();
        }

        private static BookResponse SearchExactIsbn(string query, string isbn, string alternative)
        {
            string path = string.Format("/api/v1/books/page?query={0}&size={1}", Uri.EscapeDataString(query), SearchPageSize);

            using (HttpWebResponse response = SendAuthorized(path, "GET", null))
            {
                BookPageResponse page = ReadJsonResponse<BookPageResponse>(response);
                if (page == null || page.Content == null)
                {
                    throw new InvalidOperationException("Invalid response from server");
                }

                // The server matches substrings in titles, tags etc. too, so check the ISBN itself
                foreach (BookResponse book in page.Content)
                {
                    if (book.Metadata != null &&
                        (IsSameIsbn(book.Metadata.Isbn13, isbn, alternative) || IsSameIsbn(book.Metadata.Isbn10, isbn, alternative)))
                    {
                        return book;
                    }
                }

                return null;
            }
        }

        private static bool IsSameIsbn(string stored, string isbn, string alternative)
        {
            string normalized = IsbnHelper.Normalize(stored);
            return normalized.Length > 0 && (normalized == isbn || normalized == alternative);
        }

        /// <summary>
        /// Get the names of all tags in use, without downloading the books (Grimmory 3.6.0 or newer)
        /// </summary>
        public static TagsApiResult GetAllTags()
        {
            if (string.IsNullOrEmpty(AccessToken))
            {
                return new TagsApiResult(false, "Not authenticated", null);
            }

            try
            {
                List<string> tags = new List<string>();

                for (int page = 0; page < MaxTagPages; page++)
                {
                    string path = string.Format("/api/v1/books/facets/tag?page={0}&size={1}", page, TagPageSize);
                    int received = 0;

                    using (HttpWebResponse response = SendAuthorized(path, "GET", null))
                    {
                        FacetGroupsResponse facets = ReadJsonResponse<FacetGroupsResponse>(response);
                        if (facets != null && facets.Facets != null && facets.Facets.Count > 0 && facets.Facets[0].Links != null)
                        {
                            foreach (FacetValue value in facets.Facets[0].Links)
                            {
                                received++;
                                if (!string.IsNullOrEmpty(value.Value) && !tags.Contains(value.Value))
                                {
                                    tags.Add(value.Value);
                                }
                            }
                        }
                    }

                    if (received < TagPageSize)
                        break;
                }

                return new TagsApiResult(true, null, tags);
            }
            catch (WebException ex)
            {
                return new TagsApiResult(false, ReadWebExceptionMessage(ex), null);
            }
            catch (Exception ex)
            {
                return new TagsApiResult(false, SanitizeErrorMessage(ex.Message), null);
            }
        }

        public static Image GetBookCover(int bookId)
        {
            if (string.IsNullOrEmpty(AccessToken))
            {
                return null;
            }

            string path = string.Format("/api/v1/media/book/{0}/cover", bookId);

            try
            {
                using (HttpWebResponse response = SendAuthorized(path, "GET", null))
                {
                    using (Stream stream = response.GetResponseStream())
                    {
                        return new Bitmap(stream);
                    }
                }
            }
            catch
            {
                // Return null if image unavailable
                return null;
            }
        }

        public static CreateBookApiResult CreatePhysicalBook(int libraryId, string isbn, IsbnLookupResponse metadata)
        {
            if (string.IsNullOrEmpty(AccessToken))
            {
                return new CreateBookApiResult(false, "Not authenticated", -1);
            }

            try
            {
                CreatePhysicalBookRequest bookReq = new CreatePhysicalBookRequest
                {
                    LibraryId = libraryId,
                    Isbn = isbn
                };

                if (metadata != null)
                {
                    bookReq.Title = metadata.Title;
                    bookReq.Authors = metadata.Authors;
                    bookReq.Description = metadata.Description;
                    bookReq.Publisher = metadata.Publisher;
                    bookReq.PublishedDate = metadata.PublishedDate;
                    bookReq.Language = metadata.Language;
                    bookReq.PageCount = metadata.PageCount > 0 ? (int?)metadata.PageCount : null;
                    bookReq.Categories = metadata.Categories;
                    bookReq.ThumbnailUrl = metadata.ThumbnailUrl;
                }

                using (HttpWebResponse response = SendAuthorized("/api/v1/books/physical", "POST", bookReq, SlowRequestTimeoutMs))
                {
                    CreatePhysicalBookResponse createResponse = ReadJsonResponse<CreatePhysicalBookResponse>(response);
                    if (createResponse != null && createResponse.Id > 0)
                    {
                        return new CreateBookApiResult(true, null, createResponse.Id);
                    }

                    return new CreateBookApiResult(false, "Invalid response from server", -1);
                }
            }
            catch (WebException ex)
            {
                return new CreateBookApiResult(false, ReadWebExceptionMessage(ex), -1);
            }
            catch (Exception ex)
            {
                return new CreateBookApiResult(false, SanitizeErrorMessage(ex.Message), -1);
            }
        }

        /// <summary>
        /// Get a book with its description. Succeeds with a null book if it no longer exists.
        /// </summary>
        public static BookApiResult GetBookById(int bookId)
        {
            if (string.IsNullOrEmpty(AccessToken))
            {
                return new BookApiResult(false, "Not authenticated", null);
            }

            try
            {
                using (HttpWebResponse response = SendAuthorized(string.Format("/api/v1/books/{0}?withDescription=true", bookId), "GET", null))
                {
                    BookResponse book = ReadJsonResponse<BookResponse>(response);
                    return new BookApiResult(true, null, book);
                }
            }
            catch (WebException ex)
            {
                HttpWebResponse response = ex.Response as HttpWebResponse;
                if (response != null && response.StatusCode == HttpStatusCode.NotFound)
                {
                    response.Close();
                    return new BookApiResult(true, null, null);
                }

                return new BookApiResult(false, ReadWebExceptionMessage(ex), null);
            }
            catch (Exception ex)
            {
                return new BookApiResult(false, SanitizeErrorMessage(ex.Message), null);
            }
        }

        public static ApiResult UpdateBookStatus(List<int> bookIds, string status)
        {
            if (string.IsNullOrEmpty(AccessToken))
            {
                return new ApiResult(false, "Not authenticated");
            }

            try
            {
                UpdateBookStatusRequest statusReq = new UpdateBookStatusRequest
                {
                    BookIds = bookIds,
                    Status = status
                };

                using (HttpWebResponse response = SendAuthorized("/api/v1/books/status", "POST", statusReq))
                {
                    return new ApiResult(true, null);
                }
            }
            catch (WebException ex)
            {
                return new ApiResult(false, ReadWebExceptionMessage(ex));
            }
            catch (Exception ex)
            {
                return new ApiResult(false, SanitizeErrorMessage(ex.Message));
            }
        }

        /// <summary>
        /// Set the personal rating in half stars (1 to 10), or remove it with 0
        /// </summary>
        public static ApiResult UpdateBookRating(int bookId, int rating)
        {
            if (string.IsNullOrEmpty(AccessToken))
            {
                return new ApiResult(false, "Not authenticated");
            }

            try
            {
                List<int> ids = new List<int>();
                ids.Add(bookId);

                using (HttpWebResponse response = rating > 0
                    ? SendAuthorized("/api/v1/books/personal-rating", "PUT", new UpdateRatingRequest { Ids = ids, Rating = rating })
                    : SendAuthorized("/api/v1/books/reset-personal-rating", "POST", ids))
                {
                    return new ApiResult(true, null);
                }
            }
            catch (WebException ex)
            {
                return new ApiResult(false, ReadWebExceptionMessage(ex));
            }
            catch (Exception ex)
            {
                return new ApiResult(false, SanitizeErrorMessage(ex.Message));
            }
        }

        /// <summary>
        /// Look up book data by ISBN. Succeeds with null metadata if no source knows the book.
        /// </summary>
        public static IsbnLookupApiResult LookupIsbn(string isbn)
        {
            if (string.IsNullOrEmpty(AccessToken))
            {
                return new IsbnLookupApiResult(false, "Not authenticated", null);
            }

            try
            {
                IsbnLookupRequest lookupReq = new IsbnLookupRequest { Isbn = isbn };
                using (HttpWebResponse response = SendAuthorized("/api/v1/books/metadata/isbn-lookup", "POST", lookupReq, SlowRequestTimeoutMs))
                {
                    IsbnLookupResponse metadata = ReadJsonResponse<IsbnLookupResponse>(response);
                    return new IsbnLookupApiResult(true, null, metadata);
                }
            }
            catch (WebException ex)
            {
                HttpWebResponse response = ex.Response as HttpWebResponse;
                if (response != null && response.StatusCode == HttpStatusCode.NotFound)
                {
                    response.Close();
                    return new IsbnLookupApiResult(true, null, null);
                }

                return new IsbnLookupApiResult(false, ReadWebExceptionMessage(ex), null);
            }
            catch (Exception ex)
            {
                return new IsbnLookupApiResult(false, SanitizeErrorMessage(ex.Message), null);
            }
        }

        public static ApiResult UpdateBookTags(int bookId, List<string> tags)
        {
            if (string.IsNullOrEmpty(AccessToken))
            {
                return new ApiResult(false, "Not authenticated");
            }

            try
            {
                string path = string.Format("/api/v1/books/{0}/metadata?mergeCategories=false&replaceMode=REPLACE_WHEN_PROVIDED", bookId);

                UpdateBookTagsRequest tagsReq = new UpdateBookTagsRequest
                {
                    Metadata = new BookMetadataUpdate { Tags = tags },
                    ClearFlags = new ClearFlags { Tags = tags.Count > 0 ? false : true }
                };

                using (HttpWebResponse response = SendAuthorized(path, "PUT", tagsReq))
                {
                    return new ApiResult(true, null);
                }
            }
            catch (WebException ex)
            {
                return new ApiResult(false, ReadWebExceptionMessage(ex));
            }
            catch (Exception ex)
            {
                return new ApiResult(false, SanitizeErrorMessage(ex.Message));
            }
        }

        /// <summary>
        /// Set the subtitle, which cannot be given when a physical book is created
        /// </summary>
        public static ApiResult UpdateBookSubtitle(int bookId, string subtitle)
        {
            if (string.IsNullOrEmpty(AccessToken))
            {
                return new ApiResult(false, "Not authenticated");
            }

            try
            {
                string path = string.Format("/api/v1/books/{0}/metadata?mergeCategories=false&replaceMode=REPLACE_WHEN_PROVIDED", bookId);
                UpdateBookSubtitleRequest request = new UpdateBookSubtitleRequest
                {
                    Metadata = new BookSubtitleUpdate { Subtitle = subtitle },
                    ClearFlags = new ClearFlags()
                };

                using (HttpWebResponse response = SendAuthorized(path, "PUT", request))
                {
                    return new ApiResult(true, null);
                }
            }
            catch (WebException ex)
            {
                return new ApiResult(false, ReadWebExceptionMessage(ex));
            }
            catch (Exception ex)
            {
                return new ApiResult(false, SanitizeErrorMessage(ex.Message));
            }
        }

        private static HttpWebRequest CreateRequest(string path, string method)
        {
            string url = string.Format("http://{0}{1}", ServerAddress, path);
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = method;
            request.Timeout = RequestTimeoutMs;
            return request;
        }

        private static void WriteJsonBody(HttpWebRequest request, object payloadObject)
        {
            string jsonPayload = JsonConvert.SerializeObject(payloadObject);
            byte[] data = Encoding.UTF8.GetBytes(jsonPayload);
            request.ContentType = "application/json";
            request.ContentLength = data.Length;

            using (Stream stream = request.GetRequestStream())
            {
                stream.Write(data, 0, data.Length);
            }
        }

        private static T ReadJsonResponse<T>(HttpWebResponse response)
        {
            using (Stream responseStream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(responseStream))
            {
                string responseText = reader.ReadToEnd();
                return JsonConvert.DeserializeObject<T>(responseText);
            }
        }

        private static string ReadWebExceptionMessage(WebException ex)
        {
            // Devices often lack the texts of system errors, so give our own
            if (ex.Status == WebExceptionStatus.Timeout)
                return "The server did not answer in time.";
            if (ex.Response == null)
                return "Network request failed. Check server address and connection.";

            try
            {
                if (ex.Response != null)
                {
                    using (Stream stream = ex.Response.GetResponseStream())
                    {
                        if (stream != null)
                        {
                            using (StreamReader reader = new StreamReader(stream))
                            {
                                string body = reader.ReadToEnd();
                                if (!string.IsNullOrEmpty(body))
                                {
                                    return SanitizeErrorMessage(ReadServerMessage(body));
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
            }

            return SanitizeErrorMessage(ex.Message);
        }

        // The server describes errors as {"message": "...", ...}
        private static string ReadServerMessage(string body)
        {
            try
            {
                ErrorResponse error = JsonConvert.DeserializeObject<ErrorResponse>(body);
                if (error != null && !string.IsNullOrEmpty(error.Message))
                    return error.Message;
            }
            catch (Exception)
            {
                // Not JSON, e.g. a page of a proxy: show it as it is
            }

            return body;
        }

        private static string SanitizeErrorMessage(string message)
        {
            if (string.IsNullOrEmpty(message))
                return "Request failed";

            string sanitized = message;

            sanitized = MaskTokenQueryValue(sanitized);

            if (sanitized.IndexOf("http://", StringComparison.OrdinalIgnoreCase) >= 0 ||
                sanitized.IndexOf("https://", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Network request failed. Check server address and connection.";
            }

            return sanitized;
        }

        private static string MaskTokenQueryValue(string input)
        {
            const string tokenKey = "token=";
            int searchStart = 0;
            StringBuilder result = new StringBuilder(input);

            while (true)
            {
                int start = result.ToString().IndexOf(tokenKey, searchStart, StringComparison.OrdinalIgnoreCase);
                if (start < 0)
                    break;

                int valueStart = start + tokenKey.Length;
                int end = valueStart;
                while (end < result.Length)
                {
                    char c = result[end];
                    if (c == '&' || c == ' ' || c == '\n' || c == '\r' || c == '"' || c == '\'')
                        break;
                    end++;
                }

                result.Remove(valueStart, end - valueStart);
                result.Insert(valueStart, "***");
                searchStart = valueStart + 3;
            }

            return result.ToString();
        }
    }
}
