using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using Grimmory.Controls;
using Grimmory.Models;

namespace Grimmory.Forms
{
    // Read Status Management Logic
    partial class MainForm
    {
        private bool _isUpdatingStatus = false;

        // Status the server has for the current book, as shown in the combobox
        private string _savedStatusDisplay = null;

        private void PopulateReadStatusCombo()
        {
            string[] readStatuses = ReadStatusHelper.GetDisplayStrings();
            foreach (var item in readStatuses)
            {
                readStatusCombobox.Items.Add(item);
            }
            if (readStatusCombobox.Items.Count > 0)
                readStatusCombobox.SelectedIndex = 0;
        }

        private void ShowReadStatus(string serverValue)
        {
            string display = ReadStatusHelper.ToDisplay(ReadStatusHelper.FromServerValue(serverValue));

            // Set before changing the selection, so the change event is not taken for a user edit
            _savedStatusDisplay = display;

            int index = readStatusCombobox.Items.IndexOf(display);
            if (index >= 0)
                readStatusCombobox.SelectedIndex = index;
            ShowStatusColor();
        }

        private void ShowStatusColor()
        {
            string display = readStatusCombobox.SelectedItem as string;
            Color color = Theme.Line;

            switch (ReadStatusHelper.FromDisplay(display))
            {
                case ReadStatus.READ: color = Color.FromArgb(46, 139, 61); break;
                case ReadStatus.READING:
                case ReadStatus.RE_READING: color = Color.FromArgb(40, 100, 200); break;
                case ReadStatus.PAUSED:
                case ReadStatus.PARTIALLY_READ: color = Color.FromArgb(230, 160, 30); break;
                case ReadStatus.ABANDONED:
                case ReadStatus.WONT_READ: color = Color.FromArgb(190, 50, 50); break;
            }

            statusColorPanel.BackColor = color;
        }

        private void readStatusCombobox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowStatusColor();

            // Ignore events during form initialization
            if (_isInitializing)
                return;

            // Ignore if no book is currently loaded
            if (_currentBookId <= 0)
                return;

            // Ignore if already updating status
            if (_isUpdatingStatus)
                return;

            if (readStatusCombobox.SelectedIndex >= 0)
            {
                string selectedDisplay = readStatusCombobox.SelectedItem.ToString();

                // Ignore if this is what the server already has (e.g. a book was just loaded)
                if (selectedDisplay == _savedStatusDisplay)
                    return;

                ReadStatus selectedStatus = ReadStatusHelper.FromDisplay(selectedDisplay);
                string serverStatus = ReadStatusHelper.ToServerValue(selectedStatus);

                // Update status on server
                _isUpdatingStatus = true;
                readStatusCombobox.Enabled = false;

                // Create parameters object
                object[] parameters = new object[] { _currentBookId, serverStatus, selectedDisplay };
                ThreadPool.QueueUserWorkItem(new WaitCallback(PerformStatusUpdate), parameters);
            }
        }

        private void PerformStatusUpdate(object state)
        {
            object[] parameters = (object[])state;
            int bookId = (int)parameters[0];
            string status = (string)parameters[1];
            string display = (string)parameters[2];
            ApiResult result = null;
            Exception error = null;

            try
            {
                List<int> bookIds = new List<int>();
                bookIds.Add(bookId);
                result = _apiClient.UpdateBookStatus(bookIds, status);
            }
            catch (Exception ex)
            {
                error = ex;
            }

            SafeUiInvoke(delegate { OnStatusUpdateCompleted(bookId, display, result, error); });
        }

        private void OnStatusUpdateCompleted(int bookId, string display, ApiResult result, Exception error)
        {
            _isUpdatingStatus = false;
            readStatusCombobox.Enabled = true;

            if (error != null)
            {
                MessageBox.Show("Error updating status: " + error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
            }
            else if (result != null && !result.IsSuccess)
            {
                MessageBox.Show("Failed to update status: " + result.ErrorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
            }
            else if (result != null && bookId == _currentBookId)
            {
                _savedStatusDisplay = display;
                ShowStatus("Read status saved", StatusKind.Good);
            }

            FocusIsbn();
        }
    }
}
