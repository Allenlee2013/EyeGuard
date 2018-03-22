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
			this.SuspendLayout();
			// 
			// RelaxProgressBar
			// 
			this.RelaxProgressBar.Cursor = System.Windows.Forms.Cursors.Default;
			this.RelaxProgressBar.ForeColor = System.Drawing.SystemColors.ControlLight;
			this.RelaxProgressBar.Location = new System.Drawing.Point(12, 206);
			this.RelaxProgressBar.Name = "RelaxProgressBar";
			this.RelaxProgressBar.Size = new System.Drawing.Size(647, 23);
			this.RelaxProgressBar.TabIndex = 0;
			this.RelaxProgressBar.UseWaitCursor = true;
			// 
			// NotifyForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.ControlDark;
			this.ClientSize = new System.Drawing.Size(657, 438);
			this.ControlBox = false;
			this.Controls.Add(this.RelaxProgressBar);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Name = "NotifyForm";
			this.Opacity = 0.6D;
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.TopMost = true;
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.Load += new System.EventHandler(this.NotifyForm_Load);
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.ProgressBar RelaxProgressBar;
	}
}