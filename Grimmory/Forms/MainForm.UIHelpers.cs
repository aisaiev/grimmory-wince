using System;
using System.Drawing;
using System.Windows.Forms;
using Grimmory.Controls;

namespace Grimmory.Forms
{
    // UI Helper Methods
    partial class MainForm
    {
        private enum StatusKind
        {
            Good,
            Busy,
            Bad
        }

        private LoadingForm _loadingForm = null;

        private void ShowStatus(string text, StatusKind kind)
        {
            Color color = kind == StatusKind.Good ? Theme.GoodBackground
                : kind == StatusKind.Busy ? Theme.BusyBackground
                : Theme.BadBackground;

            statusPanel.BackColor = color;
            statusLabel.BackColor = color;
            statusLabel.Text = text;
        }

        // Only on the Book tab: a control on a hidden tab must not take the focus
        private void FocusIsbn()
        {
            if (tabControl.SelectedIndex == BookTabIndex)
                isbnTextbox.Focus();
        }

        private void ShowLoadingForm()
        {
            _loadingForm = new LoadingForm();
            int x = this.Left + (this.Width - _loadingForm.Width) / 2;
            int y = this.Top + (this.Height - _loadingForm.Height) / 2;
            _loadingForm.Location = new Point(x, y);
            _loadingForm.Show();
        }

        private void CloseLoadingForm()
        {
            if (_loadingForm != null)
            {
                _loadingForm.Close();
                _loadingForm.Dispose();
                _loadingForm = null;
            }
        }

        private void SetFormBusy()
        {
            isbnTextbox.Enabled = false;
            readStatusCombobox.Enabled = false;
            ratingCombobox.Enabled = false;
            Cursor.Current = Cursors.WaitCursor;
        }

        private void SetFormReady()
        {
            isbnTextbox.Enabled = true;
            readStatusCombobox.Enabled = !_isUpdatingStatus;
            ratingCombobox.Enabled = !_isUpdatingRating;
            Cursor.Current = Cursors.Default;
        }

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            FocusIsbn();

            if (tabControl.SelectedIndex == SettingsTabIndex)
            {
                LoadSettings();
            }
        }

        private void MainForm_Activated(object sender, EventArgs e)
        {
            FocusIsbn();
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            // A scan pastes into the focused control, so first go to the ISBN box from wherever the
            // focus is. The code arrives later than the key, with a short delay.
            if ((int)e.KeyCode == ScannerKeyCode && isbnTextbox.Enabled && !isbnTextbox.Focused)
            {
                tabControl.SelectedIndex = BookTabIndex;
                isbnTextbox.Focus();
                BeginScan();
            }
        }

        private void infoPage_Resize(object sender, EventArgs e)
        {
            LayoutInfoPage();
        }

        private void MainForm_Closed(object sender, EventArgs e)
        {
            if (_autoConnectTimer != null)
            {
                _autoConnectTimer.Enabled = false;
                _autoConnectTimer.Tick -= AutoConnectTimer_Tick;
                _autoConnectTimer.Dispose();
                _autoConnectTimer = null;
            }

            if (_tagUpdateTimer != null)
            {
                _tagUpdateTimer.Enabled = false;
                _tagUpdateTimer.Tick -= TagUpdateTimer_Tick;
                _tagUpdateTimer.Dispose();
                _tagUpdateTimer = null;
            }

            CloseLoadingForm();
        }

        private void SafeUiInvoke(Action action)
        {
            try
            {
                if (this.IsDisposed)
                    return;

                if (this.InvokeRequired)
                {
                    this.BeginInvoke(new EventHandler(delegate
                    {
                        action();
                    }));
                }
                else
                {
                    action();
                }
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
            }
        }
    }
}
