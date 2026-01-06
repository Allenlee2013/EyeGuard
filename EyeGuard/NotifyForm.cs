using System;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Collections.Generic;

namespace EyeGuard
{
	public partial class NotifyForm : Form
	{
		private Timer relaxTimer;
		private static IntPtr _hookID = IntPtr.Zero;
		private static NativeMethods.LowLevelKeyboardProc _proc = HookCallback;
		private const int TimerIntervalMilliseconds = 1000;
		private const double TipsLabelVerticalRatio = 1.0 / 3.0;
		private const double GoldenRatio = 0.618;
		private const int ProgressBarHeight = 1;

		private static int _openFormCount = 0;
		public static bool IsResting
		{
			get { return _openFormCount > 0; }
		}

		public NotifyForm(Screen screen)
		{
			InitializeComponent();

			InitForm(screen);
			InitTipsLabel(screen);
			InitRelaxProgressBar(screen);
			_openFormCount++;
		}

		private void InitForm(Screen screen)
		{
			this.StartPosition = FormStartPosition.Manual;
			this.Location = new Point(screen.Bounds.Left, screen.Bounds.Top);
			this.FormBorderStyle = FormBorderStyle.None;
			this.WindowState = FormWindowState.Maximized;
		}

		private void InitTipsLabel(Screen screen)
		{
			var x = screen.Bounds.Width / 2 - TipsLabel.Width / 2;
			var y = (int)(screen.Bounds.Height * TipsLabelVerticalRatio) - TipsLabel.Height / 2;
			TipsLabel.Location = new Point(x, y); // offset to parent window
		}

		private void InitRelaxProgressBar(Screen screen)
		{
			var relaxSeconds = SettingsHelper.RelaxSeconds;
			RelaxProgressBar.Minimum = 0;
			RelaxProgressBar.Maximum = relaxSeconds;
			RelaxProgressBar.Value = relaxSeconds;
			RelaxProgressBar.Location = new Point(0, (int)(screen.Bounds.Height * GoldenRatio)); // offset to parent window
			RelaxProgressBar.Height = ProgressBarHeight;
			RelaxProgressBar.Width = screen.Bounds.Width;
		}

		private void NotifyForm_Load(object sender, EventArgs e)
		{
			// 安装键盘钩子（如果尚未安装）
			if (_hookID == IntPtr.Zero)
			{
				_hookID = SetHook(_proc);
			}

			relaxTimer = new Timer();
			relaxTimer.Tick += new EventHandler(TimerEventProcessor);
			relaxTimer.Interval = TimerIntervalMilliseconds;
			relaxTimer.Start();
		}

		private void TimerEventProcessor(object sender, EventArgs e)
		{
			if (--RelaxProgressBar.Value <= 0)
			{
				relaxTimer.Stop();
				this.Close();
				this.Dispose();
			}
		}

		protected override void OnFormClosed(FormClosedEventArgs e)
		{
			base.OnFormClosed(e);
			_openFormCount--;

			relaxTimer.Dispose();
			
			// 检查是否还有其他 NotifyForm 打开，如果没有了，则卸载钩子
			bool anyOther = false;
			foreach (Form f in Application.OpenForms)
			{
				if (f is NotifyForm && f != this && !f.IsDisposed)
				{
					anyOther = true;
					break;
				}
			}

			if (!anyOther && _hookID != IntPtr.Zero)
			{
				NativeMethods.UnhookWindowsHookEx(_hookID);
				_hookID = IntPtr.Zero;
			}
		}

		private static IntPtr SetHook(NativeMethods.LowLevelKeyboardProc proc)
		{
			using (Process curProcess = Process.GetCurrentProcess())
			using (ProcessModule curModule = curProcess.MainModule)
			{
				return NativeMethods.SetWindowsHookEx(NativeMethods.WH_KEYBOARD_LL, proc,
					NativeMethods.GetModuleHandle(curModule.ModuleName), 0);
			}
		}

		private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
		{
			if (nCode >= 0 && (wParam == (IntPtr)NativeMethods.WM_KEYDOWN || wParam == (IntPtr)NativeMethods.WM_SYSKEYDOWN))
			{
				int vkCode = Marshal.ReadInt32(lParam);
				Keys key = (Keys)vkCode;

				// 允许修饰键通过，以便系统更新状态，从而使 Control.ModifierKeys 能正确获取状态
				if (key == Keys.ControlKey || key == Keys.LControlKey || key == Keys.RControlKey ||
					key == Keys.ShiftKey || key == Keys.LShiftKey || key == Keys.RShiftKey)
				{
					return NativeMethods.CallNextHookEx(_hookID, nCode, wParam, lParam);
				}

				if (key == Keys.E && Control.ModifierKeys == (Keys.Control | Keys.Shift))
				{
					CloseAll();
					return (IntPtr)1;
				}
				// 拦截所有按键，返回 (IntPtr)1 表示已处理，不传递给系统
				// 这样可以屏蔽 Alt+Tab, Win键, Ctrl+Esc 等
				return (IntPtr)1;
			}
			return NativeMethods.CallNextHookEx(_hookID, nCode, wParam, lParam);
		}

		private static void CloseAll()
		{
			var list = new List<Form>();
			foreach (Form f in Application.OpenForms)
			{
				if (f is NotifyForm)
				{
					list.Add(f);
				}
			}
			foreach (Form f in list)
			{
				f.Close();
			}
		}
	}
}
