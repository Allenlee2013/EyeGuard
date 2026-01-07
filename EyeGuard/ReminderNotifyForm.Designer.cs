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
            this.messageLabel = new System.Windows.Forms.Label();
            this.timeLabel = new System.Windows.Forms.Label();
            this.buttonPanel = new System.Windows.Forms.Panel();
            this.laterButton = new System.Windows.Forms.Button();
            this.completeButton = new System.Windows.Forms.Button();
            this.mainLayoutPanel.SuspendLayout();
            this.buttonPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // mainLayoutPanel
            //
            this.mainLayoutPanel.ColumnCount = 1;
            this.mainLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayoutPanel.Controls.Add(this.buttonPanel, 0, 1);
            this.mainLayoutPanel.Controls.Add(this.timeLabel, 0, 0);
            this.mainLayoutPanel.Controls.Add(this.messageLabel, 0, 0);
            this.mainLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayoutPanel.Location = new System.Drawing.Point(0, 0);
            this.mainLayoutPanel.Name = "mainLayoutPanel";
            this.mainLayoutPanel.RowCount = 2;
            this.mainLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.mainLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.mainLayoutPanel.Size = new System.Drawing.Size(400, 300);
            this.mainLayoutPanel.TabIndex = 0;
            //
            // messageLabel
            //
            this.messageLabel.AutoSize = true;
            this.messageLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.messageLabel.Font = new System.Drawing.Font("幼圆", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.messageLabel.Location = new System.Drawing.Point(3, 3);
            this.messageLabel.Name = "messageLabel";
            this.messageLabel.Size = new System.Drawing.Size(394, 204);
            this.messageLabel.TabIndex = 0;
            this.messageLabel.Text = "提醒内容";
            this.messageLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // timeLabel
            //
            this.timeLabel.AutoSize = true;
            this.timeLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.timeLabel.Font = new System.Drawing.Font("幼圆", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.timeLabel.Location = new System.Drawing.Point(3, 184);
            this.timeLabel.Name = "timeLabel";
            this.timeLabel.Size = new System.Drawing.Size(394, 23);
            this.timeLabel.TabIndex = 1;
            this.timeLabel.Text = "提醒时间";
            this.timeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // buttonPanel
            //
            this.buttonPanel.Controls.Add(this.laterButton);
            this.buttonPanel.Controls.Add(this.completeButton);
            this.buttonPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonPanel.Location = new System.Drawing.Point(3, 210);
            this.buttonPanel.Name = "buttonPanel";
            this.buttonPanel.Size = new System.Drawing.Size(394, 87);
            this.buttonPanel.TabIndex = 2;
            //
            // laterButton
            //
            this.laterButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.laterButton.Font = new System.Drawing.Font("幼圆", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.laterButton.Location = new System.Drawing.Point(210, 27);
            this.laterButton.Name = "laterButton";
            this.laterButton.Size = new System.Drawing.Size(100, 33);
            this.laterButton.TabIndex = 1;
            this.laterButton.Text = "稍后提醒";
            this.laterButton.UseVisualStyleBackColor = true;
            this.laterButton.Click += new System.EventHandler(this.laterButton_Click);
            //
            // completeButton
            //
            this.completeButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.completeButton.Font = new System.Drawing.Font("幼圆", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.completeButton.Location = new System.Drawing.Point(84, 27);
            this.completeButton.Name = "completeButton";
            this.completeButton.Size = new System.Drawing.Size(100, 33);
            this.completeButton.TabIndex = 0;
            this.completeButton.Text = "已知悉";
            this.completeButton.UseVisualStyleBackColor = true;
            this.completeButton.Click += new System.EventHandler(this.completeButton_Click);
            //
            // ReminderNotifyForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 300);
            this.Controls.Add(this.mainLayoutPanel);
            this.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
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
        private System.Windows.Forms.Label timeLabel;
        private System.Windows.Forms.Panel buttonPanel;
        private System.Windows.Forms.Button laterButton;
        private System.Windows.Forms.Button completeButton;
    }
}
