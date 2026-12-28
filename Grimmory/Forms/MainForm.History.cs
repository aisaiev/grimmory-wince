using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;
using Grimmory.Models;

namespace Grimmory.Forms
{
    // Scan History Logic
    partial class MainForm
    {
        private void RecordScan(ScanResult result, string isbn, BookResponse book)
        {
            ScanRecord record = new ScanRecord
            {
                Time = DateTime.Now,
                Result = result,
                BookId = book != null ? book.Id : -1,
                Isbn = isbn,
                Title = book != null && book.Metadata != null ? (book.Metadata.Title ?? string.Empty) : string.Empty,
                Authors = book != null && book.Metadata != null ? BookText.Join(book.Metadata.Authors) : string.Empty
            };

            if (!_history.Add(record))
                ShowStatus("History could not be saved", StatusKind.Bad);

            RefreshHistory();
        }

        private void RefreshHistory()
        {
            int added = 0;
            foreach (ScanRecord record in _history.Records)
            {
                if (record.Result == ScanResult.Added)
                    added++;
            }

            historySummaryLabel.Text = "Scans: " + _history.Records.Count + ", added: " + added;
            historyList.SetRecords(_history.Records);
        }

        private void clearHistoryButton_Click(object sender, EventArgs e)
        {
            if (_history.Records.Count == 0)
                return;

            if (MessageBox.Show("Clear the scan history?", "History", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            if (!_history.Clear())
                ShowStatus("History could not be saved", StatusKind.Bad);
            RefreshHistory();
        }

        private void historyList_RecordClick(object sender, EventArgs e)
        {
            ScanRecord record = historyList.ClickedRecord;

            if (_isSearching || _isCreating)
                return;

            if (string.IsNullOrEmpty(_apiClient.AccessToken))
            {
                MessageBox.Show("Please connect to server first", "Not Connected", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                return;
            }

            tabControl.SelectedIndex = BookTabIndex;
            isbnTextbox.Text = record.Isbn;

            if (record.BookId <= 0)
            {
                // Not in the library then; it may be now
                StartSearch(record.Isbn);
                return;
            }

            _isSearching = true;
            SetFormBusy();
            ShowLoadingForm();
            ThreadPool.QueueUserWorkItem(new WaitCallback(OpenBookFromHistory), record);
        }

        private void OpenBookFromHistory(object state)
        {
            ScanRecord record = (ScanRecord)state;
            BookApiResult result = null;
            List<string> allTags = null;
            Exception error = null;

            try
            {
                result = _apiClient.GetBookById(record.BookId);
                if (result != null && result.IsSuccess && result.Book != null)
                    allTags = LoadTagsFor(result.Book);
            }
            catch (Exception ex)
            {
                error = ex;
            }

            SafeUiInvoke(delegate { OnHistoryBookLoaded(record.Isbn, result, allTags, error); });
        }

        private void OnHistoryBookLoaded(string isbn, BookApiResult result, List<string> allTags, Exception error)
        {
            CloseLoadingForm();
            _isSearching = false;
            SetFormReady();

            if (error == null && result != null && result.IsSuccess && result.Book == null)
            {
                // Deleted since the scan. It may be back under another ID; if not, offer to add it.
                StartSearch(isbn);
                return;
            }

            if (error == null && result != null && result.IsSuccess && result.Book != null)
            {
                _lastSearchedIsbn = isbn;
                _allTags = allTags;
                ShowBook(result.Book);
            }
            else
            {
                // Do not leave another book under this ISBN
                _lastSearchedIsbn = string.Empty;
                ClearBook();

                string message = error != null ? error.Message : (result != null ? result.ErrorMessage : null);
                MessageBox.Show("Failed to open book: " + (message ?? "not found"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
            }

            FocusIsbn();
        }
    }
}
