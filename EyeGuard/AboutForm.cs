using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EyeGuard
{
	public partial class AboutForm : Form
	{
		private const string brief = "定时提醒休息，保护视力势在必行！";
		private const string version = "v0.4";
		private const string author = "somebody";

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
		}
	}
}
