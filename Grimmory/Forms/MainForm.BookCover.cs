using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;

namespace Grimmory.Forms
{
    // Book Cover Loading Logic
    partial class MainForm
    {
        private void LoadBookCover(int bookId)
        {
            // Download book cover asynchronously
            ThreadPool.QueueUserWorkItem(new WaitCallback(DownloadBookCover), bookId);
        }

        private void DownloadBookCover(object state)
        {
            int bookId = (int)state;
            Image coverImage = null;

            try
            {
                coverImage = _apiClient.GetBookCover(bookId);
            }
            catch
            {
                // Ignore errors
            }

            SafeUiInvoke(delegate { OnBookCoverLoaded(bookId, coverImage); });
        }

        private void OnBookCoverLoaded(int bookId, Image coverImage)
        {
            // Another book may have been opened meanwhile
            if (bookId != _currentBookId)
            {
                if (coverImage != null)
                    coverImage.Dispose();
                return;
            }

            ShowCover(coverImage, "No cover");
        }

        /// <summary>
        /// Show a cover in its own proportions, or a text if there is none
        /// </summary>
        private void ShowCover(Image coverImage, string placeholder)
        {
            Image previousImage = pictureBox.Image;
            Size size = new Size(CoverWidth, CoverHeight);

            if (coverImage != null && coverImage.Width > 0 && coverImage.Height > 0)
            {
                if (coverImage.Width * CoverHeight > coverImage.Height * CoverWidth)
                    size.Height = Math.Max(1, coverImage.Height * CoverWidth / coverImage.Width);
                else
                    size.Width = Math.Max(1, coverImage.Width * CoverHeight / coverImage.Height);
            }

            pictureBox.Image = coverImage;
            pictureBox.Size = size;
            pictureLabel.Text = placeholder;
            pictureLabel.Visible = coverImage == null;

            if (previousImage != null && !object.ReferenceEquals(previousImage, coverImage))
            {
                previousImage.Dispose();
            }
        }

        private void pictureBox_Paint(object sender, PaintEventArgs e)
        {
            PictureBox pb = (PictureBox)sender;
            using (Pen pen = new Pen(Color.Black))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, pb.Width - 1, pb.Height - 1);
            }
        }
    }
}
