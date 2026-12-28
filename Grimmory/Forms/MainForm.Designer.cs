namespace Grimmory.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.statusPanel = new System.Windows.Forms.Panel();
            this.statusLabel = new System.Windows.Forms.Label();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.bookPage = new System.Windows.Forms.TabPage();
            this.isbnTextbox = new System.Windows.Forms.TextBox();
            this.pictureLabel = new System.Windows.Forms.Label();
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.bookHeader = new Grimmory.Controls.BookHeader();
            this.shortFacts = new Grimmory.Controls.FactList();
            this.statusColorPanel = new System.Windows.Forms.Panel();
            this.readStatusCombobox = new System.Windows.Forms.ComboBox();
            this.ratingCombobox = new System.Windows.Forms.ComboBox();
            this.infoPage = new System.Windows.Forms.TabPage();
            this.infoFacts = new Grimmory.Controls.FactList();
            this.descriptionView = new Grimmory.Controls.TextView();
            this.tagsPage = new System.Windows.Forms.TabPage();
            this.tagsPanel = new System.Windows.Forms.Panel();
            this.noTagsLabel = new System.Windows.Forms.Label();
            this.historyPage = new System.Windows.Forms.TabPage();
            this.historyList = new Grimmory.Controls.HistoryList();
            this.historySummaryLabel = new System.Windows.Forms.Label();
            this.clearHistoryButton = new System.Windows.Forms.Button();
            this.settingsPage = new System.Windows.Forms.TabPage();
            this.settingsServerLabel = new System.Windows.Forms.Label();
            this.settingsServerTexbox = new System.Windows.Forms.TextBox();
            this.settingsUserLabel = new System.Windows.Forms.Label();
            this.settingsUserTextbox = new System.Windows.Forms.TextBox();
            this.settingsPasswordLabel = new System.Windows.Forms.Label();
            this.settingsPasswordTextbox = new System.Windows.Forms.TextBox();
            this.autoConnectCheckbox = new System.Windows.Forms.CheckBox();
            this.saveButton = new System.Windows.Forms.Button();
            this.connectButton = new System.Windows.Forms.Button();
            this.statusPanel.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.bookPage.SuspendLayout();
            this.infoPage.SuspendLayout();
            this.tagsPage.SuspendLayout();
            this.tagsPanel.SuspendLayout();
            this.historyPage.SuspendLayout();
            this.settingsPage.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusPanel
            // 
            this.statusPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.statusPanel.Controls.Add(this.statusLabel);
            this.statusPanel.Location = new System.Drawing.Point(0, 273);
            this.statusPanel.Name = "statusPanel";
            this.statusPanel.Size = new System.Drawing.Size(238, 22);
            // 
            // statusLabel
            // 
            this.statusLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.statusLabel.Location = new System.Drawing.Point(5, 3);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(228, 17);
            this.statusLabel.Text = "Disconnected";
            // 
            // tabControl
            // 
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Controls.Add(this.bookPage);
            this.tabControl.Controls.Add(this.infoPage);
            this.tabControl.Controls.Add(this.tagsPage);
            this.tabControl.Controls.Add(this.historyPage);
            this.tabControl.Controls.Add(this.settingsPage);
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(238, 273);
            this.tabControl.TabIndex = 4;
            this.tabControl.SelectedIndexChanged += new System.EventHandler(this.tabControl_SelectedIndexChanged);
            // 
            // bookPage
            // 
            this.bookPage.BackColor = System.Drawing.Color.White;
            this.bookPage.Controls.Add(this.isbnTextbox);
            this.bookPage.Controls.Add(this.pictureLabel);
            this.bookPage.Controls.Add(this.pictureBox);
            this.bookPage.Controls.Add(this.bookHeader);
            this.bookPage.Controls.Add(this.shortFacts);
            this.bookPage.Controls.Add(this.statusColorPanel);
            this.bookPage.Controls.Add(this.readStatusCombobox);
            this.bookPage.Controls.Add(this.ratingCombobox);
            this.bookPage.Location = new System.Drawing.Point(4, 25);
            this.bookPage.Name = "bookPage";
            this.bookPage.Size = new System.Drawing.Size(230, 244);
            this.bookPage.Text = "Book";
            // 
            // isbnTextbox
            // 
            this.isbnTextbox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.isbnTextbox.Location = new System.Drawing.Point(3, 3);
            this.isbnTextbox.Name = "isbnTextbox";
            this.isbnTextbox.Size = new System.Drawing.Size(224, 23);
            this.isbnTextbox.TabIndex = 10;
            this.isbnTextbox.GotFocus += new System.EventHandler(this.isbnTextbox_GotFocus);
            this.isbnTextbox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.isbnTextbox_KeyDown);
            this.isbnTextbox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.isbnTextbox_KeyPress);
            this.isbnTextbox.KeyUp += new System.Windows.Forms.KeyEventHandler(this.isbnTextbox_KeyUp);
            // 
            // pictureLabel
            // 
            this.pictureLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
            this.pictureLabel.Location = new System.Drawing.Point(14, 78);
            this.pictureLabel.Name = "pictureLabel";
            this.pictureLabel.Size = new System.Drawing.Size(62, 18);
            this.pictureLabel.Text = "No cover";
            this.pictureLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // pictureBox
            // 
            this.pictureBox.Location = new System.Drawing.Point(3, 30);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox.Size = new System.Drawing.Size(84, 116);
            this.pictureBox.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox_Paint);
            // 
            // bookHeader
            // 
            this.bookHeader.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.bookHeader.Location = new System.Drawing.Point(92, 29);
            this.bookHeader.Name = "bookHeader";
            this.bookHeader.Size = new System.Drawing.Size(135, 118);
            // 
            // shortFacts
            // 
            this.shortFacts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.shortFacts.Location = new System.Drawing.Point(3, 150);
            this.shortFacts.Name = "shortFacts";
            this.shortFacts.NameWidth = 60;
            this.shortFacts.Separators = false;
            this.shortFacts.Size = new System.Drawing.Size(224, 36);
            // 
            // statusColorPanel
            // 
            this.statusColorPanel.Location = new System.Drawing.Point(3, 190);
            this.statusColorPanel.Name = "statusColorPanel";
            this.statusColorPanel.Size = new System.Drawing.Size(6, 23);
            // 
            // readStatusCombobox
            // 
            this.readStatusCombobox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.readStatusCombobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.readStatusCombobox.Location = new System.Drawing.Point(11, 190);
            this.readStatusCombobox.Name = "readStatusCombobox";
            this.readStatusCombobox.Size = new System.Drawing.Size(119, 23);
            this.readStatusCombobox.TabIndex = 14;
            this.readStatusCombobox.SelectedIndexChanged += new System.EventHandler(this.readStatusCombobox_SelectedIndexChanged);
            // 
            // ratingCombobox
            // 
            this.ratingCombobox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ratingCombobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ratingCombobox.Location = new System.Drawing.Point(134, 190);
            this.ratingCombobox.Name = "ratingCombobox";
            this.ratingCombobox.Size = new System.Drawing.Size(93, 23);
            this.ratingCombobox.TabIndex = 15;
            this.ratingCombobox.SelectedIndexChanged += new System.EventHandler(this.ratingCombobox_SelectedIndexChanged);
            // 
            // infoPage
            // 
            this.infoPage.BackColor = System.Drawing.Color.White;
            this.infoPage.Controls.Add(this.infoFacts);
            this.infoPage.Controls.Add(this.descriptionView);
            this.infoPage.Location = new System.Drawing.Point(4, 25);
            this.infoPage.Name = "infoPage";
            this.infoPage.Size = new System.Drawing.Size(230, 244);
            this.infoPage.Text = "Info";
            this.infoPage.Resize += new System.EventHandler(this.infoPage_Resize);
            // 
            // infoFacts
            // 
            this.infoFacts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.infoFacts.Location = new System.Drawing.Point(3, 2);
            this.infoFacts.Name = "infoFacts";
            this.infoFacts.Size = new System.Drawing.Size(224, 108);
            // 
            // descriptionView
            // 
            this.descriptionView.Location = new System.Drawing.Point(0, 112);
            this.descriptionView.Name = "descriptionView";
            this.descriptionView.Size = new System.Drawing.Size(230, 132);
            // 
            // tagsPage
            // 
            this.tagsPage.BackColor = System.Drawing.Color.White;
            this.tagsPage.Controls.Add(this.tagsPanel);
            this.tagsPage.Location = new System.Drawing.Point(4, 25);
            this.tagsPage.Name = "tagsPage";
            this.tagsPage.Size = new System.Drawing.Size(230, 244);
            this.tagsPage.Text = "Tags";
            // 
            // tagsPanel
            // 
            this.tagsPanel.AutoScroll = true;
            this.tagsPanel.BackColor = System.Drawing.Color.White;
            this.tagsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tagsPanel.Controls.Add(this.noTagsLabel);
            this.tagsPanel.Location = new System.Drawing.Point(0, 0);
            this.tagsPanel.Name = "tagsPanel";
            this.tagsPanel.Size = new System.Drawing.Size(230, 244);
            // 
            // noTagsLabel
            // 
            this.noTagsLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
            this.noTagsLabel.Location = new System.Drawing.Point(4, 6);
            this.noTagsLabel.Name = "noTagsLabel";
            this.noTagsLabel.Size = new System.Drawing.Size(200, 18);
            this.noTagsLabel.Text = "No tags";
            // 
            // historyPage
            // 
            this.historyPage.BackColor = System.Drawing.Color.White;
            this.historyPage.Controls.Add(this.historyList);
            this.historyPage.Controls.Add(this.historySummaryLabel);
            this.historyPage.Controls.Add(this.clearHistoryButton);
            this.historyPage.Location = new System.Drawing.Point(4, 25);
            this.historyPage.Name = "historyPage";
            this.historyPage.Size = new System.Drawing.Size(230, 244);
            this.historyPage.Text = "History";
            // 
            // historyList
            // 
            this.historyList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.historyList.Location = new System.Drawing.Point(0, 0);
            this.historyList.Name = "historyList";
            this.historyList.Size = new System.Drawing.Size(230, 216);
            this.historyList.RecordClick += new System.EventHandler(this.historyList_RecordClick);
            // 
            // historySummaryLabel
            // 
            this.historySummaryLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.historySummaryLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
            this.historySummaryLabel.Location = new System.Drawing.Point(4, 223);
            this.historySummaryLabel.Name = "historySummaryLabel";
            this.historySummaryLabel.Size = new System.Drawing.Size(150, 17);
            // 
            // clearHistoryButton
            // 
            this.clearHistoryButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.clearHistoryButton.Location = new System.Drawing.Point(167, 219);
            this.clearHistoryButton.Name = "clearHistoryButton";
            this.clearHistoryButton.Size = new System.Drawing.Size(60, 22);
            this.clearHistoryButton.TabIndex = 1;
            this.clearHistoryButton.Text = "Clear";
            this.clearHistoryButton.Click += new System.EventHandler(this.clearHistoryButton_Click);
            // 
            // settingsPage
            // 
            this.settingsPage.BackColor = System.Drawing.Color.White;
            this.settingsPage.Controls.Add(this.settingsServerLabel);
            this.settingsPage.Controls.Add(this.settingsServerTexbox);
            this.settingsPage.Controls.Add(this.settingsUserLabel);
            this.settingsPage.Controls.Add(this.settingsUserTextbox);
            this.settingsPage.Controls.Add(this.settingsPasswordLabel);
            this.settingsPage.Controls.Add(this.settingsPasswordTextbox);
            this.settingsPage.Controls.Add(this.autoConnectCheckbox);
            this.settingsPage.Controls.Add(this.saveButton);
            this.settingsPage.Controls.Add(this.connectButton);
            this.settingsPage.Location = new System.Drawing.Point(4, 25);
            this.settingsPage.Name = "settingsPage";
            this.settingsPage.Size = new System.Drawing.Size(230, 244);
            this.settingsPage.Text = "Setup";
            // 
            // settingsServerLabel
            // 
            this.settingsServerLabel.Location = new System.Drawing.Point(3, 9);
            this.settingsServerLabel.Name = "settingsServerLabel";
            this.settingsServerLabel.Size = new System.Drawing.Size(62, 18);
            this.settingsServerLabel.Text = "Server";
            // 
            // settingsServerTexbox
            // 
            this.settingsServerTexbox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.settingsServerTexbox.Location = new System.Drawing.Point(67, 6);
            this.settingsServerTexbox.Name = "settingsServerTexbox";
            this.settingsServerTexbox.Size = new System.Drawing.Size(160, 23);
            this.settingsServerTexbox.TabIndex = 14;
            // 
            // settingsUserLabel
            // 
            this.settingsUserLabel.Location = new System.Drawing.Point(3, 39);
            this.settingsUserLabel.Name = "settingsUserLabel";
            this.settingsUserLabel.Size = new System.Drawing.Size(62, 18);
            this.settingsUserLabel.Text = "User";
            // 
            // settingsUserTextbox
            // 
            this.settingsUserTextbox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.settingsUserTextbox.Location = new System.Drawing.Point(67, 36);
            this.settingsUserTextbox.Name = "settingsUserTextbox";
            this.settingsUserTextbox.Size = new System.Drawing.Size(160, 23);
            this.settingsUserTextbox.TabIndex = 15;
            // 
            // settingsPasswordLabel
            // 
            this.settingsPasswordLabel.Location = new System.Drawing.Point(3, 69);
            this.settingsPasswordLabel.Name = "settingsPasswordLabel";
            this.settingsPasswordLabel.Size = new System.Drawing.Size(62, 18);
            this.settingsPasswordLabel.Text = "Password";
            // 
            // settingsPasswordTextbox
            // 
            this.settingsPasswordTextbox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.settingsPasswordTextbox.Location = new System.Drawing.Point(67, 66);
            this.settingsPasswordTextbox.Name = "settingsPasswordTextbox";
            this.settingsPasswordTextbox.PasswordChar = '*';
            this.settingsPasswordTextbox.Size = new System.Drawing.Size(160, 23);
            this.settingsPasswordTextbox.TabIndex = 16;
            // 
            // autoConnectCheckbox
            // 
            this.autoConnectCheckbox.BackColor = System.Drawing.Color.White;
            this.autoConnectCheckbox.Location = new System.Drawing.Point(67, 96);
            this.autoConnectCheckbox.Name = "autoConnectCheckbox";
            this.autoConnectCheckbox.Size = new System.Drawing.Size(120, 20);
            this.autoConnectCheckbox.TabIndex = 19;
            this.autoConnectCheckbox.Text = "Autoconnect";
            // 
            // saveButton
            // 
            this.saveButton.Location = new System.Drawing.Point(3, 126);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(109, 26);
            this.saveButton.TabIndex = 20;
            this.saveButton.Text = "Save";
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // connectButton
            // 
            this.connectButton.Location = new System.Drawing.Point(118, 126);
            this.connectButton.Name = "connectButton";
            this.connectButton.Size = new System.Drawing.Size(109, 26);
            this.connectButton.TabIndex = 21;
            this.connectButton.Text = "Connect";
            this.connectButton.Click += new System.EventHandler(this.connectButton_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(238, 295);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.statusPanel);
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.Text = "Grimmory";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.Activated += new System.EventHandler(this.MainForm_Activated);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MainForm_KeyDown);
            this.statusPanel.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.bookPage.ResumeLayout(false);
            this.infoPage.ResumeLayout(false);
            this.tagsPage.ResumeLayout(false);
            this.tagsPanel.ResumeLayout(false);
            this.historyPage.ResumeLayout(false);
            this.settingsPage.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel statusPanel;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage bookPage;
        private System.Windows.Forms.TextBox isbnTextbox;
        private System.Windows.Forms.Label pictureLabel;
        private System.Windows.Forms.PictureBox pictureBox;
        private Grimmory.Controls.BookHeader bookHeader;
        private Grimmory.Controls.FactList shortFacts;
        private System.Windows.Forms.Panel statusColorPanel;
        private System.Windows.Forms.ComboBox readStatusCombobox;
        private System.Windows.Forms.ComboBox ratingCombobox;
        private System.Windows.Forms.TabPage infoPage;
        private Grimmory.Controls.FactList infoFacts;
        private Grimmory.Controls.TextView descriptionView;
        private System.Windows.Forms.TabPage tagsPage;
        private System.Windows.Forms.Panel tagsPanel;
        private System.Windows.Forms.Label noTagsLabel;
        private System.Windows.Forms.TabPage historyPage;
        private Grimmory.Controls.HistoryList historyList;
        private System.Windows.Forms.Label historySummaryLabel;
        private System.Windows.Forms.Button clearHistoryButton;
        private System.Windows.Forms.TabPage settingsPage;
        private System.Windows.Forms.Label settingsServerLabel;
        private System.Windows.Forms.TextBox settingsServerTexbox;
        private System.Windows.Forms.Label settingsUserLabel;
        private System.Windows.Forms.TextBox settingsUserTextbox;
        private System.Windows.Forms.Label settingsPasswordLabel;
        private System.Windows.Forms.TextBox settingsPasswordTextbox;
        private System.Windows.Forms.CheckBox autoConnectCheckbox;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button connectButton;
    }
}
