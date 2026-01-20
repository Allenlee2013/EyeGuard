namespace EyeGuard
{
	partial class SettingForm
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
            this.timeSettingGroupBox = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.resetStatsTimePicker = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.delayRelaxMinutesComboBox = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dailyLimitHoursComboBox = new System.Windows.Forms.ComboBox();
            this.relaxMinutesComboBox = new System.Windows.Forms.ComboBox();
            this.workingMinutesComboBox = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SaveButton = new System.Windows.Forms.Button();
            this.NoopButton = new System.Windows.Forms.Button();
            this.systemSettingGroupBox = new System.Windows.Forms.GroupBox();
            this.forceRelaxCheckBox = new System.Windows.Forms.CheckBox();
            this.StartupCheckBox = new System.Windows.Forms.CheckBox();
            this.timeSettingGroupBox.SuspendLayout();
            this.systemSettingGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // timeSettingGroupBox
            // 
            this.timeSettingGroupBox.Controls.Add(this.label7);
            this.timeSettingGroupBox.Controls.Add(this.resetStatsTimePicker);
            this.timeSettingGroupBox.Controls.Add(this.label6);
            this.timeSettingGroupBox.Controls.Add(this.delayRelaxMinutesComboBox);
            this.timeSettingGroupBox.Controls.Add(this.label5);
            this.timeSettingGroupBox.Controls.Add(this.dailyLimitHoursComboBox);
            this.timeSettingGroupBox.Controls.Add(this.relaxMinutesComboBox);
            this.timeSettingGroupBox.Controls.Add(this.workingMinutesComboBox);
            this.timeSettingGroupBox.Controls.Add(this.label4);
            this.timeSettingGroupBox.Controls.Add(this.label3);
            this.timeSettingGroupBox.Controls.Add(this.label2);
            this.timeSettingGroupBox.Controls.Add(this.label1);
            this.timeSettingGroupBox.Location = new System.Drawing.Point(12, 12);
            this.timeSettingGroupBox.Name = "timeSettingGroupBox";
            this.timeSettingGroupBox.Size = new System.Drawing.Size(346, 106);
            this.timeSettingGroupBox.TabIndex = 0;
            this.timeSettingGroupBox.TabStop = false;
            this.timeSettingGroupBox.Text = "时间设置";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label7.Location = new System.Drawing.Point(7, 78);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(89, 12);
            this.label7.TabIndex = 10;
            this.label7.Text = "每日重置时间为";
            // 
            // resetStatsTimePicker
            // 
            this.resetStatsTimePicker.CustomFormat = "HH:mm";
            this.resetStatsTimePicker.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.resetStatsTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.resetStatsTimePicker.Location = new System.Drawing.Point(96, 75);
            this.resetStatsTimePicker.Name = "resetStatsTimePicker";
            this.resetStatsTimePicker.ShowUpDown = true;
            this.resetStatsTimePicker.Size = new System.Drawing.Size(80, 21);
            this.resetStatsTimePicker.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label6.Location = new System.Drawing.Point(152, 50);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(29, 12);
            this.label6.TabIndex = 9;
            this.label6.Text = "分钟";
            // 
            // delayRelaxMinutesComboBox
            // 
            this.delayRelaxMinutesComboBox.DropDownWidth = 29;
            this.delayRelaxMinutesComboBox.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.delayRelaxMinutesComboBox.FormattingEnabled = true;
            this.delayRelaxMinutesComboBox.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "10",
            "15",
            "20",
            "25",
            "30"});
            this.delayRelaxMinutesComboBox.Location = new System.Drawing.Point(108, 47);
            this.delayRelaxMinutesComboBox.Name = "delayRelaxMinutesComboBox";
            this.delayRelaxMinutesComboBox.Size = new System.Drawing.Size(44, 20);
            this.delayRelaxMinutesComboBox.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(7, 50);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(101, 12);
            this.label5.TabIndex = 7;
            this.label5.Text = "推迟休息，则延后";
            // 
            // dailyLimitHoursComboBox
            // 
            this.dailyLimitHoursComboBox.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dailyLimitHoursComboBox.FormattingEnabled = true;
            this.dailyLimitHoursComboBox.Items.AddRange(new object[] {
            "6",
            "8",
            "12",
            "14",
            "16"});
            this.dailyLimitHoursComboBox.Location = new System.Drawing.Point(265, 18);
            this.dailyLimitHoursComboBox.Name = "dailyLimitHoursComboBox";
            this.dailyLimitHoursComboBox.Size = new System.Drawing.Size(44, 20);
            this.dailyLimitHoursComboBox.TabIndex = 6;
            // 
            // relaxMinutesComboBox
            // 
            this.relaxMinutesComboBox.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.relaxMinutesComboBox.FormattingEnabled = true;
            this.relaxMinutesComboBox.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "15",
            "20",
            "25",
            "30"});
            this.relaxMinutesComboBox.Location = new System.Drawing.Point(150, 18);
            this.relaxMinutesComboBox.Name = "relaxMinutesComboBox";
            this.relaxMinutesComboBox.Size = new System.Drawing.Size(44, 20);
            this.relaxMinutesComboBox.TabIndex = 5;
            // 
            // workingMinutesComboBox
            // 
            this.workingMinutesComboBox.DropDownWidth = 29;
            this.workingMinutesComboBox.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.workingMinutesComboBox.FormattingEnabled = true;
            this.workingMinutesComboBox.Items.AddRange(new object[] {
            "10",
            "20",
            "30",
            "40",
            "50",
            "60",
            "70",
            "80",
            "90",
            "100",
            "110",
            "120"});
            this.workingMinutesComboBox.Location = new System.Drawing.Point(48, 18);
            this.workingMinutesComboBox.Name = "workingMinutesComboBox";
            this.workingMinutesComboBox.Size = new System.Drawing.Size(44, 20);
            this.workingMinutesComboBox.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(310, 21);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(29, 12);
            this.label4.TabIndex = 3;
            this.label4.Text = "小时";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.Location = new System.Drawing.Point(195, 21);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 12);
            this.label3.TabIndex = 2;
            this.label3.Text = "分钟,每天限";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(92, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 12);
            this.label2.TabIndex = 1;
            this.label2.Text = "分钟,休息";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(7, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "每工作";
            // 
            // SaveButton
            // 
            this.SaveButton.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.SaveButton.Location = new System.Drawing.Point(203, 183);
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.Size = new System.Drawing.Size(75, 23);
            this.SaveButton.TabIndex = 2;
            this.SaveButton.Text = "保存";
            this.SaveButton.UseVisualStyleBackColor = true;
            this.SaveButton.Click += new System.EventHandler(this.SaveButton_Click);
            // 
            // NoopButton
            // 
            this.NoopButton.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.NoopButton.Location = new System.Drawing.Point(283, 183);
            this.NoopButton.Name = "NoopButton";
            this.NoopButton.Size = new System.Drawing.Size(75, 23);
            this.NoopButton.TabIndex = 3;
            this.NoopButton.Text = "取消";
            this.NoopButton.UseVisualStyleBackColor = true;
            this.NoopButton.Click += new System.EventHandler(this.NoopButton_Click);
            // 
            // systemSettingGroupBox
            // 
            this.systemSettingGroupBox.Controls.Add(this.forceRelaxCheckBox);
            this.systemSettingGroupBox.Controls.Add(this.StartupCheckBox);
            this.systemSettingGroupBox.Location = new System.Drawing.Point(12, 126);
            this.systemSettingGroupBox.Name = "systemSettingGroupBox";
            this.systemSettingGroupBox.Size = new System.Drawing.Size(346, 48);
            this.systemSettingGroupBox.TabIndex = 1;
            this.systemSettingGroupBox.TabStop = false;
            this.systemSettingGroupBox.Text = "系统设置";
            // 
            // forceRelaxCheckBox
            // 
            this.forceRelaxCheckBox.AutoSize = true;
            this.forceRelaxCheckBox.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.forceRelaxCheckBox.Location = new System.Drawing.Point(125, 21);
            this.forceRelaxCheckBox.Name = "forceRelaxCheckBox";
            this.forceRelaxCheckBox.Size = new System.Drawing.Size(108, 16);
            this.forceRelaxCheckBox.TabIndex = 2;
            this.forceRelaxCheckBox.Text = "强制进入休息？";
            this.forceRelaxCheckBox.UseVisualStyleBackColor = true;
            this.forceRelaxCheckBox.CheckedChanged += new System.EventHandler(this.ForceRelaxCheckBox_CheckedChanged);
            // 
            // StartupCheckBox
            // 
            this.StartupCheckBox.AutoSize = true;
            this.StartupCheckBox.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.StartupCheckBox.Location = new System.Drawing.Point(10, 21);
            this.StartupCheckBox.Name = "StartupCheckBox";
            this.StartupCheckBox.Size = new System.Drawing.Size(108, 16);
            this.StartupCheckBox.TabIndex = 1;
            this.StartupCheckBox.Text = "随系统自启动？";
            this.StartupCheckBox.UseVisualStyleBackColor = true;
            this.StartupCheckBox.CheckedChanged += new System.EventHandler(this.StartupCheckBox_CheckedChanged);
            // 
            // SettingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(371, 214);
            this.Controls.Add(this.systemSettingGroupBox);
            this.Controls.Add(this.NoopButton);
            this.Controls.Add(this.SaveButton);
            this.Controls.Add(this.timeSettingGroupBox);
            this.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = global::EyeGuard.Properties.Resources.EyeGuard_normal;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "EyeGuard设置";
            this.Load += new System.EventHandler(this.SettingForm_Load);
            this.timeSettingGroupBox.ResumeLayout(false);
            this.timeSettingGroupBox.PerformLayout();
            this.systemSettingGroupBox.ResumeLayout(false);
            this.systemSettingGroupBox.PerformLayout();
            this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.GroupBox timeSettingGroupBox;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.ComboBox workingMinutesComboBox;
		private System.Windows.Forms.ComboBox relaxMinutesComboBox;
		private System.Windows.Forms.ComboBox dailyLimitHoursComboBox;
		private System.Windows.Forms.Button SaveButton;
		private System.Windows.Forms.Button NoopButton;
		private System.Windows.Forms.GroupBox systemSettingGroupBox;
		private System.Windows.Forms.CheckBox StartupCheckBox;
		private System.Windows.Forms.ComboBox delayRelaxMinutesComboBox;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.CheckBox forceRelaxCheckBox;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.DateTimePicker resetStatsTimePicker;
	}
}