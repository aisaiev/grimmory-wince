using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Threading;
using Grimmory.Models;

namespace Grimmory.Forms
{
    // Book Search and Creation Logic
    partial class MainForm
    {
        private bool _isSearching = false;
        private bool _isCreating = false;
        private int _currentBookId = -1;

        // The scanner presses key 132 when its button goes down, pastes the code with Ctrl+V,
        // presses Enter, and releases 132 with the button. A missed scan is only 132 down and up.
        private bool _scannerKeyDown = false;
        private bool _codePasted = false;

        // ISBN of the last completed search
        private string _lastSearchedIsbn = string.Empty;

        private void isbnTextbox_GotFocus(object sender, EventArgs e)
        {
            // Select all text when focused - this allows scanner to replace it
            // while keeping it visible for the user to see what was scanned
            _scannerKeyDown = false;
            if (!string.IsNullOrEmpty(isbnTextbox.Text))
            {
                isbnTextbox.SelectAll();
            }
        }

        private void isbnTextbox_KeyDown(object sender, KeyEventArgs e)
        {
            if ((int)e.KeyCode == ScannerKeyCode && !_scannerKeyDown)
                BeginScan();
        }

        private void BeginScan()
        {
            _scannerKeyDown = true;
            _codePasted = false;

            // A tap in the box removes the selection; without it the code would be pasted
            // into the middle of the previous one
            isbnTextbox.SelectAll();
        }

        private void isbnTextbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (_scannerKeyDown && e.KeyChar == PasteChar)
                _codePasted = true;
        }

