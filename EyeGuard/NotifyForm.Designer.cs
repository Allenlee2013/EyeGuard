namespace EyeGuard
{
	partial class NotifyForm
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
			this.RelaxProgressBar = new System.Windows.Forms.ProgressBar();
			this.TipsLabel = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// RelaxProgressBar
			// 
			this.RelaxProgressBar.Cursor = System.Windows.Forms.Cursors.WaitCursor;
			this.RelaxProgressBar.ForeColor = System.Drawing.SystemColors.ControlLight;
			this.RelaxProgressBar.Location = new System.Drawing.Point(3, 206);
			this.RelaxProgressBar.Name = "RelaxProgressBar";
			this.RelaxProgressBar.Size = new System.Drawing.Size(647, 23);
			this.RelaxProgressBar.TabIndex = 0;
			this.RelaxProgressBar.UseWaitCursor = true;
			// 
			// TipsLabel
			// 
			this.TipsLabel.AutoSize = true;
			this.TipsLabel.BackColor = System.Drawing.SystemColors.ControlDark;
			this.TipsLabel.Font = new System.Drawing.Font("幼圆", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.TipsLabel.ForeColor = System.Drawing.SystemColors.HighlightText;
			this.TipsLabel.Location = new System.Drawing.Point(270, 105);
			this.TipsLabel.Name = "TipsLabel";
			this.TipsLabel.Size = new System.Drawing.Size(161, 98);
			this.TipsLabel.TabIndex = 2;
			this.TipsLabel.Text = "您持续工作一段时间了，\r\n请您,站起来:\r\n\r\n 扭扭脖子弯弯腰, \r\n伸伸胳膊踢踢脚,\r\n闭上眼, 深呼吸,\r\n松松思想清清脑.";
			this.TipsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.TipsLabel.UseMnemonic = false;
			// 
			// NotifyForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.ControlDark;
			this.ClientSize = new System.Drawing.Size(653, 434);
			this.ControlBox = false;
			this.Controls.Add(this.TipsLabel);
			this.Controls.Add(this.RelaxProgressBar);
			this.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "NotifyForm";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.TopMost = true;
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.Load += new System.EventHandler(this.NotifyForm_Load);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.ProgressBar RelaxProgressBar;
		private System.Windows.Forms.Label TipsLabel;
	}
}