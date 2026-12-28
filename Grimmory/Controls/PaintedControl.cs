using System;
using System.Drawing;
using System.Windows.Forms;

namespace Grimmory.Controls
{
    /// <summary>
    /// Base for controls that draw themselves without flicker
    /// </summary>
    internal abstract class PaintedControl : Control
    {
        private Bitmap _buffer;
        private Font _boldFont;

        protected Font BoldFont
        {
            get
            {
                if (_boldFont == null)
                    _boldFont = new Font(Font.Name, Font.Size, FontStyle.Bold);
                return _boldFont;
            }
        }

        protected abstract void Draw(Graphics g);

        protected static void DrawText(Graphics g, string text, Font font, Color color, int x, int y)
        {
            using (SolidBrush brush = new SolidBrush(color))
                g.DrawString(text, font, brush, x, y);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Everything is drawn in OnPaint
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
                return;

            if (_buffer == null || _buffer.Width != ClientSize.Width || _buffer.Height != ClientSize.Height)
            {
                if (_buffer != null)
                    _buffer.Dispose();
                _buffer = new Bitmap(ClientSize.Width, ClientSize.Height);
            }

            using (Graphics g = Graphics.FromImage(_buffer))
            {
                g.Clear(Theme.Background);
                Draw(g);
            }
            e.Graphics.DrawImage(_buffer, 0, 0);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_buffer != null)
                    _buffer.Dispose();
                if (_boldFont != null)
                    _boldFont.Dispose();
                _buffer = null;
                _boldFont = null;
            }
            base.Dispose(disposing);
        }
    }
}
