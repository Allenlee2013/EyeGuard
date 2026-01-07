﻿namespace EyeGuard
{
	partial class AboutForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutForm));
			this.brief_label = new System.Windows.Forms.Label();
			this.version_label = new System.Windows.Forms.Label();
			this.author_label = new System.Windows.Forms.Label();
			this.note_label = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// brief_label
			// 
			this.brief_label.AutoSize = true;
			this.brief_label.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.brief_label.Location = new System.Drawing.Point(14, 9);
			this.brief_label.Name = "brief_label";
			this.brief_label.Size = new System.Drawing.Size(41, 12);
			this.brief_label.TabIndex = 0;
			this.brief_label.Text = "简介：";
			// 
			// version_label
			// 
			this.version_label.AutoSize = true;
			this.version_label.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.version_label.Location = new System.Drawing.Point(14, 33);
			this.version_label.Name = "version_label";
			this.version_label.Size = new System.Drawing.Size(41, 12);
			this.version_label.TabIndex = 1;
			this.version_label.Text = "版本：";
			// 
			// author_label
			// 
			this.author_label.AutoSize = true;
			this.author_label.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.author_label.Location = new System.Drawing.Point(14, 55);
			this.author_label.Name = "author_label";
			this.author_label.Size = new System.Drawing.Size(41, 12);
			this.author_label.TabIndex = 2;
			this.author_label.Text = "作者：";
			// 
			// note_label
			// 
			this.note_label.AutoSize = true;
			this.note_label.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.note_label.Location = new System.Drawing.Point(14, 77);
			this.note_label.Name = "note_label";
			this.note_label.Size = new System.Drawing.Size(41, 12);
			this.note_label.TabIndex = 3;
			this.note_label.Text = "备注：";
			// 
			// AboutForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(293, 105);
			this.Controls.Add(this.note_label);
			this.Controls.Add(this.author_label);
			this.Controls.Add(this.version_label);
			this.Controls.Add(this.brief_label);
			this.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "AboutForm";
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "关于EyeGuard";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label brief_label;
		private System.Windows.Forms.Label version_label;
		private System.Windows.Forms.Label author_label;
		private System.Windows.Forms.Label note_label;
	}
}