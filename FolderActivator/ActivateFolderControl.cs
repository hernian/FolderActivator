using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FolderActivator
{
    public partial class ActivateFolderControl : UserControl
    {
        private record Item(char Key, FolderItem FolderItem);

        public event EventHandler Accepted;
        public event EventHandler Canceled;

        public Button AcceptButton => buttonOK;
        public Button CancelButton => buttonCancel;

        private readonly List<Item> _keyItemList = new();

#pragma warning disable CS8618 // null 非許容のフィールドには、コンストラクターの終了時に null 以外の値が入っていなければなりません。'required' 修飾子を追加するか、Null 許容として宣言することを検討してください。
        public ActivateFolderControl()
#pragma warning restore CS8618 // null 非許容のフィールドには、コンストラクターの終了時に null 以外の値が入っていなければなりません。'required' 修飾子を追加するか、Null 許容として宣言することを検討してください。
        {
            InitializeComponent();
            this.SizeChanged += ActivateFolderControl_SizeChanged;
            this.PreviewKeyDown += ActivateFolderControl_PreviewKeyDown;
            buttonOK.Click += (_, e) => this.Accepted?.Invoke(this, e);
            buttonCancel.Click += (_, e) => this.Canceled?.Invoke(this, e);
        }

        private void ActivateFolderControl_PreviewKeyDown(object? sender, PreviewKeyDownEventArgs e)
        {
            if ((int)Keys.A <= e.KeyValue && e.KeyValue <= (int)Keys.Z)
            {
                char key = (char)e.KeyValue;
                var selectLvi = listViewFolders
                    .Items
                    .Cast<ListViewItem>()
                    .FirstOrDefault(lvi => ((Item)lvi.Tag!).Key == key);
                if (selectLvi != default)
                {
                    selectLvi.Selected = true;
                }
            }
        }

        public void AddFolderItems(IEnumerable<FolderItem> folderItems)
        {
            listViewFolders.Items.Clear();
            foreach (var fi in folderItems)
            {
                var item = GetFolderKey(fi);
                var keyStr = (item.Key != default) ? item.Key.ToString() : string.Empty;
                var lvi = new ListViewItem(keyStr);
                lvi.SubItems.Add(item.FolderItem.Folder);
                lvi.Tag = item;
                listViewFolders.Items.Add(lvi);
            }
            if (listViewFolders.Items.Count > 0)
            {
                listViewFolders.Items[0].Selected = true;
            }
        }
        public FolderItem? GetSelectedFolderItem()
        {
            Debug.WriteLine("GetSelectedFolderItem");
            foreach (var lvi in listViewFolders.Items.Cast<ListViewItem>())
            {
                Debug.WriteLine($"  {lvi.Selected}, {(Item)lvi.Tag!}");
            }

            var selected = listViewFolders.SelectedItems;
            return (selected.Count > 0) ? ((Item)selected[0].Tag!).FolderItem : null;
        }

        public void FocusFirstControl()
        {
            listViewFolders.Focus();
        }

        private void ActivateFolderControl_SizeChanged(object? sender, EventArgs e)
        {
            var vScrollBarWidth = SystemInformation.VerticalScrollBarWidth;
            columnHeaderFolder.Width = listViewFolders.ClientSize.Width - vScrollBarWidth - columnHeaderKey.Width;
        }

        private Item GetFolderKey(FolderItem folderItem)
        {
            // 1. Folderが一致するものを探す
            var item = _keyItemList.FirstOrDefault(item => item.FolderItem.CompareTo(folderItem) == 0);
            if (item != default)
            {
                return item;
            }
            // segmentを後ろから一文字目をKeyとして使用済みでないものを探す
            foreach (var seg in folderItem.Segments.Reverse())
            {
                if (seg.Length == 0)
                {
                    continue;
                }
                char key = char.ToUpper(seg[0]);
                if (!_keyItemList.Any(item => item.Key == key))
                {
                    var newItem = new Item(key, folderItem);
                    _keyItemList.Add(newItem);
                    return newItem;
                }
            }
            var noKeyItem = new Item(Key: default, folderItem);
            return noKeyItem;
        }
    }

}
