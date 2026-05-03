using System;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Forms;

namespace FolderActivator
{
    public class ToolTipListView : ListView
    {
        public delegate string GetTip(ListViewItem lvi);

        /// <summary>
        /// ListViewItem から ToolTip 文字列を取得するデリゲート
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public GetTip TipProvider { get; set; } = (_) => string.Empty;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ToolTip ToolTip => _toolTip;

        private readonly ToolTip _toolTip = new ToolTip();
        private ListViewItem? _lastItem = null;

        public ToolTipListView()
        {
            this.MouseMove += ToolTipListView_MouseMove;
            this.MouseLeave += ToolTipListView_MouseLeave;
        }

        private void ToolTipListView_MouseLeave(object? sender, EventArgs e)
        {
            _toolTip.Hide(this);
            _lastItem = null;
        }

        private void ToolTipListView_MouseMove(object? sender, MouseEventArgs e)
        {
            var info = this.HitTest(e.Location);
            var item = info.Item;

            if (item == null)
            {
                _toolTip.Hide(this);
                _lastItem = null;
                return;
            }

            if (item == _lastItem)
                return;

            _lastItem = item;

            string tip = TipProvider.Invoke(item);

            if (!string.IsNullOrEmpty(tip))
            {
                _toolTip.Show(tip, this, e.Location.X + 15, e.Location.Y + 15, 3000);
            }
            else
            {
                _toolTip.Hide(this);
            }
        }
    }
}
