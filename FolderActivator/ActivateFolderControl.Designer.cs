namespace FolderActivator
{
    partial class ActivateFolderControl
    {
        /// <summary> 
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region コンポーネント デザイナーで生成されたコード

        /// <summary> 
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を 
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            listViewFolders = new ListView();
            columnHeaderKey = new ColumnHeader();
            columnHeaderFolder = new ColumnHeader();
            flowLayoutPanel1 = new FlowLayoutPanel();
            buttonCancel = new Button();
            buttonOK = new Button();
            tableLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(listViewFolders, 0, 0);
            tableLayoutPanel1.Controls.Add(flowLayoutPanel1, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.Size = new Size(437, 243);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // listViewFolders
            // 
            listViewFolders.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listViewFolders.Columns.AddRange(new ColumnHeader[] { columnHeaderKey, columnHeaderFolder });
            listViewFolders.FullRowSelect = true;
            listViewFolders.Location = new Point(3, 3);
            listViewFolders.Name = "listViewFolders";
            listViewFolders.Size = new Size(431, 190);
            listViewFolders.TabIndex = 0;
            listViewFolders.UseCompatibleStateImageBehavior = false;
            listViewFolders.View = View.Details;
            // 
            // columnHeaderKey
            // 
            columnHeaderKey.Text = "キー";
            // 
            // columnHeaderFolder
            // 
            columnHeaderFolder.Text = "フォルダー";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = AnchorStyles.Right;
            flowLayoutPanel1.AutoSize = true;
            flowLayoutPanel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanel1.Controls.Add(buttonCancel);
            flowLayoutPanel1.Controls.Add(buttonOK);
            flowLayoutPanel1.Location = new Point(286, 199);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(148, 41);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // buttonCancel
            // 
            buttonCancel.AutoSize = true;
            buttonCancel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(3, 3);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Padding = new Padding(5);
            buttonCancel.Size = new Size(73, 35);
            buttonCancel.TabIndex = 0;
            buttonCancel.Text = "キャンセル";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonOK
            // 
            buttonOK.AutoSize = true;
            buttonOK.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            buttonOK.DialogResult = DialogResult.OK;
            buttonOK.Location = new Point(82, 3);
            buttonOK.Name = "buttonOK";
            buttonOK.Padding = new Padding(15, 5, 15, 5);
            buttonOK.Size = new Size(63, 35);
            buttonOK.TabIndex = 1;
            buttonOK.Text = "OK";
            buttonOK.UseVisualStyleBackColor = true;
            // 
            // ActivateFolderControl
            // 
            Controls.Add(tableLayoutPanel1);
            Name = "ActivateFolderControl";
            Size = new Size(437, 243);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private ListView listViewFolders;
        private ColumnHeader columnHeaderKey;
        private ColumnHeader columnHeaderFolder;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button buttonCancel;
        private Button buttonOK;
    }
}
