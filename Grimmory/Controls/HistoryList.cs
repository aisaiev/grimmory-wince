using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Grimmory.Models;

namespace Grimmory.Controls
{
    /// <summary>
    /// Scrolling list of scans with two lines each. A tap opens a scan.
    /// </summary>
    internal sealed class HistoryList : PaintedControl
    {
        private const int RowHeight = 34;
        private const int ScrollBarWidth = 15;

        private readonly VScrollBar _scrollBar = new VScrollBar();
        private List<ScanRecord> _records = new List<ScanRecord>();
        private int _pressedIndex = -1;

        public event EventHandler RecordClick;

        public ScanRecord ClickedRecord { get; private set; }

        public HistoryList()
        {
            _scrollBar.Visible = false;
            _scrollBar.ValueChanged += new EventHandler(ScrollBar_ValueChanged);
            Controls.Add(_scrollBar);
        }

        /// <summary>
        /// Show the records from the top
        /// </summary>
        public void SetRecords(List<ScanRecord> records)
        {
            _records = records;
            _pressedIndex = -1;
            UpdateScrollBar();
            _scrollBar.Value = 0;
            Invalidate();
        }

        private int VisibleRows
        {
            get { return Math.Max(1, ClientSize.Height / RowHeight); }
        }

        private int TopIndex
        {
            get { return _scrollBar.Visible ? _scrollBar.Value : 0; }
        }

        private void UpdateScrollBar()
        {
            _scrollBar.Bounds = new Rectangle(ClientSize.Width - ScrollBarWidth, 0, ScrollBarWidth, ClientSize.Height);

            // A scroll bar can only reach Maximum - LargeChange + 1
            int last = Math.Max(0, _records.Count - 1);
            if (_scrollBar.Value > Math.Max(0, _records.Count - VisibleRows))
                _scrollBar.Value = 0;
            _scrollBar.Minimum = 0;
            _scrollBar.Maximum = last;
            _scrollBar.SmallChange = 1;
            _scrollBar.LargeChange = VisibleRows;
            _scrollBar.Visible = _records.Count > VisibleRows;
        }

        private void ScrollBar_ValueChanged(object sender, EventArgs e)
        {
            Invalidate();
        }

        protected override void OnResize(EventArgs e)
        {
            UpdateScrollBar();
            base.OnResize(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            _pressedIndex = IndexAt(e.Y);
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            int index = _pressedIndex;
            _pressedIndex = -1;
            Invalidate();

            if (index >= 0 && index == IndexAt(e.Y) && RecordClick != null)
            {
                ClickedRecord = _records[index];
                RecordClick(this, EventArgs.Empty);
            }
        }

        private int IndexAt(int y)
        {
            int index = TopIndex + y / RowHeight;
            return y >= 0 && index < _records.Count ? index : -1;
        }

        protected override void Draw(Graphics g)
        {
            int width = ClientSize.Width - (_scrollBar.Visible ? ScrollBarWidth : 0);

            if (_records.Count == 0)
            {
                DrawText(g, "No scans yet", Font, Theme.Muted, 4, 6);
                return;
            }

            using (Pen line = new Pen(Theme.Line))
            using (SolidBrush highlight = new SolidBrush(Theme.Highlight))
            {
                for (int i = TopIndex; i < _records.Count; i++)
                {
                    int y = (i - TopIndex) * RowHeight;
                    if (y >= ClientSize.Height)
                        break;

                    ScanRecord record = _records[i];
                    if (i == _pressedIndex)
                        g.FillRectangle(highlight, 0, y, width, RowHeight);

                    string title = record.Title.Length > 0 ? record.Title : record.Isbn;
                    DrawText(g, TextLayout.Fit(g, title, BoldFont, width - 6), BoldFont, Theme.Text, 3, y + 1);

                    string time = record.Time.Date == DateTime.Today ? record.Time.ToString("HH:mm") : record.Time.ToString("dd.MM HH:mm");
                    string details = time + "  " + Describe(record);
                    DrawText(g, TextLayout.Fit(g, details, Font, width - 6), Font, ColorOf(record.Result), 3, y + 16);

                    g.DrawLine(line, 0, y + RowHeight - 1, width, y + RowHeight - 1);
                }
            }
        }

        private static string Describe(ScanRecord record)
        {
            switch (record.Result)
            {
                case ScanResult.Added: return record.Authors.Length > 0 ? "added, " + record.Authors : "added";
                case ScanResult.NotFound: return "not found";
                default: return record.Authors;
            }
        }

        private static Color ColorOf(ScanResult result)
        {
            switch (result)
            {
                case ScanResult.Added: return Theme.Good;
                case ScanResult.NotFound: return Theme.Bad;
                default: return Theme.Muted;
            }
        }
    }
}
