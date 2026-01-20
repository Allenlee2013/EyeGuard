using System;
using System.Drawing;
using System.Windows.Forms;

namespace EyeGuard
{
	public partial class MainForm : Form
	{
		private static readonly CustomMessageBox.CustomMessageBoxIcon IconQuestion = CustomMessageBox.CustomMessageBoxIcon.Question;
		private bool isEyeGuardPaused;
		private Timer eyeGuardNotifyTimer;
		private Timer relaxCountdownTimer;
		private Timer statsTimer;
		private TimeSpan todayWorkTime;
		private TimeSpan todayRelaxTime;
		private DateTime lastStatsDate;
		private const string TextPause = "暂停";
		private const string TextResume = "恢复";
		private const string MsgRelaxTitle = "休息";
		private const string MsgRelaxQuestion = "立即休息？";
		private const string MsgToggleTitle = "切换";
		private const string MsgToggleQuestionFormat = "确定要{0}？";
		private const string MsgRelaxPromptTitle = "休息提示";
		private const string MsgRelaxPromptContentFormat = "{0}秒后自动休息？\r\n（是）我知道了；（否）延后{1}秒";
		private const int ForceRelaxSeconds = 20;

		public MainForm()
		{
			InitializeComponent();
			SettingsHelper.WorkingMinutesChanged += SettingsChanged;
			ReminderHelper.ReminderDue += OnReminderDue;
		}

		private void MainForm_Load(object sender, EventArgs e)
		{
			isEyeGuardPaused = false;
			SetPauseResumeButtonText();
			SetToggleMenuItemText();

			// start the eye guard notify timer
			eyeGuardNotifyTimer = new Timer();
			eyeGuardNotifyTimer.Tick += new EventHandler(TimerEventProcessor);
			StartEyeGuardNotifyTimer(SettingsHelper.WorkingMilliseconds);

			relaxCountdownTimer = new Timer();
			relaxCountdownTimer.Tick += new EventHandler(ForceRelaxEventProcessor);
			relaxCountdownTimer.Interval = TimeHelper.SecondsToMilliseconds(ForceRelaxSeconds);
			relaxCountdownTimer.Enabled = false;

			statsTimer = new Timer();
			statsTimer.Interval = 1000;
			statsTimer.Tick += new EventHandler(StatsTimer_Tick);
			statsTimer.Start();
			// 初始化lastStatsDate为今天的重置时间
			var now = DateTime.Now;
			var resetHour = SettingsHelper.ResetStatsHour;
			var resetMinute = SettingsHelper.ResetStatsMinute;
			if (now.Hour < resetHour || (now.Hour == resetHour && now.Minute < resetMinute))
			{
				lastStatsDate = now.Date.AddDays(-1).AddHours(resetHour).AddMinutes(resetMinute);
			}
			else
			{
				lastStatsDate = now.Date.AddHours(resetHour).AddMinutes(resetMinute);
			}
		}

		private void SetPauseResumeButtonText()
		{
			PauseResumeButton.Text = GetPauseResumeButtonText();
		}

		private void SetToggleMenuItemText()
		{
			MenuItem_Toggle.Text = GetPauseResumeButtonText();
		}

		private string GetPauseResumeButtonText()
		{
			return isEyeGuardPaused ? TextResume : TextPause;
		}

		private void SettingButton_Click(object sender, EventArgs e)
		{
			using (var settingForm = new SettingForm() { StartPosition = FormStartPosition.CenterParent })
			{
				settingForm.ShowDialog(this);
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
			}
		}

		private void PauseResumeButton_Click(object sender, EventArgs e)
		{
			var pauseResumeBtnText = GetPauseResumeButtonText();
			if (CustomMessageBox.Show(this, string.Format(MsgToggleQuestionFormat, pauseResumeBtnText), MsgToggleTitle,
				MessageBoxButtons.YesNo, IconQuestion) == DialogResult.Yes)
			{
				TogglePauseResume();
			}
		}

		private void StartEyeGuardNotifyTimer(int interval)
		{
			eyeGuardNotifyTimer.Interval = interval;
			eyeGuardNotifyTimer.Enabled = true;
		}

		private void StopEyeGuardTimers()
		{
			eyeGuardNotifyTimer.Stop();
			relaxCountdownTimer.Stop();
		}

		private void TogglePauseResume()
		{
			isEyeGuardPaused = !isEyeGuardPaused;
			SetPauseResumeButtonText();
			SetToggleMenuItemText();
			ToggleIcon();

			if (isEyeGuardPaused)
			{
				StopEyeGuardTimers();
			}
			else
			{
				StartEyeGuardNotifyTimer(SettingsHelper.WorkingMilliseconds);
			}
		}

		private void ToggleIcon()
		{
			if (isEyeGuardPaused)
			{
				this.EyeGuardIcon.Icon = Properties.Resources.EyeGuard_gray;
			} else
			{
				this.EyeGuardIcon.Icon = Properties.Resources.EyeGuard_normal;
			}
		}

