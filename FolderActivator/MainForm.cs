using System.Collections.Specialized;
using System.Diagnostics;

namespace FolderActivator
{
    public partial class MainForm : Form
    {
        private const int HOTKEY_ID = 1;
        private readonly FolderActivator _folderActivator;
        private readonly ActivateFolderControl _activateFolderControl;
        private readonly ConfigControl _configControl;
        private IReadOnlyList<FolderItem> _folderItemList;

        public MainForm()
        {
            InitializeComponent();

            _folderActivator = new FolderActivator();

            _activateFolderControl = new ActivateFolderControl { Dock = DockStyle.Fill };
            _activateFolderControl.Accepted += activateFolderControl_Accepted;
            _activateFolderControl.Canceled += (_, __) => this.Visible = false;

            _configControl = new ConfigControl { Dock = DockStyle.Fill };
            _configControl.Accepted += configControl_Accepted;
            _configControl.Canceled += (_, __) => this.Visible = false;

            tabPage1.Controls.Add(_activateFolderControl);
            tabPage2.Controls.Add(_configControl);
            tabControl.SelectedIndexChanged += tabControl_SelectedIndexChanged;
            // 最初に1回切り替わったことにしてAcceptButtonとCancelButtonを設定させる
            tabControl_SelectedIndexChanged(tabControl, EventArgs.Empty);

            this.HandleCreated += MainForm_HandleCreated;
            this.SizeChanged += MainForm_SizeChanged;

            preferencesToolStripMenuItem.Click += (_, __) => SetPreferences();
            aboutToolStripMenuItem.Click += (_, __) => ShowAbout();
            exitToolStripMenuItem.Click += (_, __) => Exit();

            _folderItemList = LoadRegisteredFolders();
        }

        private void activateFolderControl_Accepted(object? sender, EventArgs e)
        {
            var folderItem = _activateFolderControl.GetSelectedFolderItem();
            Debug.WriteLine($"activateFolderControl_Accepted {folderItem}");
            if (folderItem != null)
            {
                _folderActivator.Activate(folderItem.Folder);
            }
            this.Visible = false;
        }

        private void configControl_Accepted(object? sender, EventArgs e)
        {
            _folderItemList = _configControl.GetCheckedItems();
            SaveRegisteredFolders(_folderItemList);
            this.Visible = false;
        }

        private void tabControl_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (tabControl.SelectedTab == tabPage1)
            {
                this.AcceptButton = _activateFolderControl.AcceptButton;
                this.CancelButton = _activateFolderControl.CancelButton;
                _activateFolderControl.FocusFirstControl();
            }
            else
            {
                this.AcceptButton = _configControl.AcceptButton;
                this.CancelButton = _configControl.CancelButton;
                _configControl.FocusFirstControl();
            }
        }

        private void MainForm_HandleCreated(object? sender, EventArgs e)
        {
            var mods = WinApi.MOD_ALT | WinApi.MOD_CONTROL;
            WinApi.RegisterHotKey(this.Handle, HOTKEY_ID, mods, Keys.IMEConvert);

            SetupFolderActivationItems();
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

        private void UpdatePages()
        {
            _activateFolderControl.AddFolderItems(_folderItemList);

            var unknownFolderItems = _folderActivator
                .Folders()
                .Select(f => new FolderItem(f))
                .ToList();
            _configControl.AddFolders(_folderItemList, unknownFolderItems);
        }

        private void OnHotKey(int id)
        {
            if (id == HOTKEY_ID)
            {
                UpdatePages();
                tabControl.SelectedIndex = 0;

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

        private IReadOnlyList<FolderItem> LoadRegisteredFolders()
        {
            var folderItemList = new List<FolderItem>();
            var collection = Properties.Settings.Default.RegisteredFolders;
            if (collection != null)
            {
                foreach (var folder in collection.Cast<string>())
                {
                    var folderItem = new FolderItem(folder);
                    folderItemList.Add(folderItem);
                }
            }
            return folderItemList;
        }

        private void SaveRegisteredFolders(IReadOnlyList<FolderItem> folderItems)
        {
            var collection = new StringCollection();
            foreach (var folderItem in folderItems)
            {
                collection.Add(folderItem.Folder);
            }
            Properties.Settings.Default.RegisteredFolders = collection;
            Properties.Settings.Default.Save();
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

        private void SetupFolderActivationItems()
        {
            /*
            foreach (var item in _folderActivationItemList)
            {
                var lvi = new ListViewItem(item.Key.ToString());
                lvi.SubItems.Add(item.Folder);
                lvi.Tag = item;
                listViewFolderActivation.Items.Add(lvi);
            }
            if (listViewFolderActivation.Items.Count > 0)
            {
                listViewFolderActivation.Items[0].Selected = true;
            }
            */
        }

        private void AdjustColumnWidth()
        {
            /*
            var scrollBarWidth = SystemInformation.VerticalScrollBarWidth;
            int width0 = columnHeaderKey.Width;
            int width1 = listViewFolderActivation.ClientSize.Width - width0 - scrollBarWidth;
            columnHeaderFolder.Width = width1;
            */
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
