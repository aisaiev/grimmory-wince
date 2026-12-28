using System.Collections.Generic;
using System.Drawing;

namespace Grimmory.Controls
{
    /// <summary>
    /// Rows of "name  value". Facts without a value are left out.
    /// </summary>
    internal sealed class FactList : PaintedControl
    {
        public const int RowHeight = 18;

        private readonly List<string> _names = new List<string>();
        private readonly List<string> _values = new List<string>();
        private int _nameWidth = 66;
        private bool _separators = true;

        public int NameWidth
        {
            get { return _nameWidth; }
            set { _nameWidth = value; }
        }

        public bool Separators
        {
            get { return _separators; }
            set { _separators = value; }
        }

        public int Count
        {
            get { return _names.Count; }
        }

        public void Clear()
        {
            _names.Clear();
            _values.Clear();
            Invalidate();
        }

        public void Add(string name, string value)
        {
            if (string.IsNullOrEmpty(value))
                return;

            _names.Add(name);
            _values.Add(value);
            Invalidate();
        }

        protected override void Draw(Graphics g)
        {
            using (Pen line = new Pen(Theme.Line))
            {
                for (int i = 0; i < _names.Count; i++)
                {
                    int y = i * RowHeight;
                    if (y + RowHeight > ClientSize.Height)
                        break;

                    DrawText(g, _names[i], Font, Theme.Muted, 0, y + 1);
                    DrawText(g, TextLayout.Fit(g, _values[i], Font, ClientSize.Width - _nameWidth), Font, Theme.Text, _nameWidth, y + 1);
                    if (_separators)
                        g.DrawLine(line, 0, y + RowHeight - 1, ClientSize.Width, y + RowHeight - 1);
                }
            }
        }
    }
}
