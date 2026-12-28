using System;
using System.Collections.Generic;
using System.Drawing;

namespace Grimmory.Controls
{
    /// <summary>
    /// Word wrap and ellipsis, which the Compact Framework cannot measure by itself
    /// </summary>
    internal static class TextLayout
    {
        private const string Ellipsis = "...";

        public static int LineHeight(Graphics g, Font font)
        {
            return (int)(g.MeasureString("Xg", font).Height + 0.99f);
        }

        public static string Fit(Graphics g, string text, Font font, int width)
        {
            if (g.MeasureString(text, font).Width <= width)
                return text;

            int length = FittingLength(g, text, font, width, Ellipsis);
            return text.Substring(0, length).TrimEnd() + Ellipsis;
        }

        public static List<string> Wrap(Graphics g, string text, Font font, int width, int maxLines)
        {
            List<string> lines = new List<string>();
            string rest = text == null ? string.Empty : text.Replace('\r', ' ').Replace('\n', ' ').Trim();

            while (rest.Length > 0 && lines.Count < maxLines)
            {
                if (lines.Count == maxLines - 1)
                {
                    lines.Add(Fit(g, rest, font, width));
                    break;
                }

                int length = FittingLength(g, rest, font, width, string.Empty);
                if (length < rest.Length)
                {
                    // Break after the last space that fits; a longer word is split
                    int space = rest.LastIndexOf(' ', length);
                    if (space > 0)
                        length = space;
                }

                lines.Add(rest.Substring(0, length).TrimEnd());
                rest = rest.Substring(length).TrimStart();
            }

            return lines;
        }

        // Number of leading characters that fit together with the suffix, at least one
        private static int FittingLength(Graphics g, string text, Font font, int width, string suffix)
        {
            // No character is narrower than two pixels, so never measure a whole long text
            int most = Math.Max(1, Math.Min(text.Length, width / 2));
            if (most == text.Length && g.MeasureString(text + suffix, font).Width <= width)
                return text.Length;

            int low = 1;
            int high = most == text.Length ? Math.Max(1, most - 1) : most;
            while (low < high)
            {
                int middle = (low + high + 1) / 2;
                if (g.MeasureString(text.Substring(0, middle) + suffix, font).Width <= width)
                    low = middle;
                else
                    high = middle - 1;
            }
            return low;
        }
    }
}
