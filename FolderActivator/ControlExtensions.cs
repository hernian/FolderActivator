using System;
using System.Collections.Generic;
using System.Text;

namespace FolderActivator
{
    public static class ControlExtensions
    {
        public static int GetListViewRequiredHeight(this ListView lv)
        {
            int border = (lv.BorderStyle == BorderStyle.Fixed3D) ? 2 : 0;

            // ヘッダー高さ（Details のみ）
            int headerHeight = 0;
            if (lv.View == View.Details)
            {
                headerHeight = lv.Font.Height + 8; // 安定した概算
            }

            // 行がない場合はヘッダーだけ返す
            if (lv.Items.Count == 0)
                return headerHeight + border;

            // 1行の高さ
            int itemHeight = lv.GetItemRect(0).Height;

            return headerHeight + itemHeight * lv.Items.Count + border;
        }
        
        public static void ListBoxScrollToSelection(this ListBox listBox)
        {
            var index = listBox.SelectedIndex;
            if (index < 0)
            {
                return;
            }
            var visibleRowCount = listBox.ClientSize.Height / listBox.ItemHeight;
            int targetTop = Math.Max(0, index - visibleRowCount / 2);
            listBox.TopIndex = targetTop;
        }
    }
}
