using System;
using System.IO;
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
		private string exeName = "";

		public SettingForm()
		{
			InitializeComponent();
		}

		private void SettingForm_Load(object sender, EventArgs e)
		{
			workingTimeComboBox.Text = Properties.Settings.Default.workingTime.ToString();
			relaxTimeComboBox.Text = Properties.Settings.Default.relaxTime.ToString();
			dailyLimitTimeComboBox.Text = Properties.Settings.Default.dailyLimitTime.ToString();
			delayRelaxTimeComboBox.Text = Properties.Settings.Default.delayRelaxTime.ToString();

			exeName = Path.GetFileName(Application.ExecutablePath);

			StartupCheckBox.Checked = IsSetStartUp();
		}

		private void SaveButton_Click(object sender, EventArgs e)
		{
			var workingTime = Convert.ToInt32(workingTimeComboBox.Text);
			var relaxTime = Convert.ToInt32(relaxTimeComboBox.Text);
			var dailyLimitTime = Convert.ToInt32(dailyLimitTimeComboBox.Text);
			var delayRelaxTime = Convert.ToInt32(delayRelaxTimeComboBox.Text);

			Properties.Settings.Default.workingTime = workingTime;
			Properties.Settings.Default.relaxTime = relaxTime;
			Properties.Settings.Default.dailyLimitTime = dailyLimitTime;
			Properties.Settings.Default.delayRelaxTime = delayRelaxTime;
			Properties.Settings.Default.Save();

			this.Close();
		}

		private void NoopButton_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void StartupCheckBox_CheckedChanged(object sender, EventArgs e)
		{
			SetStartUp(StartupCheckBox.Checked);
		}

		private bool IsSetStartUp()
		{
			//return ShortcutCreator.IsShortcutExistsOnStartup(exeName);
			return ShortcutCreator.IsLaunchBatchFileExistsOnStartup(exeName);
		}

		private void SetStartUp(bool flag)
		{
			if (flag)
			{
				//ShortcutCreator.CreateShortcutOnStartup(exeName, Application.ExecutablePath);
				ShortcutCreator.CreateLaunchBatchFileOnStartup(exeName, Application.ExecutablePath);
			} else
			{
				//ShortcutCreator.DeleteShortcutOnStartup(exeName);
				ShortcutCreator.DeleteLaunchBatchFileOnStartup(exeName);
			}
		}
	}
}
