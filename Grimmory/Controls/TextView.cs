using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Grimmory.Controls
{
    /// <summary>
    /// Scrolling read-only text. Unlike the text box of Windows CE it breaks Cyrillic text
    /// between words, not inside them. Scrolls with the bar or by dragging the text.
    /// </summary>
    internal sealed class TextView : PaintedControl
    {
        private const int ScrollBarWidth = 15;
        private const int Margin = 3;

        private readonly VScrollBar _scrollBar = new VScrollBar();
        private string _content = string.Empty;
        private List<string> _lines;
        private int _lineHeight = 1;
        private int _dragStartY = -1;
        private int _dragStartLine;

        public TextView()
        {
            _scrollBar.Visible = false;
            _scrollBar.ValueChanged += new EventHandler(ScrollBar_ValueChanged);
            Controls.Add(_scrollBar);
        }

        public void SetContent(string content)
        {
            _content = content ?? string.Empty;
            _lines = null;
            _scrollBar.Value = 0;
            Invalidate();
        }

        private int VisibleLines
        {
            get { return Math.Max(1, (ClientSize.Height - 2 * Margin) / _lineHeight); }
        }

        private void ScrollBar_ValueChanged(object sender, EventArgs e)
        {
            Invalidate();
        }

        protected override void OnResize(EventArgs e)
        {
            _lines = null;
            base.OnResize(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            _dragStartY = e.Y;
            _dragStartLine = _scrollBar.Value;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_dragStartY < 0 || _lines == null || !_scrollBar.Visible)
                return;

            int line = _dragStartLine + (_dragStartY - e.Y) / _lineHeight;
            line = Math.Max(0, Math.Min(_lines.Count - VisibleLines, line));
            if (line != _scrollBar.Value)
                _scrollBar.Value = line;
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _dragStartY = -1;
        }

        private void LayoutLines(Graphics g)
        {
            _lineHeight = TextLayout.LineHeight(g, Font);

            // Always leave room for the scroll bar, so that showing it does not change the lines
            int width = ClientSize.Width - ScrollBarWidth - 2 * Margin;

            _lines = new List<string>();
            foreach (string paragraph in _content.Replace("\r", string.Empty).Split('\n'))
            {
                List<string> wrapped = TextLayout.Wrap(g, paragraph, Font, width, int.MaxValue);
                if (wrapped.Count == 0)
                    _lines.Add(string.Empty);
                _lines.AddRange(wrapped);
            }

            _scrollBar.Bounds = new Rectangle(ClientSize.Width - ScrollBarWidth, 0, ScrollBarWidth, ClientSize.Height);
            _scrollBar.Minimum = 0;
            _scrollBar.Maximum = Math.Max(0, _lines.Count - 1);
            _scrollBar.SmallChange = 1;
            _scrollBar.LargeChange = VisibleLines;
            if (_scrollBar.Value > Math.Max(0, _lines.Count - VisibleLines))
                _scrollBar.Value = 0;
            _scrollBar.Visible = _lines.Count > VisibleLines;
        }

        protected override void Draw(Graphics g)
        {
            if (_lines == null)
                LayoutLines(g);

            int last = Math.Min(_lines.Count, _scrollBar.Value + VisibleLines);
            int y = Margin;
            for (int i = _scrollBar.Value; i < last; i++)
            {
                DrawText(g, _lines[i], Font, Theme.Text, Margin, y);
                y += _lineHeight;
            }
        }
    }
}
