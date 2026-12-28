using System.Drawing;
using Grimmory.Controls;
using Grimmory.Models;

namespace Grimmory.Forms
{
    // Display of the current book on the Book and Info tabs
    partial class MainForm
    {
        private const int MaxShortFacts = 2;

        /// <summary>
        /// Show a book on every tab. _allTags must already hold the tags to list.
        /// </summary>
        private void ShowBook(BookResponse book)
        {
            BookMetadata metadata = book.Metadata ?? new BookMetadata();

            _currentBookId = book.Id;
            ShowStatus("Connected to Grimmory", StatusKind.Good); // replaces e.g. "Tags saved" of the last book

            bookHeader.SetBook(string.IsNullOrEmpty(metadata.Title) ? "(no title)" : metadata.Title, metadata.Subtitle, BookText.Join(metadata.Authors), BookText.Summary(metadata));
            ShowReadStatus(book.ReadStatus);
            ShowRating(book.PersonalRating);

            // Only two rows fit, so the publisher and genres fill in for a missing series or shelf
            shortFacts.Clear();
            AddShortFact("Series", BookText.Series(metadata));
            AddShortFact("Shelf", BookText.Shelves(book));
            AddShortFact("Genres", BookText.Join(metadata.Categories));
            AddShortFact("Publisher", metadata.Publisher);

            infoFacts.Clear();
            infoFacts.Add("Publisher", metadata.Publisher);
            infoFacts.Add("Published", BookText.Date(metadata.PublishedDate));
            infoFacts.Add("Genres", BookText.Join(metadata.Categories));
            infoFacts.Add("Library", BookText.Library(book));
            infoFacts.Add("Added", BookText.Date(book.AddedOn));
            infoFacts.Add("Finished", BookText.Date(book.DateFinished));
            ShowDescription(BookText.FromHtml(metadata.Description), "No description");

            ShowCover(null, "Loading");
            LoadBookCover(book.Id);
            PopulateTagCheckboxes(_allTags, book);
        }

        private void ClearBook()
        {
            _currentBookId = -1;

            bookHeader.SetBook(null, null, null, null);
            ShowReadStatus(null);
            ShowRating(null);
            shortFacts.Clear();
            infoFacts.Clear();
            ShowDescription(string.Empty, string.Empty);
            ShowCover(null, "No cover");
            PopulateTagCheckboxes(_allTags, null);
        }

        private void AddShortFact(string name, string value)
        {
            if (shortFacts.Count < MaxShortFacts)
                shortFacts.Add(name, value);
        }

        private void ShowDescription(string description, string placeholder)
        {
            descriptionView.SetContent(description.Length > 0 ? description : placeholder);
            LayoutInfoPage();
        }

        // The description takes the space that the facts leave
        private void LayoutInfoPage()
        {
            int top = infoFacts.Top + infoFacts.Count * FactList.RowHeight;
            infoFacts.Height = infoFacts.Count * FactList.RowHeight;
            descriptionView.Bounds = new Rectangle(0, top + 2, infoPage.ClientSize.Width, infoPage.ClientSize.Height - top - 2);
        }
    }
}
