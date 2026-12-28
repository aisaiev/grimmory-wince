using System;
using System.Collections.Generic;
using System.Drawing;

namespace Grimmory.Controls
{
    /// <summary>
    /// Title, subtitle, authors and a summary line, wrapped to share the available height
    /// </summary>
    internal sealed class BookHeader : PaintedControl
    {
        private string _title = string.Empty;
        private string _subtitle = string.Empty;
        private string _authors = string.Empty;
        private string _summary = string.Empty;

        public void SetBook(string title, string subtitle, string authors, string summary)
        {
            _title = title ?? string.Empty;
            _subtitle = subtitle ?? string.Empty;
            _authors = authors ?? string.Empty;
            _summary = summary ?? string.Empty;
            Invalidate();
        }

        protected override void Draw(Graphics g)
        {
            int width = ClientSize.Width;
            int lineHeight = TextLayout.LineHeight(g, BoldFont);
            int free = Math.Max(1, ClientSize.Height / lineHeight);

            if (_summary.Length > 0)
                free--;

            // The title comes first, but always leaves a line for the authors and the subtitle
            int reserved = (_authors.Length > 0 ? 1 : 0) + (_subtitle.Length > 0 ? 1 : 0);
            List<string> title = TextLayout.Wrap(g, _title, BoldFont, width, Math.Max(1, Math.Min(4, free - reserved)));
            free -= title.Count;

            List<string> subtitle = TextLayout.Wrap(g, _subtitle, Font, width, Math.Max(0, free - (_authors.Length > 0 ? 1 : 0)));
            free -= subtitle.Count;

            List<string> authors = TextLayout.Wrap(g, _authors, Font, width, Math.Max(0, Math.Min(2, free)));

            int y = 0;
            y = DrawLines(g, title, BoldFont, Theme.Text, y, lineHeight);
            y = DrawLines(g, subtitle, Font, Theme.Muted, y, lineHeight);
            y = DrawLines(g, authors, Font, Theme.Accent, y, lineHeight);

            if (_summary.Length > 0)
                DrawText(g, TextLayout.Fit(g, _summary, Font, width), Font, Theme.Text, 0, y);
        }

        private static int DrawLines(Graphics g, List<string> lines, Font font, Color color, int y, int lineHeight)
        {
            foreach (string line in lines)
            {
                DrawText(g, line, font, color, 0, y);
                y += lineHeight;
            }
            return y;
        }
    }
}
