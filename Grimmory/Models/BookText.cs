using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Grimmory.Models
{
    /// <summary>
    /// Turns book data into short texts for the small screen. Missing values give empty strings.
    /// </summary>
    public static class BookText
    {
        public static string Join(List<string> values)
        {
            return values == null ? string.Empty : string.Join(", ", values.ToArray());
        }

        /// <summary>
        /// Date part of an ISO date or timestamp
        /// </summary>
        public static string Date(string iso)
        {
            if (string.IsNullOrEmpty(iso))
                return string.Empty;
            return iso.Length > 10 ? iso.Substring(0, 10) : iso;
        }

        /// <summary>
        /// Year, page count and language, e.g. "2024 - 256 p - uk"
        /// </summary>
        public static string Summary(BookMetadata metadata)
        {
            List<string> parts = new List<string>();

            string date = Date(metadata.PublishedDate);
            if (date.Length >= 4)
                parts.Add(date.Substring(0, 4));
            if (metadata.PageCount.HasValue && metadata.PageCount.Value > 0)
                parts.Add(metadata.PageCount.Value + " p");
            if (!string.IsNullOrEmpty(metadata.Language))
                parts.Add(ShortLanguage(metadata.Language));

            return string.Join(" \u00B7 ", parts.ToArray());
        }

        // Metadata sites give either a code or an English name; a code takes less space
        private static string ShortLanguage(string language)
        {
            switch (language.Trim().ToLower())
            {
                case "ukrainian": return "uk";
                case "english": return "en";
                case "polish": return "pl";
                case "german": return "de";
                case "french": return "fr";
                case "spanish": return "es";
                case "italian": return "it";
                case "czech": return "cs";
                case "russian": return "ru";
                default: return language;
            }
        }

        public static string Series(BookMetadata metadata)
        {
            if (string.IsNullOrEmpty(metadata.SeriesName))
                return string.Empty;
            if (!metadata.SeriesNumber.HasValue)
                return metadata.SeriesName;
            return metadata.SeriesName + " #" + metadata.SeriesNumber.Value.ToString("0.##", CultureInfo.InvariantCulture);
        }

        public static string Shelves(BookResponse book)
        {
            List<string> names = new List<string>();
            if (book.Shelves != null)
            {
                foreach (ShelfResponse shelf in book.Shelves)
                {
                    if (!string.IsNullOrEmpty(shelf.Name))
                        names.Add(shelf.Name);
                }
            }
            return Join(names);
        }

        /// <summary>
        /// Library and format, e.g. "Books, paper" or "Books, EPUB"
        /// </summary>
        public static string Library(BookResponse book)
        {
            List<string> parts = new List<string>();
            if (!string.IsNullOrEmpty(book.LibraryName))
                parts.Add(book.LibraryName);
            if (book.IsPhysical == true)
                parts.Add("paper");
            if (book.PrimaryFile != null && !string.IsNullOrEmpty(book.PrimaryFile.BookType))
                parts.Add(book.PrimaryFile.BookType);
            return Join(parts);
        }

        /// <summary>
        /// Plain text of a description that may contain HTML
        /// </summary>
        public static string FromHtml(string html)
        {
            if (string.IsNullOrEmpty(html))
                return string.Empty;

            StringBuilder text = new StringBuilder(html.Length);
            int i = 0;
            while (i < html.Length)
            {
                char c = html[i];
                int end = c == '<' && i + 1 < html.Length && (char.IsLetter(html[i + 1]) || html[i + 1] == '/' || html[i + 1] == '!')
                    ? html.IndexOf('>', i) : -1;
                if (end > 0)
                {
                    string tag = html.Substring(i + 1, end - i - 1).Trim().ToLower();
                    if (tag.StartsWith("br") || tag == "/p" || tag == "/div" || tag == "/li")
                        text.Append('\n');
                    i = end + 1;
                    continue;
                }
                if (c != '\r')
                    text.Append(c);
                i++;
            }

            text.Replace("&nbsp;", " ").Replace("&lt;", "<").Replace("&gt;", ">").Replace("&quot;", "\"");
            text.Replace("&#39;", "'").Replace("&apos;", "'").Replace("&laquo;", "\u00AB").Replace("&raquo;", "\u00BB");
            text.Replace("&mdash;", "\u2014").Replace("&ndash;", "\u2013").Replace("&hellip;", "...").Replace("&amp;", "&");

            string result = text.ToString();
            while (result.IndexOf("\n\n\n") >= 0)
                result = result.Replace("\n\n\n", "\n\n");

            return result.Trim();
        }
    }
}
