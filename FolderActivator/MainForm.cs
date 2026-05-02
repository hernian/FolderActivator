using System.Collections.Specialized;
using System.Diagnostics;

namespace FolderActivator
{
    public partial class MainForm : Form
    {
        private const int MAX_FOLDER_COUNT = 26;
        private const int MAX_MRU_FOLDER_COUNT = 8;
        private const int HOTKEY_ID = 1;
        private readonly FolderList _folderList;

        public MainForm()
        {
            InitializeComponent();

            _folderList = new FolderList(MAX_FOLDER_COUNT, MAX_MRU_FOLDER_COUNT);

            this.HandleCreated += MainForm_HandleCreated;
            this.SizeChanged += MainForm_SizeChanged;
            this.FormClosing += MainForm_FormClosing;
            listViewFolders.ItemActivate += acceptButton_Click;
            acceptButton.Click += acceptButton_Click;
            cancelButton.Click += cancelButton_Click;
            openExplorerButton.Click += openExplorerButton_Click;

            preferencesToolStripMenuItem.Click += (_, __) => SetPreferences();
            aboutToolStripMenuItem.Click += (_, __) => ShowAbout();
            exitToolStripMenuItem.Click += (_, __) => Exit();
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Visible = false;
            }
        }

        private void openExplorerButton_Click(object? sender, EventArgs e)
        {
            FolderActivator.OpenExplorer();
            this.Visible = false;
        }

        private void cancelButton_Click(object? sender, EventArgs e)
        {
            this.Visible = false;
        }

        private void acceptButton_Click(object? sender, EventArgs e)
        {
            var selected = listViewFolders
                .SelectedItems
                .Cast<ListViewItem>()
                .Select(lvi => (Folder)lvi.Tag!)
                .FirstOrDefault();
            if (selected != default)
            {
                FolderActivator.Activate(selected.Path, _folderList);
                this.Visible = false;
                selected.Touch();
                _folderList.Save();
            }
            this.Visible = false;
        }

        private void MainForm_HandleCreated(object? sender, EventArgs e)
        {
            var mods = WinApi.MOD_ALT | WinApi.MOD_CONTROL;
            WinApi.RegisterHotKey(this.Handle, HOTKEY_ID, mods, Keys.IMEConvert);
        }

        private void MainForm_SizeChanged(object? sender, EventArgs e)
        {
            AdjustColumnWidth();
        }

        private void CleanUp()
        {
            WinApi.UnregisterHotKey(this.Handle, HOTKEY_ID);
        }

        private void Exit()
        {
            // Application.Run()の引数にFormを与えていないので、
            // FormClosingやFormClosedイベントは発生しない。
            // ここでクリーンアップすること
            CleanUp();
            Application.Exit();
        }

        private void UpdateView()
        {
            listViewFolders.Items.Clear();
            char key = 'A';
            foreach (var folder in _folderList.Update())
            {
                var lvi = new ListViewItem(key.ToString());
                lvi.SubItems.Add(folder.Path);
                lvi.Tag = folder;
                listViewFolders.Items.Add(lvi);
                key++;
            }
            if (listViewFolders.Items.Count > 0)
            {
                listViewFolders.Items[0].Selected = true;
            }
        }

        private void OnHotKey(int id)
        {
            if (id == HOTKEY_ID)
            {
                Debug.WriteLine("OnHotKey");
                AdjustColumnWidth();
                UpdateView();
                this.Visible = true;
                WinApi.SetForegroundWindow(this.Handle);
            }
        }

        private void SetPreferences()
        {
            try
            {
                var preferencesDialog = new PreferencesDialog();
                var result = preferencesDialog.ShowDialog(this);
                if (result == DialogResult.OK)
                {
                    // ToDo: Update settings
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WinApi.WM_HOTKEY)
            {
                OnHotKey(m.WParam.ToInt32());
                return;
            }
            base.WndProc(ref m);
        }

        private void ShowAbout()
        {
            MessageBox.Show(this, "FolderActivator", "Version...", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void AdjustColumnWidth()
        {
            var scrollBarWidth = SystemInformation.VerticalScrollBarWidth;
            int width0 = columnHeaderKey.Width;
            int width1 = listViewFolders.ClientSize.Width - width0 - scrollBarWidth;
            columnHeaderFolder.Width = width1;
        }

        private void OnItemSelected()
        {
            /*
            try
            {
                if (listViewFolderActivation.SelectedItems.Count == 0)
                {
                    return;
                }
                var item = (FolderActivationItem)listViewFolderActivation.SelectedItems[0].Tag!;
                Debug.WriteLine($"Activate {item.Folder}");
                _folderActivator.Activate(item.Folder);
            }
            finally
            {
                this.Visible = false;
            }
            */
        }
    }
}
