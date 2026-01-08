using System;
using System.Drawing;
using System.Windows.Forms;

namespace EyeGuard
{
	public partial class MainForm : Form
	{
		private static readonly CustomMessageBox.CustomMessageBoxIcon IconQuestion = CustomMessageBox.CustomMessageBoxIcon.Question;
		private bool disableFlag;
		private Timer notifyTimer;
		private Timer forceRelaxTimer;
		private Timer statsTimer;
		private Timer reminderCheckTimer;
		private TimeSpan todayWorkTime;
		private TimeSpan todayRelaxTime;
		private DateTime lastStatsDate;
		private const string TextPause = "暂停";
		private const string TextResume = "恢复";
		private const string MsgRelaxTitle = "休息";
		private const string MsgRelaxQuestion = "立即休息？";
		private const string MsgToggleTitle = "切换";
		private const string MsgToggleQuestionFormat = "确定要{0}？";
		private const string MsgRestPromptTitle = "休息提示";
		private const string MsgRestPromptContentFormat = "{0}秒后自动休息？\r\n（是）我知道了；（否）延后{1}秒";
		private const int ForceRelaxSeconds = 20;

		private static readonly string[] disableBtnTexts = {TextPause, TextResume};

		private bool ForceRelaxFlag
		{
			get { return SettingsHelper.ForceRelaxFlag; }
		}

		public MainForm()
		{
			InitializeComponent();
			SettingsHelper.WorkingMinutesChanged += SettingsChanged;
		}

		private void MainForm_Load(object sender, EventArgs e)
		{
			disableFlag = false;
			SetDisableBtnText();
			SetToggleMenuItemText();

			// start the notify timer
			notifyTimer = new Timer();
			notifyTimer.Tick += new EventHandler(TimerEventProcessor);
			EnableNotifyTimer(SettingsHelper.WorkingMilliseconds);

			forceRelaxTimer = new Timer();
			forceRelaxTimer.Tick += new EventHandler(ForceRelaxEventProcessor);
			forceRelaxTimer.Interval = TimeHelper.SecondsToMilliseconds(ForceRelaxSeconds);
			forceRelaxTimer.Enabled = false;

			statsTimer = new Timer();
			statsTimer.Interval = 1000;
			statsTimer.Tick += new EventHandler(StatsTimer_Tick);
			statsTimer.Start();
			lastStatsDate = DateTime.Now.Date;

			reminderCheckTimer = new Timer();
			reminderCheckTimer.Interval = 5000;
			reminderCheckTimer.Tick += new EventHandler(ReminderCheckTimer_Tick);
			reminderCheckTimer.Start();
		}

		private void SetDisableBtnText()
		{
			DisableButton.Text = GetDisableBtnText();
		}

		private void SetToggleMenuItemText()
		{
			MenuItem_Toggle.Text = GetDisableBtnText();
		}

		private string GetDisableBtnText()
		{
			var idx = Convert.ToInt16(disableFlag);
			return disableBtnTexts[idx];
		}

		private void SettingButton_Click(object sender, EventArgs e)
		{
			using (var settingForm = new SettingForm() { StartPosition = FormStartPosition.CenterParent })
			{
				settingForm.ShowDialog(this);
				settingForm.Close();
			}
		}

		private void RelaxButton_Click(object sender, EventArgs e)
		{
			if (CustomMessageBox.Show(this, MsgRelaxQuestion, MsgRelaxTitle,
				MessageBoxButtons.YesNo, IconQuestion) == DialogResult.Yes)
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
			}
		}

		private void DisableButton_Click(object sender, EventArgs e)
		{
			var disableBtnText = GetDisableBtnText();
			if (CustomMessageBox.Show(this, string.Format(MsgToggleQuestionFormat, disableBtnText), MsgToggleTitle,
				MessageBoxButtons.YesNo, IconQuestion) == DialogResult.Yes)
			{
				ToggleDisableBtn();
			}
		}

		private void EnableNotifyTimer(int interval)
		{
			notifyTimer.Interval = interval;
			notifyTimer.Enabled = true;
		}

		private void DisableNotifyTimer()
		{
			notifyTimer.Stop();
			forceRelaxTimer.Stop();
		}

		private void ToggleDisableBtn()
		{
			disableFlag = !disableFlag;
			SetDisableBtnText();
			SetToggleMenuItemText();
			ToggleIcon();

			if (disableFlag)
			{
				DisableNotifyTimer();
			}
			else
			{
				EnableNotifyTimer(SettingsHelper.WorkingMilliseconds);
			}
		}

		private void ToggleIcon()
		{
			if (disableFlag)
			{
				this.EyeGuardIcon.Icon = Properties.Resources.EyeGuard_gray;
			} else
			{
				this.EyeGuardIcon.Icon = Properties.Resources.EyeGuard_normal;
			}
		}

		private void TimerEventProcessor(object sender, EventArgs e)
		{
			DisableNotifyTimer();

			if (disableFlag)
			{
				return;
			}

			if (ForceRelaxFlag) {
				RelaxRightNow();
			} else {
				forceRelaxTimer.Start();

				var title = MsgRestPromptTitle;
				var content = string.Format(MsgRestPromptContentFormat, ForceRelaxSeconds, SettingsHelper.DelayRelaxSeconds);
				if (CustomMessageBox.Show(this, content, title, MessageBoxButtons.YesNo, IconQuestion) == DialogResult.No)
				{
					if (forceRelaxTimer.Enabled)
					{
						EnableNotifyTimer(SettingsHelper.DelayRelaxMilliseconds);
						forceRelaxTimer.Stop();
					}
				}
			}
		}

