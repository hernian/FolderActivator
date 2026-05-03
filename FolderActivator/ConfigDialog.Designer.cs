namespace FolderActivator
{
    partial class ConfigDialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConfigDialog));
            tableLayoutPanel1 = new TableLayoutPanel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            label1 = new Label();
            altCheckBox = new CheckBox();
            ctrlCheckBox = new CheckBox();
            shiftCheckBox = new CheckBox();
            winCheckBox = new CheckBox();
            flowLayoutPanel2 = new FlowLayoutPanel();
            label2 = new Label();
            keyListBox = new ListBox();
            flowLayoutPanel3 = new FlowLayoutPanel();
            acceptButton = new Button();
            cancelButton = new Button();
            tableLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            flowLayoutPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.AutoSize = true;
            tableLayoutPanel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Controls.Add(flowLayoutPanel1, 0, 0);
            tableLayoutPanel1.Controls.Add(flowLayoutPanel2, 1, 0);
            tableLayoutPanel1.Controls.Add(flowLayoutPanel3, 2, 0);
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(417, 251);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoSize = true;
            flowLayoutPanel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanel1.Controls.Add(label1);
            flowLayoutPanel1.Controls.Add(altCheckBox);
            flowLayoutPanel1.Controls.Add(ctrlCheckBox);
            flowLayoutPanel1.Controls.Add(shiftCheckBox);
            flowLayoutPanel1.Controls.Add(winCheckBox);
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(3, 3);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(20, 20, 10, 20);
            flowLayoutPanel1.Size = new Size(101, 179);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 20);
            label1.Name = "label1";
            label1.Size = new Size(65, 15);
            label1.TabIndex = 0;
            label1.Text = "モディファイア";
            // 
            // altCheckBox
            // 
            altCheckBox.AutoSize = true;
            altCheckBox.Location = new Point(23, 38);
            altCheckBox.Name = "altCheckBox";
            altCheckBox.Padding = new Padding(0, 3, 0, 3);
            altCheckBox.Size = new Size(41, 25);
            altCheckBox.TabIndex = 1;
            altCheckBox.Text = "Alt";
            altCheckBox.UseVisualStyleBackColor = true;
            // 
            // ctrlCheckBox
            // 
            ctrlCheckBox.AutoSize = true;
            ctrlCheckBox.Location = new Point(23, 69);
            ctrlCheckBox.Name = "ctrlCheckBox";
            ctrlCheckBox.Padding = new Padding(0, 3, 0, 3);
            ctrlCheckBox.Size = new Size(65, 25);
            ctrlCheckBox.TabIndex = 2;
            ctrlCheckBox.Text = "Control";
            ctrlCheckBox.UseVisualStyleBackColor = true;
            // 
            // shiftCheckBox
            // 
            shiftCheckBox.AutoSize = true;
            shiftCheckBox.Location = new Point(23, 100);
            shiftCheckBox.Name = "shiftCheckBox";
            shiftCheckBox.Padding = new Padding(0, 3, 0, 3);
            shiftCheckBox.Size = new Size(50, 25);
            shiftCheckBox.TabIndex = 3;
            shiftCheckBox.Text = "Shift";
            shiftCheckBox.UseVisualStyleBackColor = true;
            // 
            // winCheckBox
            // 
            winCheckBox.AutoSize = true;
            winCheckBox.Location = new Point(23, 131);
            winCheckBox.Name = "winCheckBox";
            winCheckBox.Padding = new Padding(0, 3, 0, 3);
            winCheckBox.Size = new Size(47, 25);
            winCheckBox.TabIndex = 4;
            winCheckBox.Text = "Win";
            winCheckBox.UseVisualStyleBackColor = true;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.AutoSize = true;
            flowLayoutPanel2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanel2.Controls.Add(label2);
            flowLayoutPanel2.Controls.Add(keyListBox);
            flowLayoutPanel2.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel2.Location = new Point(110, 3);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Padding = new Padding(10, 20, 10, 20);
            flowLayoutPanel2.Size = new Size(189, 245);
            flowLayoutPanel2.TabIndex = 1;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Location = new Point(13, 20);
            label2.Name = "label2";
            label2.Size = new Size(24, 15);
            label2.TabIndex = 0;
            label2.Text = "キー";
            // 
            // keyListBox
            // 
            keyListBox.Anchor = AnchorStyles.Left;
            keyListBox.FormattingEnabled = true;
            keyListBox.Location = new Point(13, 38);
            keyListBox.Name = "keyListBox";
            keyListBox.Size = new Size(163, 184);
            keyListBox.TabIndex = 1;
            // 
            // flowLayoutPanel3
            // 
            flowLayoutPanel3.AutoSize = true;
            flowLayoutPanel3.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanel3.Controls.Add(acceptButton);
            flowLayoutPanel3.Controls.Add(cancelButton);
            flowLayoutPanel3.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel3.Location = new Point(305, 3);
            flowLayoutPanel3.Name = "flowLayoutPanel3";
            flowLayoutPanel3.Padding = new Padding(10, 50, 20, 10);
            flowLayoutPanel3.Size = new Size(109, 142);
            flowLayoutPanel3.TabIndex = 2;
            // 
            // acceptButton
            // 
            acceptButton.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            acceptButton.AutoSize = true;
            acceptButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            acceptButton.DialogResult = DialogResult.OK;
            acceptButton.Location = new Point(13, 53);
            acceptButton.Name = "acceptButton";
            acceptButton.Padding = new Padding(5);
            acceptButton.Size = new Size(73, 35);
            acceptButton.TabIndex = 0;
            acceptButton.Text = "OK";
            acceptButton.UseVisualStyleBackColor = true;
            // 
            // cancelButton
            // 
            cancelButton.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cancelButton.AutoSize = true;
            cancelButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.Location = new Point(13, 94);
            cancelButton.Name = "cancelButton";
            cancelButton.Padding = new Padding(5);
            cancelButton.Size = new Size(73, 35);
            cancelButton.TabIndex = 0;
            cancelButton.Text = "キャンセル";
            cancelButton.UseVisualStyleBackColor = true;
            // 
            // ConfigDialog
            // 
            AcceptButton = acceptButton;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = cancelButton;
            ClientSize = new Size(421, 253);
            Controls.Add(tableLayoutPanel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ConfigDialog";
            Text = "FolderActivatorの設定";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            flowLayoutPanel2.ResumeLayout(false);
            flowLayoutPanel2.PerformLayout();
            flowLayoutPanel3.ResumeLayout(false);
            flowLayoutPanel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label label1;
        private CheckBox altCheckBox;
        private CheckBox ctrlCheckBox;
        private CheckBox shiftCheckBox;
        private CheckBox winCheckBox;
        private FlowLayoutPanel flowLayoutPanel2;
        private Label label2;
        private ListBox keyListBox;
        private FlowLayoutPanel flowLayoutPanel3;
        private Button acceptButton;
        private Button cancelButton;
    }
}