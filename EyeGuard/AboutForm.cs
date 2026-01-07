﻿using System.Windows.Forms;

namespace EyeGuard
{
	public partial class AboutForm : Form
	{
		private const string brief = "定时提醒休息，保护视力势在必行！";
		private const string version = "v0.9";
		private const string author = "somebody";
		private const string note = "Ctrl+Shift+E 关闭锁屏";

		public AboutForm()
		{
			InitializeComponent();

			SetLabelText();
		}

		private void SetLabelText()
		{
			brief_label.Text += brief;
			version_label.Text += version;
			author_label.Text += author;
			note_label.Text += note;
		}
	}
}
