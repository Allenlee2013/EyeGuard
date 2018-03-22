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
	public partial class MainForm : Form
	{
		private bool disableFlag;
		private int relaxTime;
		private int workingTime;
		private int dailyLimitTime;
		private Timer notifyTimer;
		private static string[] disableBtnTextes = { "暂停", "恢复" };

		public MainForm()
		{
			InitializeComponent();
		}

		private void MainForm_Load(object sender, EventArgs e)
		{
			disableFlag = false;
			SetDisableBtnText();

			LoadSetting();

			// start the notify timer
			notifyTimer = new Timer();
			notifyTimer.Tick += new EventHandler(TimerEventProcessor);
			notifyTimer.Interval = workingTime;
			notifyTimer.Start();
		}

		private void SetDisableBtnText()
		{
			DisableButton.Text = GetDisableBtnText();
		}

		private string GetDisableBtnText()
		{
			var idx = Convert.ToInt16(disableFlag);
			return disableBtnTextes[idx];
		}

		private void SettingButton_Click(object sender, EventArgs e)
		{
			using (var settingForm = new SettingForm(this) { StartPosition = FormStartPosition.CenterParent })
			{
				settingForm.ShowDialog(this);
				settingForm.Close();
				settingForm.Dispose();
			}
		}

		private void RelaxButton_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("立即休息？", "休息", 
				MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				RelaxRightNow();
			}
		}

		private void AboutButton_Click(object sender, EventArgs e)
		{
			using (var aboutForm = new AboutForm { StartPosition = FormStartPosition.CenterParent })
			{
				aboutForm.ShowDialog(this);
				aboutForm.Close();
				aboutForm.Dispose();
			}
		}

		private void DisableButton_Click(object sender, EventArgs e)
		{
			var disableBtnText = GetDisableBtnText();
			if (MessageBox.Show($"确定要{disableBtnText}？", "切换", 
				MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				ToggleDisableBtn();
			}
		}

		private void EnableNotifyTimer(int interval = 0)
		{
			if (interval <= 0)
			{
				notifyTimer.Interval = workingTime + relaxTime;
			} else
			{
				notifyTimer.Interval = interval;
			}

			notifyTimer.Enabled = true;
		}

		private void DisableNotifyTimer()
		{
			notifyTimer.Stop();
		}

		private void ToggleDisableBtn()
		{
			disableFlag = !disableFlag;
			SetDisableBtnText();

			if (disableFlag)
			{
				DisableNotifyTimer();
			}
			else
			{
				EnableNotifyTimer();
			}
		}

		private void TimerEventProcessor(object sender, EventArgs e)
		{
			DisableNotifyTimer();

			if (MessageBox.Show(new Form() { TopMost = true }, $"休息？（是）立即休息；（否）延后一分钟", "休息提示", 
				MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				RelaxRightNow();
			}
			else
			{
				EnableNotifyTimer(60 * 1000); // delay for one minute
			}
		}

		private void RelaxRightNow()
		{
			DisableNotifyTimer();
			ShowNotifyForm();
			EnableNotifyTimer();
		}

		private void ShowNotifyForm()
		{
			using (var notifyForm = new NotifyForm())
			{
				notifyForm.ShowDialog(this);
				notifyForm.Close();
				notifyForm.Dispose();
			}
		}

		private void LoadSetting()
		{
			relaxTime = Properties.Settings.Default.relaxTime * 60 * 1000; // minute
			workingTime = Properties.Settings.Default.workingTime * 60 * 1000; // minute
			dailyLimitTime = Properties.Settings.Default.dailyLimitTime * 60 * 60 * 1000; // hour
		}

		public void ReloadSetting()
		{
			LoadSetting();
		}

		private void EyeGuardIcon_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			this.Visible = true;
			this.WindowState = FormWindowState.Normal;
			this.ShowInTaskbar = true;
			this.EyeGuardIcon.Visible = false;
		}

		private void MainForm_SizeChanged(object sender, EventArgs e)
		{
			if (this.WindowState == FormWindowState.Minimized)
			{
				this.Hide();
				this.ShowInTaskbar = false;
				this.EyeGuardIcon.Visible = true;
			}
		}
	}
}
