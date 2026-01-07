namespace EyeGuard
{
    partial class ReminderNotifyForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.mainLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.buttonPanel = new System.Windows.Forms.Panel();
            this.laterButton = new System.Windows.Forms.Button();
            this.completeButton = new System.Windows.Forms.Button();
            this.laterMinutesComboBox = new System.Windows.Forms.ComboBox();
            this.minuteLabel = new System.Windows.Forms.Label();
            this.messageLabel = new System.Windows.Forms.Label();
            this.mainLayoutPanel.SuspendLayout();
            this.buttonPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainLayoutPanel
            // 
            this.mainLayoutPanel.ColumnCount = 1;
            this.mainLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayoutPanel.Controls.Add(this.buttonPanel, 0, 1);
            this.mainLayoutPanel.Controls.Add(this.messageLabel, 0, 0);
            this.mainLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayoutPanel.Location = new System.Drawing.Point(0, 0);
            this.mainLayoutPanel.Name = "mainLayoutPanel";
            this.mainLayoutPanel.RowCount = 2;
            this.mainLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 75F));
            this.mainLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.mainLayoutPanel.Size = new System.Drawing.Size(400, 300);
            this.mainLayoutPanel.TabIndex = 0;
            // 
            // buttonPanel
            // 
            this.buttonPanel.Controls.Add(this.minuteLabel);
            this.buttonPanel.Controls.Add(this.laterMinutesComboBox);
            this.buttonPanel.Controls.Add(this.laterButton);
            this.buttonPanel.Controls.Add(this.completeButton);
            this.buttonPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonPanel.Location = new System.Drawing.Point(3, 300);
            this.buttonPanel.Name = "buttonPanel";
            this.buttonPanel.Size = new System.Drawing.Size(394, 14);
            this.buttonPanel.TabIndex = 2;
            // 
            // laterButton
            // 
            this.laterButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.laterButton.Font = new System.Drawing.Font("幼圆", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.laterButton.Location = new System.Drawing.Point(210, 29);
            this.laterButton.Name = "laterButton";
            this.laterButton.Size = new System.Drawing.Size(100, 33);
            this.laterButton.TabIndex = 2;
            this.laterButton.Text = "再提醒";
            this.laterButton.UseVisualStyleBackColor = true;
            this.laterButton.Click += new System.EventHandler(this.laterButton_Click);
            // 
            // completeButton
            // 
            this.completeButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.completeButton.Font = new System.Drawing.Font("幼圆", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.completeButton.Location = new System.Drawing.Point(84, 29);
            this.completeButton.Name = "completeButton";
            this.completeButton.Size = new System.Drawing.Size(100, 33);
            this.completeButton.TabIndex = 0;
            this.completeButton.Text = "已知悉";
            this.completeButton.UseVisualStyleBackColor = true;
            this.completeButton.Click += new System.EventHandler(this.completeButton_Click);
            // 
            // laterMinutesComboBox
            // 
            this.laterMinutesComboBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.laterMinutesComboBox.FormattingEnabled = true;
            this.laterMinutesComboBox.Items.AddRange(new object[] {
            "5",
            "10",
            "15",
            "20",
            "30",
            "60"});
            this.laterMinutesComboBox.Location = new System.Drawing.Point(214, 9);
            this.laterMinutesComboBox.Name = "laterMinutesComboBox";
            this.laterMinutesComboBox.Size = new System.Drawing.Size(50, 20);
            this.laterMinutesComboBox.TabIndex = 1;
            this.laterMinutesComboBox.Text = "10";
            // 
            // minuteLabel
            // 
            this.minuteLabel.AutoSize = true;
            this.minuteLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.minuteLabel.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.minuteLabel.Location = new System.Drawing.Point(267, 12);
            this.minuteLabel.Name = "minuteLabel";
            this.minuteLabel.Text = "分钟后";
            this.minuteLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // messageLabel
            // 
            this.messageLabel.AutoSize = true;
            this.messageLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.messageLabel.Font = new System.Drawing.Font("幼圆", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.messageLabel.Location = new System.Drawing.Point(3, 0);
            this.messageLabel.Name = "messageLabel";
            this.messageLabel.Size = new System.Drawing.Size(394, 196);
            this.messageLabel.TabIndex = 0;
            this.messageLabel.Text = "提醒内容";
            this.messageLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ReminderNotifyForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 300);
            this.Controls.Add(this.mainLayoutPanel);
            this.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Icon = global::EyeGuard.Properties.Resources.EyeGuard_normal;
            this.Name = "ReminderNotifyForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "提醒";
            this.Load += new System.EventHandler(this.ReminderNotifyForm_Load);
            this.mainLayoutPanel.ResumeLayout(false);
            this.mainLayoutPanel.PerformLayout();
            this.buttonPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TableLayoutPanel mainLayoutPanel;
        private System.Windows.Forms.Label messageLabel;
        private System.Windows.Forms.Label minuteLabel;
        private System.Windows.Forms.ComboBox laterMinutesComboBox;
        private System.Windows.Forms.Panel buttonPanel;
        private System.Windows.Forms.Button laterButton;
        private System.Windows.Forms.Button completeButton;
    }
}
