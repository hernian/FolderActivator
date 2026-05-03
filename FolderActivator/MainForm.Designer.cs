namespace FolderActivator
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            notifyIcon = new NotifyIcon(components);
            contextMenuStrip = new ContextMenuStrip(components);
            aboutToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            exitToolStripMenuItem = new ToolStripMenuItem();
            tableLayoutPanel1 = new TableLayoutPanel();
            listViewFolders = new ToolTipListView();
            columnHeaderKey = new ColumnHeader();
            columnHeaderFolder = new ColumnHeader();
            flowLayoutPanel1 = new FlowLayoutPanel();
            cancelButton = new Button();
            acceptButton = new Button();
            flowLayoutPanel2 = new FlowLayoutPanel();
            openExplorerButton = new Button();
            configToolStripMenuItem = new ToolStripMenuItem();
            contextMenuStrip.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // notifyIcon
            // 
            notifyIcon.ContextMenuStrip = contextMenuStrip;
            notifyIcon.Icon = (Icon)resources.GetObject("notifyIcon.Icon");
            notifyIcon.Text = "FolderActivator";
            notifyIcon.Visible = true;
            // 
            // contextMenuStrip
            // 
            contextMenuStrip.Items.AddRange(new ToolStripItem[] { configToolStripMenuItem, aboutToolStripMenuItem, toolStripSeparator1, exitToolStripMenuItem });
            contextMenuStrip.Name = "contextMenuStrip";
            contextMenuStrip.Size = new Size(181, 98);
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(180, 22);
            aboutToolStripMenuItem.Text = "バージョン情報(&A)...";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(177, 6);
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(180, 22);
            exitToolStripMenuItem.Text = "終了(&X)";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(listViewFolders, 0, 0);
            tableLayoutPanel1.Controls.Add(flowLayoutPanel1, 1, 1);
            tableLayoutPanel1.Controls.Add(flowLayoutPanel2, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.Size = new Size(553, 268);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // listViewFolders
            // 
            listViewFolders.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listViewFolders.Columns.AddRange(new ColumnHeader[] { columnHeaderKey, columnHeaderFolder });
            tableLayoutPanel1.SetColumnSpan(listViewFolders, 2);
            listViewFolders.FullRowSelect = true;
            listViewFolders.Location = new Point(4, 4);
            listViewFolders.Margin = new Padding(4);
            listViewFolders.Name = "listViewFolders";
            listViewFolders.Size = new Size(545, 206);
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
            flowLayoutPanel1.Controls.Add(cancelButton);
            flowLayoutPanel1.Controls.Add(acceptButton);
            flowLayoutPanel1.Location = new Point(356, 218);
            flowLayoutPanel1.Margin = new Padding(4);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(193, 46);
            flowLayoutPanel1.TabIndex = 2;
            // 
            // cancelButton
            // 
            cancelButton.Anchor = AnchorStyles.Left;
            cancelButton.AutoSize = true;
            cancelButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.Location = new Point(4, 4);
            cancelButton.Margin = new Padding(4);
            cancelButton.Name = "cancelButton";
            cancelButton.Padding = new Padding(12, 4, 17, 4);
            cancelButton.Size = new Size(104, 38);
            cancelButton.TabIndex = 0;
            cancelButton.Text = "キャンセル";
            cancelButton.UseVisualStyleBackColor = true;
            // 
            // acceptButton
            // 
            acceptButton.Anchor = AnchorStyles.Left;
            acceptButton.AutoSize = true;
            acceptButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            acceptButton.DialogResult = DialogResult.OK;
            acceptButton.Location = new Point(116, 4);
            acceptButton.Margin = new Padding(4);
            acceptButton.Name = "acceptButton";
            acceptButton.Padding = new Padding(17, 4, 17, 4);
            acceptButton.Size = new Size(73, 38);
            acceptButton.TabIndex = 1;
            acceptButton.Text = "OK";
            acceptButton.UseVisualStyleBackColor = true;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Anchor = AnchorStyles.Left;
            flowLayoutPanel2.AutoSize = true;
            flowLayoutPanel2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanel2.Controls.Add(openExplorerButton);
            flowLayoutPanel2.Location = new Point(4, 218);
            flowLayoutPanel2.Margin = new Padding(4);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(170, 46);
            flowLayoutPanel2.TabIndex = 1;
            // 
            // openExplorerButton
            // 
            openExplorerButton.Anchor = AnchorStyles.Left;
            openExplorerButton.AutoSize = true;
            openExplorerButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            openExplorerButton.Location = new Point(4, 4);
            openExplorerButton.Margin = new Padding(4);
            openExplorerButton.Name = "openExplorerButton";
            openExplorerButton.Padding = new Padding(12, 4, 12, 4);
            openExplorerButton.Size = new Size(162, 38);
            openExplorerButton.TabIndex = 0;
            openExplorerButton.Text = "エクスプローラーを開く";
            openExplorerButton.UseVisualStyleBackColor = true;
            // 
            // configToolStripMenuItem
            // 
            configToolStripMenuItem.Name = "toolStripMenuItem1";
            configToolStripMenuItem.Size = new Size(180, 22);
            configToolStripMenuItem.Text = "設定(&C)...";
            // 
            // MainForm
            // 
            AcceptButton = acceptButton;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = cancelButton;
            ClientSize = new Size(553, 268);
            Controls.Add(tableLayoutPanel1);
            Font = new Font("Yu Gothic UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(569, 307);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FolderActivator";
            contextMenuStrip.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            flowLayoutPanel2.ResumeLayout(false);
            flowLayoutPanel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private NotifyIcon notifyIcon;
        private ContextMenuStrip contextMenuStrip;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem exitToolStripMenuItem;
        private TableLayoutPanel tableLayoutPanel1;
        private ToolTipListView listViewFolders;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button cancelButton;
        private Button acceptButton;
        private ColumnHeader columnHeaderKey;
        private ColumnHeader columnHeaderFolder;
        private FlowLayoutPanel flowLayoutPanel2;
        private Button openExplorerButton;
        private ToolStripMenuItem configToolStripMenuItem;
    }
}
