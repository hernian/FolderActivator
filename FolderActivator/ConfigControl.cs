using Shell32.Interop;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FolderActivator
{
    public partial class ConfigControl : UserControl
    {
        private record Item(bool Checked, FolderItem FolderItem)
        {
            public override string ToString() => this.FolderItem.Folder;
        }

        public Button AcceptButton => buttonOK;
        public Button CancelButton => buttonCancel;

        public event EventHandler Accepted;
        public event EventHandler Canceled;

#pragma warning disable CS8618 // null 非許容のフィールドには、コンストラクターの終了時に null 以外の値が入っていなければなりません。'required' 修飾子を追加するか、Null 許容として宣言することを検討してください。
        public ConfigControl()
#pragma warning restore CS8618 // null 非許容のフィールドには、コンストラクターの終了時に null 以外の値が入っていなければなりません。'required' 修飾子を追加するか、Null 許容として宣言することを検討してください。
        {
            InitializeComponent();
            buttonOK.Click += (_, e) => this.Accepted?.Invoke(this, e);
            buttonCancel.Click += (_, e) => this.Canceled?.Invoke(this, e);
        }

        public void AddFolders(IEnumerable<FolderItem> checkedFolderItems, IEnumerable<FolderItem> unknownFolderItems)
        {
            var itemList = new List<Item>();

            var items = checkedFolderItems.Select(folderItem => new Item(Checked: true, folderItem));
            itemList.AddRange(items);

            foreach (var folderItem in unknownFolderItems)
            {
                if (!itemList.Any(item => item.FolderItem.CompareTo(folderItem) == 0))
                {
                    var item = new Item(Checked: false, folderItem);
                    itemList.Add(item);
                }
            }
            
            checkedListBoxFolders.Items.Clear();
            foreach (var item in itemList.OrderBy(item => item.FolderItem))
            {
                checkedListBoxFolders.Items.Add(item, item.Checked);
            }
        }

        public IReadOnlyList<FolderItem> GetCheckedItems()
        {
            var result = checkedListBoxFolders
                .CheckedItems
                .OfType<Item>()
                .Select(i => i.FolderItem)
                .ToList();
            return result;
        }

        public void FocusFirstControl()
        {
            checkedListBoxFolders.Focus();
        }
    }
}