		private void TimerEventProcessor(object sender, EventArgs e)
		{
			StopEyeGuardTimers();

			if (isEyeGuardPaused)
			{
				return;
			}

			if (SettingsHelper.ForceRelaxFlag) {
				RelaxRightNow();
			} else {
				relaxCountdownTimer.Start();

				var title = MsgRelaxPromptTitle;
				var content = string.Format(MsgRelaxPromptContentFormat, ForceRelaxSeconds, SettingsHelper.DelayRelaxSeconds);
				if (CustomMessageBox.Show(this, content, title, MessageBoxButtons.YesNo, IconQuestion) == DialogResult.No)
				{
					if (relaxCountdownTimer.Enabled)
					{
						StartEyeGuardNotifyTimer(SettingsHelper.DelayRelaxMilliseconds);
						relaxCountdownTimer.Stop();
					}
				}
			}
		}

		private void ForceRelaxEventProcessor(object sender, EventArgs e)
		{
			relaxCountdownTimer.Stop();

			// 关闭休息提示弹窗
			CloseRelaxPromptDialog();

			RelaxRightNow();
		}

		private void CloseRelaxPromptDialog()
		{
			IntPtr ptr = NativeMethods.FindWindow(null, MsgRelaxPromptTitle);
			if (ptr != IntPtr.Zero)
			{
				NativeMethods.PostMessage(ptr, NativeMethods.WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
			}
		}

		private void StatsTimer_Tick(object sender, EventArgs e)
		{
			var now = DateTime.Now;
			var resetHour = SettingsHelper.ResetStatsHour;
			var resetMinute = SettingsHelper.ResetStatsMinute;

			// 计算上一次重置日期
			// 如果当前时间小于重置时间，则上一次重置是昨天的重置时间
			// 如果当前时间大于等于重置时间，则上一次重置是今天的重置时间
			DateTime lastResetDate;
			if (now.Hour < resetHour || (now.Hour == resetHour && now.Minute < resetMinute))
			{
				lastResetDate = now.Date.AddDays(-1).AddHours(resetHour).AddMinutes(resetMinute);
			}
			else
			{
				lastResetDate = now.Date.AddHours(resetHour).AddMinutes(resetMinute);
			}

			// 如果上一次重置时间与记录的不一致，则重置统计
			if (lastStatsDate != lastResetDate)
			{
				todayWorkTime = TimeSpan.Zero;
				todayRelaxTime = TimeSpan.Zero;
				lastStatsDate = lastResetDate;
			}

			if (!isEyeGuardPaused)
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
			StopEyeGuardTimers();
			ShowRelaxForm();
			StartEyeGuardNotifyTimer(SettingsHelper.WorkingMilliseconds + SettingsHelper.RelaxMilliseconds);
		}

		private void ShowRelaxForm()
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
			PauseResumeButton_Click(sender, e);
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
			if (!isEyeGuardPaused && eyeGuardNotifyTimer.Enabled)
			{
				// 获取当前定时器剩余时间（毫秒）
				int remainingTime = eyeGuardNotifyTimer.Interval - (eyeGuardNotifyTimer.Enabled ? 0 : eyeGuardNotifyTimer.Interval);

				// 获取新的工作间隔时间
				int newInterval = SettingsHelper.WorkingMilliseconds;

				// 设置为两者中的较小值
				int newIntervalWithMin = Math.Min(remainingTime, newInterval);

				// 重新启用定时器
				StartEyeGuardNotifyTimer(newIntervalWithMin);
			}
		}

		protected override void OnFormClosed(FormClosedEventArgs e)
		{
			base.OnFormClosed(e);
			SettingsHelper.WorkingMinutesChanged -= SettingsChanged;
			ReminderHelper.ReminderDue -= OnReminderDue;
			eyeGuardNotifyTimer.Dispose();
			relaxCountdownTimer.Dispose();
			statsTimer.Dispose();
		}

		private void OnReminderDue(object sender, ReminderItem reminder)
		{
			ShowReminderNotification(reminder);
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
			}
		}

		private void ResetStatsButton_Click(object sender, EventArgs e)
		{
			if (CustomMessageBox.Show(this, "确定要重置今日工作、休息时长吗？", "确认重置",
				MessageBoxButtons.YesNo, IconQuestion) == DialogResult.Yes)
			{
				todayWorkTime = TimeSpan.Zero;
				todayRelaxTime = TimeSpan.Zero;
				lblWorkTime.Text = $"今日工作：{todayWorkTime.Hours}小时{todayWorkTime.Minutes}分{todayWorkTime.Seconds}秒";
				lblRelaxTime.Text = $"今日休息：{todayRelaxTime.Hours}小时{todayRelaxTime.Minutes}分{todayRelaxTime.Seconds}秒";
			}
		}
	}
}
