using System;
using System.Windows.Forms;

namespace EyeGuard
{
	public partial class SettingForm : Form
	{
		private const string registerSubKey = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run";
        private const string MsgInvalidInput = "请输入有效的时间数值。";
        private const string MsgErrorTitle = "设置错误";

		public SettingForm()
		{
			InitializeComponent();
		}

		private void SettingForm_Load(object sender, EventArgs e)
		{
			workingMinutesComboBox.Text = SettingsHelper.WorkingMinutes.ToString();
			relaxMinutesComboBox.Text = SettingsHelper.RelaxMinutes.ToString();
			dailyLimitHoursComboBox.Text = SettingsHelper.DailyLimitHours.ToString();
			delayRelaxMinutesComboBox.Text = SettingsHelper.DelayRelaxMinutes.ToString();

			forceRelaxCheckBox.Checked = SettingsHelper.ForceRelaxFlag;
			StartupCheckBox.Checked = IsSetStartUp();
			resetStatsTimePicker.Value = DateTime.Today.AddHours(SettingsHelper.ResetStatsHour).AddMinutes(SettingsHelper.ResetStatsMinute);
		}

		private void SaveButton_Click(object sender, EventArgs e)
		{
            if (!int.TryParse(workingMinutesComboBox.Text, out int workingMinutes) || workingMinutes <= 0 ||
                !int.TryParse(relaxMinutesComboBox.Text, out int relaxMinutes) || relaxMinutes <= 0 ||
                !int.TryParse(dailyLimitHoursComboBox.Text, out int dailyLimitHours) || dailyLimitHours <= 0 ||
                !int.TryParse(delayRelaxMinutesComboBox.Text, out int delayRelaxMinutes) || delayRelaxMinutes <= 0)
            {
                CustomMessageBox.Show(this, MsgInvalidInput, MsgErrorTitle, MessageBoxButtons.OK, CustomMessageBox.CustomMessageBoxIcon.Warning);
                return;
            }

            var forceRestFlag = Convert.ToBoolean(forceRelaxCheckBox.Checked);
            var resetStatsHour = resetStatsTimePicker.Value.Hour;
            var resetStatsMinute = resetStatsTimePicker.Value.Minute;

			SettingsHelper.WorkingMinutes = workingMinutes;
			SettingsHelper.RelaxMinutes = relaxMinutes;
			SettingsHelper.DailyLimitHours = dailyLimitHours;
			SettingsHelper.DelayRelaxMinutes = delayRelaxMinutes;
			SettingsHelper.ForceRelaxFlag = forceRestFlag;
			SettingsHelper.ResetStatsHour = resetStatsHour;
			SettingsHelper.ResetStatsMinute = resetStatsMinute;
			SettingsHelper.Save();

			this.Close();
		}

		private void NoopButton_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void StartupCheckBox_CheckedChanged(object sender, EventArgs e)
		{
			var isChecked = StartupCheckBox.Checked;
			SetStartUp(isChecked);
		}

		private void GetRKeyAndPath(out string keyName, out string path)
		{
			path = Application.ExecutablePath;
			keyName = System.IO.Path.GetFileNameWithoutExtension(path);
		}

		private bool IsSetStartUp()
		{
            GetRKeyAndPath(out string keyName, out string path);

            using (var rKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(registerSubKey, false))
			{
				if (rKey == null) return false;
				var value = rKey.GetValue(keyName);
				return value != null;
			}
		}

		private void SetStartUp(bool flag)
		{
            GetRKeyAndPath(out string keyName, out string path);

            using (var rKey = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(registerSubKey))
			{
				if (flag)
				{
					rKey.SetValue(keyName, path);
				}
				else
				{
					rKey.DeleteValue(keyName, false);
				}
			}
		}

		private void ForceRelaxCheckBox_CheckedChanged(object sender, EventArgs e)
		{
			// nothing to do
		}
	}
}
