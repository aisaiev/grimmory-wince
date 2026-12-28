using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using Grimmory.Models;

namespace Grimmory.Forms
{
    // Personal Rating Logic. The server stores half stars: 1 to 10, or nothing if not rated.
    partial class MainForm
    {
        private const int MaxRating = 10;

        private bool _isUpdatingRating = false;

        // Rating the server has for the current book; also the index in the combobox
        private int _savedRating = 0;

        private void PopulateRatingCombo()
        {
            ratingCombobox.Items.Add("No rating");
            for (int rating = 1; rating <= MaxRating; rating++)
                ratingCombobox.Items.Add("Rating " + (rating / 2.0).ToString("0.#", CultureInfo.InvariantCulture));
            ratingCombobox.SelectedIndex = 0;
        }

        private void ShowRating(int? rating)
        {
            int value = rating.HasValue ? Math.Max(0, Math.Min(MaxRating, rating.Value)) : 0;

            // Set before changing the selection, so the change event is not taken for a user edit
            _savedRating = value;
            ratingCombobox.SelectedIndex = value;
        }

        private void ratingCombobox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isInitializing || _isUpdatingRating || _currentBookId <= 0)
                return;

            int rating = ratingCombobox.SelectedIndex;
            if (rating < 0 || rating == _savedRating)
                return;

            _isUpdatingRating = true;
            ratingCombobox.Enabled = false;
            ThreadPool.QueueUserWorkItem(new WaitCallback(PerformRatingUpdate), new int[] { _currentBookId, rating });
        }

        private void PerformRatingUpdate(object state)
        {
            int[] parameters = (int[])state;
            ApiResult result = null;
            Exception error = null;

            try
            {
                result = _apiClient.UpdateBookRating(parameters[0], parameters[1]);
            }
            catch (Exception ex)
            {
                error = ex;
            }

            SafeUiInvoke(delegate { OnRatingUpdateCompleted(parameters[0], parameters[1], result, error); });
        }

        private void OnRatingUpdateCompleted(int bookId, int rating, ApiResult result, Exception error)
        {
            bool isSaved = error == null && result != null && result.IsSuccess;

            if (bookId == _currentBookId)
            {
                if (isSaved)
                    _savedRating = rating;
                else
                    ratingCombobox.SelectedIndex = _savedRating;
            }

            _isUpdatingRating = false;
            ratingCombobox.Enabled = true;

            if (isSaved)
            {
                ShowStatus("Rating saved", StatusKind.Good);
            }
            else
            {
                string message = error != null ? error.Message : (result != null ? result.ErrorMessage : "Request failed");
                MessageBox.Show("Failed to update rating: " + message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
            }

            FocusIsbn();
        }
    }
}
