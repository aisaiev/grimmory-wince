using System;
using System.Text;

namespace Grimmory.Models
{
    /// <summary>
    /// Helper class for normalizing ISBNs and converting between ISBN-10 and ISBN-13
    /// </summary>
    public static class IsbnHelper
    {
        /// <summary>
        /// Remove spaces and hyphens, and upper-case the ISBN-10 check character
        /// </summary>
        public static string Normalize(string isbn)
        {
            if (string.IsNullOrEmpty(isbn))
                return string.Empty;

            StringBuilder normalized = new StringBuilder(isbn.Length);
            for (int i = 0; i < isbn.Length; i++)
            {
                char c = isbn[i];
                if (char.IsWhiteSpace(c) || c == '-')
                    continue;

                normalized.Append(c == 'x' ? 'X' : c);
            }

            return normalized.ToString();
        }

        /// <summary>
        /// Get the other form of a normalized ISBN (ISBN-10 for ISBN-13 and vice versa).
        /// Returns an empty string if there is none: only 978-prefixed ISBN-13s have an ISBN-10.
        /// </summary>
        public static string GetAlternative(string isbn)
        {
            if (string.IsNullOrEmpty(isbn))
                return string.Empty;

            if (isbn.Length == 13 && isbn.StartsWith("978") && IsDigits(isbn, 13))
            {
                string body = isbn.Substring(3, 9);
                return body + Isbn10CheckCharacter(body);
            }

            if (isbn.Length == 10 && IsDigits(isbn, 9))
            {
                string body = "978" + isbn.Substring(0, 9);
                return body + Isbn13CheckDigit(body);
            }

            return string.Empty;
        }

        /// <summary>
        /// Check the length, prefix and check digit of a normalized ISBN-10 or ISBN-13
        /// </summary>
        public static bool IsValid(string isbn)
        {
            if (string.IsNullOrEmpty(isbn))
                return false;

            if (isbn.Length == 13 && IsDigits(isbn, 13))
            {
                return (isbn.StartsWith("978") || isbn.StartsWith("979")) &&
                    isbn.EndsWith(Isbn13CheckDigit(isbn.Substring(0, 12)));
            }

            return isbn.Length == 10 && IsDigits(isbn, 9) &&
                isbn.EndsWith(Isbn10CheckCharacter(isbn.Substring(0, 9)));
        }

        private static bool IsDigits(string value, int count)
        {
            for (int i = 0; i < count; i++)
            {
                if (value[i] < '0' || value[i] > '9')
                    return false;
            }
            return true;
        }

        private static string Isbn10CheckCharacter(string body)
        {
            int total = 0;
            for (int i = 0; i < 9; i++)
                total += (body[i] - '0') * (10 - i);

            int check = (11 - (total % 11)) % 11;
            return check == 10 ? "X" : check.ToString();
        }

        private static string Isbn13CheckDigit(string body)
        {
            int total = 0;
            for (int i = 0; i < 12; i++)
                total += (body[i] - '0') * (i % 2 == 0 ? 1 : 3);

            return ((10 - (total % 10)) % 10).ToString();
        }
    }
}
