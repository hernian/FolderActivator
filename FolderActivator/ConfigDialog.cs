using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace FolderActivator
{
    public partial class ConfigDialog : Form
    {
        private record ModifierFlag(string Name, uint Flag);
        private record KeyListItem(string Name, uint Code);
        private static readonly IReadOnlyList<ModifierFlag> MODIFIER_FLAGS = [
            new ModifierFlag("altCheckBox", WinApi.MOD_ALT),
            new ModifierFlag("ctrlCheckBox", WinApi.MOD_CONTROL),
            new ModifierFlag("shiftCheckBox", WinApi.MOD_SHIFT),
            new ModifierFlag("winCheckBox", WinApi.MOD_WIN),
            ];
        private static readonly IReadOnlyList<KeyListItem> KEY_FLAG_DEFS = [
            new KeyListItem("かな", 0x15),
            new KeyListItem("漢字", 0x19),
            new KeyListItem("変換", 0x1c),
            new KeyListItem("無変換", 0x1d),
            ];
        private static readonly IReadOnlyList<KeyListItem> KEY_LIST_ITEMS = CreateKeyListItems();

        private static IReadOnlyList<KeyListItem> CreateKeyListItems()
        {
            var itemList = new List<KeyListItem>();
            for (char ch = 'A'; ch <= 'Z'; ch++)
            {
                itemList.Add(new KeyListItem(ch.ToString(), ch));
            }
            for (char ch = '0'; ch <= '9'; ch++)
            {
                itemList.Add(new KeyListItem(ch.ToString(), ch));
            }
            for (uint i = 1; i <= 24; i++)
            {
                itemList.Add(new KeyListItem($"F{i}", 0x70 + i - 1));
            }
            itemList.AddRange(KEY_FLAG_DEFS);
            return itemList;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public uint HotKey
        {
            get
            {
                uint hotKey = 0;
                foreach (var checkBox in _modCheckBoxes)
                {
                    var mf = (ModifierFlag)checkBox.Tag!;
                    hotKey |= checkBox.Checked ? (mf.Flag << 16) : 0;
                }
                var item = (KeyListItem?)keyListBox.SelectedItem
                    ?? throw new InvalidOperationException("No item selected.");
                hotKey |= item.Code;
                return hotKey;
            }
            set
            {
                try
                {
                    var mods = value >> 16;
                    foreach (var checkBox in _modCheckBoxes)
                    {
                        var mf = (ModifierFlag)checkBox.Tag!;
                        checkBox.Checked = (mods & mf.Flag) != 0;
                    }
                    var code = value & 0xffff;
                    var item = keyListBox
                        .Items
                        .Cast<KeyListItem>()
                        .FirstOrDefault(item => item.Code == code)
                        ?? throw new InvalidOperationException($"Missing code. HotKey: {value:x4}");
                    keyListBox.SelectedItem = item;
                }
                catch
                {
                    keyListBox.SelectedIndex = 0;
                }
                keyListBox.ListBoxScrollToSelection();
                UpdateStatus();
            }
        }

        private readonly IReadOnlyList<CheckBox> _modCheckBoxes;

        public ConfigDialog()
        {
            InitializeComponent();

            var checkBoxList = new List<CheckBox>();
            foreach (var mf in MODIFIER_FLAGS)
            {
                var checkBox = this.Controls
                    .Find(mf.Name, true)
                    .Cast<CheckBox>()
                    .FirstOrDefault()
                    ?? throw new InvalidOperationException("Missing control. Name: {name}");
                checkBox.Tag = mf;
                checkBox.CheckedChanged += (_, __) => this.UpdateStatus();
                checkBoxList.Add(checkBox);
            }
            _modCheckBoxes = checkBoxList;

            keyListBox.DisplayMember = "Name";
            foreach (var item in KEY_LIST_ITEMS)
            {
                keyListBox.Items.Add(item);
            }
            keyListBox.SelectedIndexChanged += (_, __) => this.UpdateStatus();

            UpdateStatus();
        }

        private bool IsValid()
        {
            var isModChecked = _modCheckBoxes.Any(checkBox => checkBox.Checked);
            if (!isModChecked)
            {
                return false;
            }
            var selectedKey = keyListBox.SelectedItem;
            if (selectedKey == null)
            {
                return false;
            }
            return true;
        }

        private void UpdateStatus()
        {
            var isValid = this.IsValid();
            acceptButton.Enabled = isValid;
        }
    }
}
