namespace EyeGuard
{
    partial class MainForm
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
		this.components = new System.ComponentModel.Container();
		this.ReminderButton = new System.Windows.Forms.Button();
		this.RelaxButton = new System.Windows.Forms.Button();
		this.PauseResumeButton = new System.Windows.Forms.Button();
		this.SettingButton = new System.Windows.Forms.Button();
			this.AboutButton = new System.Windows.Forms.Button();
			this.ResetStatsButton = new System.Windows.Forms.Button();
			this.EyeGuardIcon = new System.Windows.Forms.NotifyIcon(this.components);
			this.lblWorkTime = new System.Windows.Forms.Label();
			this.lblRelaxTime = new System.Windows.Forms.Label();
			this.IconContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.MenuItem_Hide = new System.Windows.Forms.ToolStripMenuItem();
			this.MenuItem_Show = new System.Windows.Forms.ToolStripMenuItem();
			this.MenuItem_Reminder = new System.Windows.Forms.ToolStripMenuItem();
			this.MenuItem_Relax = new System.Windows.Forms.ToolStripMenuItem();
			this.MenuItem_Toggle = new System.Windows.Forms.ToolStripMenuItem();
			this.MenuItem_Quit = new System.Windows.Forms.ToolStripMenuItem();
			this.IconContextMenuStrip.SuspendLayout();
			this.SuspendLayout();
			// 
			// ReminderButton
			// 
			this.ReminderButton.BackColor = System.Drawing.Color.Transparent;
			this.ReminderButton.FlatAppearance.BorderSize = 0;
			this.ReminderButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.ReminderButton.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.ReminderButton.Location = new System.Drawing.Point(676, 12);
			this.ReminderButton.Name = "ReminderButton";
			this.ReminderButton.Size = new System.Drawing.Size(37, 23);
			this.ReminderButton.TabIndex = 0;
			this.ReminderButton.Text = "提醒";
			this.ReminderButton.UseVisualStyleBackColor = false;
			this.ReminderButton.Click += new System.EventHandler(this.ReminderButton_Click);
			// 
			// RelaxButton
			// 
			this.RelaxButton.BackColor = System.Drawing.Color.Transparent;
			this.RelaxButton.FlatAppearance.BorderSize = 0;
			this.RelaxButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.RelaxButton.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.RelaxButton.Location = new System.Drawing.Point(676, 41);
			this.RelaxButton.Name = "RelaxButton";
			this.RelaxButton.Size = new System.Drawing.Size(37, 23);
			this.RelaxButton.TabIndex = 1;
			this.RelaxButton.Text = "休息";
			this.RelaxButton.UseVisualStyleBackColor = false;
			this.RelaxButton.Click += new System.EventHandler(this.RelaxButton_Click);
			// 
			// PauseResumeButton
			//
			this.PauseResumeButton.BackColor = System.Drawing.Color.Transparent;
			this.PauseResumeButton.FlatAppearance.BorderSize = 0;
			this.PauseResumeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.PauseResumeButton.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.PauseResumeButton.Location = new System.Drawing.Point(676, 70);
			this.PauseResumeButton.Name = "PauseResumeButton";
			this.PauseResumeButton.Size = new System.Drawing.Size(37, 23);
			this.PauseResumeButton.TabIndex = 2;
			this.PauseResumeButton.Text = "暂停";
			this.PauseResumeButton.UseVisualStyleBackColor = false;
			this.PauseResumeButton.Click += new System.EventHandler(this.PauseResumeButton_Click);
			//
			// ResetStatsButton
			//
			this.ResetStatsButton.BackColor = System.Drawing.Color.Transparent;
			this.ResetStatsButton.FlatAppearance.BorderSize = 0;
			this.ResetStatsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.ResetStatsButton.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.ResetStatsButton.Location = new System.Drawing.Point(676, 99);
			this.ResetStatsButton.Name = "ResetStatsButton";
			this.ResetStatsButton.Size = new System.Drawing.Size(37, 23);
			this.ResetStatsButton.TabIndex = 3;
			this.ResetStatsButton.Text = "重置";
			this.ResetStatsButton.UseVisualStyleBackColor = false;
			this.ResetStatsButton.Click += new System.EventHandler(this.ResetStatsButton_Click);
			// 
			// SettingButton
			// 
			this.SettingButton.BackColor = System.Drawing.Color.Transparent;
			this.SettingButton.FlatAppearance.BorderSize = 0;
			this.SettingButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.SettingButton.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.SettingButton.Location = new System.Drawing.Point(676, 128);
			this.SettingButton.Name = "SettingButton";
			this.SettingButton.Size = new System.Drawing.Size(37, 23);
			this.SettingButton.TabIndex = 4;
			this.SettingButton.Text = "设置";
			this.SettingButton.UseVisualStyleBackColor = false;
			this.SettingButton.Click += new System.EventHandler(this.SettingButton_Click);
			// 
			// AboutButton
			// 
			this.AboutButton.BackColor = System.Drawing.Color.Transparent;
			this.AboutButton.FlatAppearance.BorderSize = 0;
			this.AboutButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.AboutButton.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.AboutButton.Location = new System.Drawing.Point(676, 157);
			this.AboutButton.Name = "AboutButton";
			this.AboutButton.Size = new System.Drawing.Size(37, 23);
			this.AboutButton.TabIndex = 5;
			this.AboutButton.Text = "关于";
			this.AboutButton.UseVisualStyleBackColor = false;
			this.AboutButton.Click += new System.EventHandler(this.AboutButton_Click);
			// 
			// EyeGuardIcon
			// 
			this.EyeGuardIcon.ContextMenuStrip = this.IconContextMenuStrip;
			this.EyeGuardIcon.Icon = global::EyeGuard.Properties.Resources.EyeGuard_normal;
			this.EyeGuardIcon.Text = "EyeGuard";
			this.EyeGuardIcon.Visible = true;
			this.EyeGuardIcon.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.EyeGuardIcon_MouseDoubleClick);
			// 
			// lblWorkTime
			// 
			this.lblWorkTime.AutoSize = true;
			this.lblWorkTime.BackColor = System.Drawing.Color.Transparent;
			this.lblWorkTime.Font = new System.Drawing.Font("幼圆", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.lblWorkTime.ForeColor = System.Drawing.Color.DimGray;
			this.lblWorkTime.Location = new System.Drawing.Point(12, 15);
			this.lblWorkTime.Name = "lblWorkTime";
			this.lblWorkTime.Size = new System.Drawing.Size(0, 14);
			this.lblWorkTime.TabIndex = 4;
			// 
			// lblRelaxTime
			// 
			this.lblRelaxTime.AutoSize = true;
			this.lblRelaxTime.BackColor = System.Drawing.Color.Transparent;
			this.lblRelaxTime.Font = new System.Drawing.Font("幼圆", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.lblRelaxTime.ForeColor = System.Drawing.Color.ForestGreen;
			this.lblRelaxTime.Location = new System.Drawing.Point(12, 44);
			this.lblRelaxTime.Name = "lblRelaxTime";
			this.lblRelaxTime.Size = new System.Drawing.Size(0, 14);
			this.lblRelaxTime.TabIndex = 5;
			// 
			// IconContextMenuStrip
			// 
			this.IconContextMenuStrip.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.IconContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuItem_Hide,
            this.MenuItem_Show,
            this.MenuItem_Reminder,
            this.MenuItem_Relax,
            this.MenuItem_Toggle,
            this.MenuItem_Quit});
			this.IconContextMenuStrip.Name = "IconContextMenuStrip";
			this.IconContextMenuStrip.Size = new System.Drawing.Size(95, 136);
			// 
			// MenuItem_Hide
			// 
			this.MenuItem_Hide.Name = "MenuItem_Hide";
			this.MenuItem_Hide.Size = new System.Drawing.Size(94, 22);
			this.MenuItem_Hide.Text = "隐藏";
			this.MenuItem_Hide.Click += new System.EventHandler(this.MenuItem_Hide_Click);
			// 
			// MenuItem_Show
			// 
			this.MenuItem_Show.Name = "MenuItem_Show";
			this.MenuItem_Show.Size = new System.Drawing.Size(94, 22);
			this.MenuItem_Show.Text = "显示";
			this.MenuItem_Show.Click += new System.EventHandler(this.MenuItem_Show_Click);
			// 
			// MenuItem_Reminder
			// 
			this.MenuItem_Reminder.Name = "MenuItem_Reminder";
			this.MenuItem_Reminder.Size = new System.Drawing.Size(94, 22);
			this.MenuItem_Reminder.Text = "提醒";
			this.MenuItem_Reminder.Click += new System.EventHandler(this.MenuItem_Reminder_Click);
			// 
			// MenuItem_Relax
			// 
			this.MenuItem_Relax.Name = "MenuItem_Relax";
			this.MenuItem_Relax.Size = new System.Drawing.Size(94, 22);
			this.MenuItem_Relax.Text = "休息";
			this.MenuItem_Relax.Click += new System.EventHandler(this.MenuItem_Relax_Click);
			// 
			// MenuItem_Toggle
			// 
			this.MenuItem_Toggle.Name = "MenuItem_Toggle";
			this.MenuItem_Toggle.Size = new System.Drawing.Size(94, 22);
			this.MenuItem_Toggle.Text = "切换";
			this.MenuItem_Toggle.Click += new System.EventHandler(this.MenuItem_Toggle_Click);
			// 
			// MenuItem_Quit
			// 
			this.MenuItem_Quit.Name = "MenuItem_Quit";
			this.MenuItem_Quit.Size = new System.Drawing.Size(94, 22);
			this.MenuItem_Quit.Text = "退出";
			this.MenuItem_Quit.Click += new System.EventHandler(this.MenuItem_Quit_Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackgroundImage = global::EyeGuard.Properties.Resources.go_ahead;
			this.ClientSize = new System.Drawing.Size(725, 900);
			this.Controls.Add(this.ResetStatsButton);
			this.Controls.Add(this.AboutButton);
			this.Controls.Add(this.SettingButton);
			this.Controls.Add(this.PauseResumeButton);
			this.Controls.Add(this.RelaxButton);
			this.Controls.Add(this.ReminderButton);
			this.Controls.Add(this.lblRelaxTime);
			this.Controls.Add(this.lblWorkTime);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Icon = global::EyeGuard.Properties.Resources.EyeGuard_normal;
			this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "MainForm";
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "EyeGuard！路还很长，歇会儿，再出发~";
			this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
			this.Load += new System.EventHandler(this.MainForm_Load);
			this.IconContextMenuStrip.ResumeLayout(false);
			this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button SettingButton;
        private System.Windows.Forms.Button RelaxButton;
        private System.Windows.Forms.Button PauseResumeButton;
        private System.Windows.Forms.Button AboutButton;
        private System.Windows.Forms.Button ResetStatsButton;
        private System.Windows.Forms.Button ReminderButton;
		private System.Windows.Forms.NotifyIcon EyeGuardIcon;
		private System.Windows.Forms.ContextMenuStrip IconContextMenuStrip;
		private System.Windows.Forms.ToolStripMenuItem MenuItem_Hide;
		private System.Windows.Forms.ToolStripMenuItem MenuItem_Show;
		private System.Windows.Forms.ToolStripMenuItem MenuItem_Reminder;
		private System.Windows.Forms.ToolStripMenuItem MenuItem_Quit;
		private System.Windows.Forms.ToolStripMenuItem MenuItem_Relax;
		private System.Windows.Forms.ToolStripMenuItem MenuItem_Toggle;
		private System.Windows.Forms.Label lblWorkTime;
		private System.Windows.Forms.Label lblRelaxTime;
	}
}
