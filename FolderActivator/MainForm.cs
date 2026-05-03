using System.Collections.Specialized;
using System.Diagnostics;
using System.Reflection;

namespace FolderActivator
{
    public partial class MainForm : Form
    {
        // WorkingAreaの70%のサイズを求めるのに使用する/
        // x * SCALE_FACTOR_NUM / SCALE_FACTOR_DEN
        private const int SCALE_FACTOR_NUM = 7;
        private const int SCALE_FACTOR_DEN = 10;
        // パスの表記名（短縮あり）からMainFormを算出するときのマージン
        private const int WIDTH_PADDING = 20;

        private const int MAX_FOLDER_COUNT = 26;
        private const int MAX_MRU_FOLDER_COUNT = 8;
        private const int HOTKEY_ID = 1;
        private const uint DEFAULT_HOT_KEY = (WinApi.MOD_ALT << 16) | (WinApi.MOD_CONTROL << 16) | (uint)Keys.IMEConvert;

        private static uint LoadHotKey()
        {
            // デフォルト値 Ctrl+Alt+変換
            uint hotKey = 0;
            try
            {
                hotKey = (uint)Properties.Settings.Default.HotKey;
            }
            catch { }
            if (hotKey == 0)
            {
                hotKey = DEFAULT_HOT_KEY;
            }
            return hotKey;
        }

        private static void SaveHotKey(uint hotKey)
        {
            Properties.Settings.Default.HotKey = (int)hotKey;
            Properties.Settings.Default.Save();
        }

        private static void SetHotKey(IntPtr hWnd, int id, uint hotKey)
        {
            var mods = hotKey >> 16;
            var code = (Keys)(hotKey & 0xffff);
            // idですでにホットキーが登録していたら、そのidの値が上書きされる。
            WinApi.RegisterHotKey(hWnd, id, mods, code);
        }

        private uint _hotKey;
        private readonly FolderList _folderList;

        public MainForm()
        {
            InitializeComponent();

            _hotKey = LoadHotKey();
            _folderList = new FolderList(MAX_FOLDER_COUNT, MAX_MRU_FOLDER_COUNT);

            this.HandleCreated += MainForm_HandleCreated;
            this.SizeChanged += MainForm_SizeChanged;
            this.FormClosing += MainForm_FormClosing;

            listViewFolders.ItemActivate += acceptButton_Click;
            listViewFolders.TipProvider = lvi => ((Folder)lvi.Tag!).Path;
            listViewFolders.ToolTip.AutoPopDelay = 30000; // 30sec

            acceptButton.Click += acceptButton_Click;
            cancelButton.Click += cancelButton_Click;
            openExplorerButton.Click += openExplorerButton_Click;

            configToolStripMenuItem.Click += configToolStripMenuItem_Click;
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
            SetHotKey(this.Handle, HOTKEY_ID, _hotKey);
            AdjustColumnWidth();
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
            // 現在のスクリーンのWorkingAreaを取得（マルチモニタ対応）
            Screen currentScreen = Screen.FromControl(this);
            var workingArea = currentScreen.WorkingArea;
            // workingAreaから固定値を差し引いて SCALE_FACTOR_NUM / SCALE_FACTOR_DEN のサイズとする
            var widthGap = this.Width - columnHeaderFolder.Width;
            var maxWidth = workingArea.Width * SCALE_FACTOR_NUM / SCALE_FACTOR_DEN - widthGap;
            using var shortPathBuilder = new ShortPathBuilder(listViewFolders, maxWidth);
            listViewFolders.Items.Clear();
            char key = 'A';
            foreach (var folder in _folderList.Update())
            {
                var lvi = new ListViewItem(key.ToString());
                var shortName = shortPathBuilder.GetShortName(folder.Segments);
                Debug.WriteLine($"UpdateView. shortName: {shortName}");
                lvi.SubItems.Add(shortName);
                lvi.Tag = folder;
                listViewFolders.Items.Add(lvi);
                key++;
            }
            if (listViewFolders.Items.Count > 0)
            {
                listViewFolders.Items[0].Selected = true;
            }
            this.Bounds = GetRequiredFormRect(workingArea, shortPathBuilder.MaxWidth);
            // AdjustColumnWidth(); SizeChangedイベントハンドラで呼び出す
        }

        private Rectangle GetRequiredFormRect(Rectangle workingArea, int maxPathNameWith)
        {
            var listViewHeight = listViewFolders.GetListViewRequiredHeight();
            var heightGap = this.Size.Height - listViewFolders.Height;
            var newFormHeight = heightGap + listViewHeight;
            // MainFormの最小値より小さくならない
            newFormHeight = Math.Max(newFormHeight, this.MinimumSize.Height);
            // workingAreaのスケールを掛けたものより大きくならない。例： workingAreaの70%以下にする
            newFormHeight = Math.Min(newFormHeight, workingArea.Width * SCALE_FACTOR_NUM / SCALE_FACTOR_DEN);

            var widthGap = this.Size.Width - columnHeaderFolder.Width;
            var newFormWidth = widthGap + maxPathNameWith;
            // MainFormの最小値より小さくならない
            newFormWidth = Math.Max(newFormWidth, this.MinimumSize.Width);
            // workingAreaのスケールを掛けたものより大きくならない。例： workingAreaの70%以下にする
            newFormWidth = Math.Min(newFormWidth, workingArea.Width * SCALE_FACTOR_NUM / SCALE_FACTOR_DEN);

            var x = Math.Max((workingArea.Width - newFormWidth) / 2, 0);
            var y = Math.Max((workingArea.Height - newFormHeight) / 2, 0);
            return new Rectangle(x, y, width: newFormWidth, height: newFormHeight);
        }

        private async void OnHotKey(int id)
        {
            if (id == HOTKEY_ID)
            {
                Debug.WriteLine("OnHotKey");
                UpdateView();
                this.Visible = true;
                WinApi.SetForegroundWindow(this.Handle);
                await Task.Yield();
                listViewFolders.Focus();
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
            var asm = Assembly.GetExecutingAssembly();
            var name = asm.GetName();
            var version = name.Version;
            var company = asm.GetCustomAttribute<AssemblyCompanyAttribute>()?.Company ?? "Unknown";
            var product = asm.GetCustomAttribute<AssemblyProductAttribute>()?.Product ?? "Unknown";
            var message = $"{product}\nVer. {version}\nProduced by {company}. 2026";
            MessageBox.Show(this, message, product, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void AdjustColumnWidth()
        {
            var scrollBarWidth = SystemInformation.VerticalScrollBarWidth;
            int width0 = columnHeaderKey.Width;
            int width1 = listViewFolders.ClientSize.Width - width0 - scrollBarWidth;
            columnHeaderFolder.Width = width1;
        }

        private void configToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using var configDialog = new ConfigDialog();
            configDialog.HotKey = _hotKey;
            if (configDialog.ShowDialog(this) == DialogResult.OK)
            {
                _hotKey = configDialog.HotKey;
                SetHotKey(this.Handle, HOTKEY_ID, _hotKey);
                SaveHotKey(_hotKey);
            }
        }
    }
}