        private void isbnTextbox_KeyUp(object sender, KeyEventArgs e)
        {
            // Releasing the scanner button triggers the search, also for a typed ISBN
            if ((int)e.KeyCode == ScannerKeyCode)
            {
                // The button went down elsewhere, e.g. in a message box that the scanner's Enter closed
                if (!_scannerKeyDown)
                    return;

                _scannerKeyDown = false;
                string isbn = IsbnHelper.Normalize(isbnTextbox.Text);

                // Nothing was scanned and nothing was typed: keep the current book
                if (!_codePasted && isbn.Length > 0 && isbn == _lastSearchedIsbn)
                    return;

                if (string.IsNullOrEmpty(_apiClient.AccessToken))
                {
                    MessageBox.Show("Please connect to server first", "Not Connected", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                    isbnTextbox.Text = string.Empty;
                    isbnTextbox.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(isbn))
                {
                    MessageBox.Show("Please enter an ISBN", "Info", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                    isbnTextbox.Focus();
                    return;
                }

                if (_isSearching || _isCreating)
                {
                    return;
                }

                StartSearch(isbn);
            }
        }

        private void StartSearch(string isbn)
        {
            _isSearching = true;
            SetFormBusy();
            ShowLoadingForm();
            ThreadPool.QueueUserWorkItem(new WaitCallback(SearchBookByIsbn), isbn);
        }

        private void SearchBookByIsbn(object state)
        {
            string isbn = (string)state;
            BookApiResult result = null;
            List<string> allTags = null;
            Exception error = null;

            try
            {
                result = _apiClient.FindBookByIsbn(isbn);

                if (result != null && result.IsSuccess)
                {
                    if (result.Book != null)
                    {
                        // The search result has no description; everything else is a fallback
                        BookApiResult details = _apiClient.GetBookById(result.Book.Id);
                        if (details != null && details.IsSuccess && details.Book != null)
                            result = details;
                    }

                    allTags = LoadTagsFor(result.Book);
                }
            }
            catch (Exception ex)
            {
                error = ex;
            }

            SafeUiInvoke(delegate { OnBookSearchCompleted(isbn, result, allTags, error); });
        }

        /// <summary>
        /// Tags to list for a book, or for no book (null). Runs on a background thread.
        /// </summary>
        private List<string> LoadTagsFor(BookResponse book)
        {
            List<string> allTags = new List<string>();

            TagsApiResult tagsResult = _apiClient.GetAllTags();
            if (tagsResult != null && tagsResult.IsSuccess && tagsResult.Tags != null)
            {
                allTags = tagsResult.Tags;
            }

            // A tag update sends every checked tag, so the book's own tags must always
            // be listed, even if the tag list is unavailable or incomplete.
            if (book != null && book.Metadata != null && book.Metadata.Tags != null)
            {
                foreach (string tag in book.Metadata.Tags)
                {
                    if (!allTags.Contains(tag))
                        allTags.Add(tag);
                }
            }

            return allTags;
        }

        private void OnBookSearchCompleted(string isbn, BookApiResult result, List<string> allTags, Exception error)
        {
            BookResponse foundBook = result != null ? result.Book : null;

            CloseLoadingForm();

            _isSearching = false;
            SetFormReady();

            // After a failed search the same ISBN can be tried again with the scanner button
            _lastSearchedIsbn = error == null && result != null && result.IsSuccess ? isbn : string.Empty;

            if (error != null)
            {
                MessageBox.Show("Error: " + error.Message, "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
            }
            else if (result != null)
            {
                if (!result.IsSuccess)
                {
                    MessageBox.Show("Failed to find book: " + result.ErrorMessage, "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                }
                else if (foundBook != null)
                {
                    _allTags = allTags;
                    ShowBook(foundBook);
                    RecordScan(ScanResult.Found, isbn, foundBook);
                }
                else
                {
                    _allTags = allTags;
                    ClearBook();

                    string prompt = IsbnHelper.IsValid(isbn)
                        ? "Book not found. Do you want to add it?\n" + isbn
                        : "Book not found, and this is not a valid ISBN. Add it anyway?\n" + isbn;

                    // "No" is the default because the scanner presses Enter after every code:
                    // scanning the next book while this is open must not add the previous one
                    DialogResult bookNotFoundPromptResult = MessageBox.Show(prompt, "Not Found", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                    if (bookNotFoundPromptResult == DialogResult.Yes)
                    {
                        _isCreating = true;
                        SetFormBusy();

                        ShowLoadingForm();

                        CreatePhysicalBook(isbn);
                        return; // Don't refocus yet - let OnBookCreated handle it after book is created
                    }

                    RecordScan(ScanResult.NotFound, isbn, null);
                }
            }

            // Refocus after search
            FocusIsbn();
        }

        private void CreatePhysicalBook(string isbn)
        {
            // Get title, authors etc. first
            ThreadPool.QueueUserWorkItem(new WaitCallback(PerformLookup), isbn);
        }

        private void PerformLookup(object state)
        {
            string isbn = (string)state;
            IsbnLookupApiResult result = null;

            try
            {
                result = _apiClient.LookupIsbn(isbn);
            }
            catch (Exception ex)
            {
                result = new IsbnLookupApiResult(false, ex.Message, null);
            }

            SafeUiInvoke(delegate { OnLookupCompleted(isbn, result); });
        }

        private void OnLookupCompleted(string isbn, IsbnLookupApiResult result)
        {
            IsbnLookupResponse metadata = result != null && result.IsSuccess ? result.Metadata : null;

            if (metadata == null || string.IsNullOrEmpty(metadata.Title))
            {
                // Never add a nameless book without asking
                CloseLoadingForm();
                Cursor.Current = Cursors.Default;

                string reason = result != null && result.IsSuccess
                    ? "No data was found for this ISBN."
                    : "Book data could not be loaded: " + (result != null ? result.ErrorMessage : "no answer");

                if (MessageBox.Show(reason + "\nAdd the book with only the ISBN?\n" + isbn, "No Book Data", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                {
                    _isCreating = false;
                    SetFormReady();
                    RecordScan(ScanResult.NotFound, isbn, null);

                    // The same ISBN can be tried again with the scanner button
                    _lastSearchedIsbn = string.Empty;
                    FocusIsbn();
                    return;
                }

                Cursor.Current = Cursors.WaitCursor;
                ShowLoadingForm();
            }

            ThreadPool.QueueUserWorkItem(new WaitCallback(PerformCreateBook), new object[] { isbn, metadata });
        }

        private void PerformCreateBook(object state)
        {
            object[] parameters = (object[])state;
            string isbn = (string)parameters[0];
            IsbnLookupResponse metadata = (IsbnLookupResponse)parameters[1];
            CreateBookApiResult createResult = null;
            BookApiResult bookResult = null;
            Exception error = null;

            try
            {
                createResult = _apiClient.CreatePhysicalBook(DefaultLibraryId, isbn, metadata);

                // Without the subtitle the book is still usable, so a failure here is not reported
                if (createResult != null && createResult.IsSuccess && metadata != null && !string.IsNullOrEmpty(metadata.Subtitle))
                    _apiClient.UpdateBookSubtitle(createResult.BookId, metadata.Subtitle);

                // If book was created successfully, fetch the book details
                if (createResult != null && createResult.IsSuccess && createResult.BookId > 0)
                {
                    bookResult = _apiClient.GetBookById(createResult.BookId);
                }
            }
            catch (Exception ex)
            {
                error = ex;
            }

            SafeUiInvoke(delegate { OnBookCreated(isbn, createResult, bookResult, error); });
        }

        private void OnBookCreated(string isbn, CreateBookApiResult createResult, BookApiResult bookResult, Exception error)
        {
            CloseLoadingForm();

            SetFormReady();

            if (error != null || createResult == null || !createResult.IsSuccess)
                RecordScan(ScanResult.NotFound, isbn, null);

            if (error != null)
            {
                MessageBox.Show("Error creating book: " + error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
            }
            else if (createResult != null)
            {
                if (createResult.IsSuccess)
                {
                    BookResponse book = bookResult != null && bookResult.IsSuccess ? bookResult.Book : null;
                    if (book != null)
                        ShowBook(book);

                    RecordScan(ScanResult.Added, isbn, book ?? new BookResponse { Id = createResult.BookId });
                    MessageBox.Show("Book added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
                }
                else
                {
                    MessageBox.Show("Failed to add book: " + createResult.ErrorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                }
            }
            
            // Clear flag after all messageboxes are closed
            _isCreating = false;
            
            // Refocus and clear after book creation
            FocusIsbn();
        }
    }
}