		private void ForceRelaxEventProcessor(object sender, EventArgs e)
		{
			forceRelaxTimer.Stop();

			IntPtr ptr = NativeMethods.FindWindow(null, MsgRestPromptTitle);
			if (ptr != IntPtr.Zero)
			{
				IntPtr result;
				NativeMethods.EndDialog(ptr, out result);
			}
			RelaxRightNow();
		}

		private void StatsTimer_Tick(object sender, EventArgs e)
		{
			var now = DateTime.Now;
			if (now.Date != lastStatsDate)
			{
				todayWorkTime = TimeSpan.Zero;
				todayRelaxTime = TimeSpan.Zero;
				lastStatsDate = now.Date;
			}

			if (!disableFlag)
			{
				if (NotifyForm.IsResting)
				{
					todayRelaxTime = todayRelaxTime.Add(TimeSpan.FromSeconds(1));
				}
				else
				{
					todayWorkTime = todayWorkTime.Add(TimeSpan.FromSeconds(1));
				}
			}
			lblWorkTime.Text = $"今日工作：{todayWorkTime.Hours}小时{todayWorkTime.Minutes}分{todayWorkTime.Seconds}秒";
			lblRelaxTime.Text = $"今日休息：{todayRelaxTime.Hours}小时{todayRelaxTime.Minutes}分{todayRelaxTime.Seconds}秒";
		}

		private void RelaxRightNow()
		{
			DisableNotifyTimer();
			ShowNotifyForm();
			EnableNotifyTimer(SettingsHelper.WorkingMilliseconds + SettingsHelper.RelaxMilliseconds);
		}

		private void ShowNotifyForm()
		{
			var screens = Screen.AllScreens;
			foreach (var screen in screens)
			{
				var notifyForm = new NotifyForm(screen);
				notifyForm.Show(this);
			}
		}

		private void ShowMainForm()
		{
			this.ShowInTaskbar = true;
			this.WindowState = FormWindowState.Normal;
			this.CenterToScreen();
			this.Visible = true;
			this.Activate();
		}

		private void HideMainForm()
		{
			this.Hide();
			this.ShowInTaskbar = false;
			this.WindowState = FormWindowState.Minimized;
			this.EyeGuardIcon.Visible = true;
		}

		private void EyeGuardIcon_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			ShowMainForm();
		}

		private void MenuItem_Hide_Click(object sender, EventArgs e)
		{
			HideMainForm();
		}

		private void MenuItem_Show_Click(object sender, EventArgs e)
		{
			ShowMainForm();
		}

		private void MenuItem_Quit_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void MenuItem_Reminder_Click(object sender, EventArgs e)
		{
			ReminderButton_Click(sender, e);
		}

		private void MenuItem_Relax_Click(object sender, EventArgs e)
		{
			RelaxButton_Click(sender, e);
		}

		private void MenuItem_Toggle_Click(object sender, EventArgs e)
		{
			DisableButton_Click(sender, e);
		}

		private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (this.WindowState != FormWindowState.Minimized)
			{
				e.Cancel = true;
				HideMainForm();
			}
		}

		private void SettingsChanged(object sender, EventArgs e)
		{
			// 重置定时器，时间取当前剩余时间和新设置的最小值
			if (!disableFlag && notifyTimer.Enabled)
			{
				// 获取当前定时器剩余时间（毫秒）
				int remainingTime = notifyTimer.Interval - (notifyTimer.Enabled ? 0 : notifyTimer.Interval);

				// 获取新的工作间隔时间
				int newInterval = SettingsHelper.WorkingMilliseconds;

				// 设置为两者中的较小值
				int newIntervalWithMin = Math.Min(remainingTime, newInterval);

				// 重新启用定时器
				EnableNotifyTimer(newIntervalWithMin);
			}
		}

		protected override void OnFormClosed(FormClosedEventArgs e)
		{
			base.OnFormClosed(e);
			SettingsHelper.WorkingMinutesChanged -= SettingsChanged;
			notifyTimer.Dispose();
			forceRelaxTimer.Dispose();
			statsTimer.Dispose();
			reminderCheckTimer.Dispose();
		}

		private void ReminderCheckTimer_Tick(object sender, EventArgs e)
		{
			var dueReminders = ReminderHelper.GetDueReminders();
			if (dueReminders.Count > 0)
			{
				// 立即标记所有到期提醒为已显示，避免重复弹出
				ReminderHelper.MarkRemindersAsShown(dueReminders);

				foreach (var reminder in dueReminders)
				{
					ShowReminderNotification(reminder);
				}
			}
		}

		private void ShowReminderNotification(ReminderItem reminder)
		{
			this.BeginInvoke(new Action(() =>
			{
				var notifyForm = new ReminderNotifyForm(reminder) { StartPosition = FormStartPosition.CenterScreen };
				notifyForm.Show(this);
				notifyForm.FormClosed += (s, args) =>
				{
					notifyForm.Dispose();
				};
			}));
		}

		private void ReminderButton_Click(object sender, EventArgs e)
		{
			using (var reminderForm = new ReminderForm() { StartPosition = FormStartPosition.CenterScreen })
			{
				reminderForm.ShowDialog(this);
				reminderForm.Close();
			}
		}
	}
}
