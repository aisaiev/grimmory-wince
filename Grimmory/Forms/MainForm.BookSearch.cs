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
            {
                _scannerKeyDown = true;
                _codePasted = false;

                // A tap in the box removes the selection; without it the code would be pasted
                // into the middle of the previous one
                isbnTextbox.SelectAll();
            }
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

                _isSearching = true;
                SetFormBusy();

                ShowLoadingForm();

                // Start async search
                ThreadPool.QueueUserWorkItem(new WaitCallback(SearchBookByIsbn), isbn);
            }
        }

        private void SearchBookByIsbn(object state)
        {
            string isbn = (string)state;
            BookApiResult result = null;
            List<string> allTags = new List<string>();
            Exception error = null;

            try
            {
                result = _apiClient.FindBookByIsbn(isbn);

                if (result != null && result.IsSuccess)
                {
                    TagsApiResult tagsResult = _apiClient.GetAllTags();
                    if (tagsResult != null && tagsResult.IsSuccess && tagsResult.Tags != null)
                    {
                        allTags = tagsResult.Tags;
                    }

                    // A tag update sends every checked tag, so the book's own tags must always
                    // be listed, even if the tag list is unavailable or incomplete.
                    if (result.Book != null && result.Book.Metadata.Tags != null)
                    {
                        foreach (string tag in result.Book.Metadata.Tags)
                        {
                            if (!allTags.Contains(tag))
                                allTags.Add(tag);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                error = ex;
            }

            SafeUiInvoke(delegate { OnBookSearchCompleted(isbn, result, allTags, error); });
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
                    // Store current book ID for status updates
                    _currentBookId = foundBook.Id;

                    // Fill the form fields with book data
                    titleTextbox.Text = foundBook.Metadata.Title ?? "";

                    string authorsStr = foundBook.Metadata.Authors != null && foundBook.Metadata.Authors.Count > 0
                        ? string.Join(", ", foundBook.Metadata.Authors.ToArray())
                        : "";
                    authorsTextbox.Text = authorsStr;

                    // Set read status from book data
                    ShowReadStatus(foundBook.ReadStatus);

                    // Load book cover image
                    pictureLabel.Text = "Loading";
                    pictureLabel.Visible = true;
                    LoadBookCover(foundBook.Id);

                    // Populate tags
                    _allTags = allTags;
                    PopulateTagCheckboxes(allTags, foundBook);
                }
                else
                {
                    // Clear current book ID
                    _currentBookId = -1;

                    titleTextbox.Text = string.Empty;
                    authorsTextbox.Text = string.Empty;
                    int unsetIndex = readStatusCombobox.Items.IndexOf("Unset");
                    if (unsetIndex >= 0)
                        readStatusCombobox.SelectedIndex = unsetIndex;

                    // Clear book cover
                    if (pictureBox.Image != null)
                    {
                        pictureBox.Image.Dispose();
                        pictureBox.Image = null;
                    }
                    pictureLabel.Text = "No cover";
                    pictureLabel.Visible = true;

                    // Populate tags for book not found case
                    _allTags = allTags;
                    PopulateTagCheckboxes(allTags, null);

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
                }
            }

            // Refocus after search
            isbnTextbox.Focus();
        }

        private void CreatePhysicalBook(string isbn)
        {
            // Create book asynchronously
            ThreadPool.QueueUserWorkItem(new WaitCallback(PerformCreateBook), isbn);
        }

        private void PerformCreateBook(object state)
        {
            string isbn = (string)state;
            CreateBookApiResult createResult = null;
            BookApiResult bookResult = null;
            Exception error = null;
            IsbnLookupResponse metadata = null;

            try
            {
                // Get title, authors etc. first. If the lookup finds nothing or fails,
                // the book is still created with just the ISBN.
                IsbnLookupApiResult lookupResult = _apiClient.LookupIsbn(isbn);
                if (lookupResult != null && lookupResult.IsSuccess)
                {
                    metadata = lookupResult.Metadata;
                }

                // Create physical book with or without metadata
                createResult = _apiClient.CreatePhysicalBook(DefaultLibraryId, isbn, metadata);
                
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

            SafeUiInvoke(delegate { OnBookCreated(createResult, bookResult, error); });
        }

        private void OnBookCreated(CreateBookApiResult createResult, BookApiResult bookResult, Exception error)
        {
            CloseLoadingForm();

            SetFormReady();
            
            if (error != null)
            {
                MessageBox.Show("Error creating book: " + error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
            }
            else if (createResult != null)
            {
                if (createResult.IsSuccess)
                {
                    MessageBox.Show("Book added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
                    
                    // Display the created book data if available
                    if (bookResult != null && bookResult.IsSuccess && bookResult.Book != null)
                    {
                        BookResponse book = bookResult.Book;
                        
                        // Store current book ID for status updates
                        _currentBookId = book.Id;

                        // Fill the form fields with book data
                        titleTextbox.Text = book.Metadata != null ? (book.Metadata.Title ?? String.Empty) : String.Empty;

                        string authorsStr = String.Empty;
                        if (book.Metadata != null && book.Metadata.Authors != null && book.Metadata.Authors.Count > 0)
                        {
                            authorsStr = string.Join(", ", book.Metadata.Authors.ToArray());
                        }
                        authorsTextbox.Text = authorsStr;

                        // Set read status from book data
                        ShowReadStatus(book.ReadStatus);

                        // Load book cover image
                        pictureLabel.Text = "Loading";
                        pictureLabel.Visible = true;
                        LoadBookCover(book.Id);
                    }
                }
                else
                {
                    MessageBox.Show("Failed to add book: " + createResult.ErrorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                }
            }
            
            // Clear flag after all messageboxes are closed
            _isCreating = false;
            
            // Refocus and clear after book creation
            isbnTextbox.Focus();
        }
    }
}
