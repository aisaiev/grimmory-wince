using System;
using System.Globalization;

namespace Grimmory.Models
{
    public enum ScanResult
    {
        Found,
        Added,
        NotFound
    }

    /// <summary>
    /// One scan in the history. Stored as a line of tab-separated fields.
    /// </summary>
    public class ScanRecord
    {
        private const string TimeFormat = "yyyy-MM-dd HH:mm:ss";

        public DateTime Time { get; set; }
        public ScanResult Result { get; set; }
        public int BookId { get; set; }
        public string Isbn { get; set; }
        public string Title { get; set; }
        public string Authors { get; set; }

        public string ToLine()
        {
            return string.Join("\t", new string[]
            {
                Time.ToString(TimeFormat, CultureInfo.InvariantCulture),
                ((int)Result).ToString(CultureInfo.InvariantCulture),
                BookId.ToString(CultureInfo.InvariantCulture),
                Clean(Isbn),
                Clean(Title),
                Clean(Authors)
            });
        }

        /// <summary>
        /// Parse a stored line; returns null if it is damaged
        /// </summary>
        public static ScanRecord FromLine(string line)
        {
            try
            {
                string[] fields = line.Split('\t');
                if (fields.Length != 6)
                    return null;

                int result = int.Parse(fields[1], CultureInfo.InvariantCulture);
                if (result < (int)ScanResult.Found || result > (int)ScanResult.NotFound)
                    return null;

                return new ScanRecord
                {
                    Time = DateTime.ParseExact(fields[0], TimeFormat, CultureInfo.InvariantCulture),
                    Result = (ScanResult)result,
                    BookId = int.Parse(fields[2], CultureInfo.InvariantCulture),
                    Isbn = fields[3],
                    Title = fields[4],
                    Authors = fields[5]
                };
            }
            catch (FormatException)
            {
                return null;
            }
            catch (OverflowException)
            {
                return null;
            }
        }

        private static string Clean(string value)
        {
            return value == null ? string.Empty : value.Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');
        }
    }
}
