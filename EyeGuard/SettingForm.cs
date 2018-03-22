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
	public partial class SettingForm : Form
	{
		private MainForm mainForm;

		public SettingForm(MainForm mainForm)
		{
			InitializeComponent();

			this.mainForm = mainForm;
		}

		private void SettingForm_Load(object sender, EventArgs e)
		{
			workingTimeComboBox.Text = Properties.Settings.Default.workingTime.ToString();
			relaxTimeComboBox.Text = Properties.Settings.Default.relaxTime.ToString();
			dailyLimitTimeComboBox.Text = Properties.Settings.Default.dailyLimitTime.ToString();
		}

		private void SaveButton_Click(object sender, EventArgs e)
		{
			var workingTime = Convert.ToInt32(workingTimeComboBox.Text);
			var relaxTime = Convert.ToInt32(relaxTimeComboBox.Text);
			var dailyLimitTime = Convert.ToInt32(dailyLimitTimeComboBox.Text);

			Properties.Settings.Default.workingTime = workingTime;
			Properties.Settings.Default.relaxTime = relaxTime;
			Properties.Settings.Default.dailyLimitTime = dailyLimitTime;
			Properties.Settings.Default.Save();

			mainForm.ReloadSetting();

			this.Close();
		}

		private void NoopButton_Click(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
