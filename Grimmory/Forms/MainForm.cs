using System;
using System.Windows.Forms;
using Grimmory.Abstractions;
using Grimmory.Services;
using Grimmory.Settings;

namespace Grimmory.Forms
{
    /// <summary>
    /// Main form for Grimmory application.
    /// - MainForm.Authentication.cs: Login and connection logic
    /// - MainForm.BookSearch.cs: ISBN search and book creation
    /// - MainForm.BookView.cs: Display of the current book
    /// - MainForm.BookCover.cs: Book cover loading
    /// - MainForm.ReadStatus.cs: Read status management
    /// - MainForm.Rating.cs: Personal rating
    /// - MainForm.History.cs: Scan history
    /// - MainForm.Tags.cs: Tag management
    /// - MainForm.Settings.cs: Settings management
    /// - MainForm.UIHelpers.cs: UI helper methods
    /// </summary>
    public partial class MainForm : Form
    {
        private const int ScannerKeyCode = 132; // F21
        private const char PasteChar = (char)22; // Ctrl+V
        private const int BookTabIndex = 0;
        private const int SettingsTabIndex = 4;
        private const int CoverWidth = 84;
        private const int CoverHeight = 116;
        private const int DefaultLibraryId = 1;
        private const int AutoConnectDelayMs = 500;
        private const int TagUpdateDebounceMs = 400;

        private readonly IApiClient _apiClient;
        private readonly ISettingsStore _settingsStore;
        private readonly ScanHistory _history = new ScanHistory();
        private bool _isInitializing = true;

        public MainForm()
            : this(new ApiClientAdapter(), new FileSettingsStore())
        {
        }

        internal MainForm(IApiClient apiClient, ISettingsStore settingsStore)
        {
            _apiClient = apiClient ?? new ApiClientAdapter();
            _settingsStore = settingsStore ?? new FileSettingsStore();

            InitializeComponent();
            this.Closed += new EventHandler(MainForm_Closed);
            PopulateReadStatusCombo();
            PopulateRatingCombo();
            ClearBook();
            RefreshHistory();
            _isInitializing = false;
        }
    }
}
