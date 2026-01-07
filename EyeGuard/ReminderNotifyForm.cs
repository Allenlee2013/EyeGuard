using System;
using System.Drawing;
using System.Windows.Forms;

namespace EyeGuard
{
    public partial class ReminderNotifyForm : Form
    {
        private ReminderItem _reminder;
        private static int instanceCount = 0;
        private int _myIndex;

        public ReminderNotifyForm(ReminderItem reminder)
        {
            _reminder = reminder;
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Size = new Size(0, 0);
            this.StartPosition = FormStartPosition.Manual;
            this.Text = "提醒";
            this.TopMost = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = true;

            // 保存当前窗口的索引位置
            _myIndex = instanceCount;

            instanceCount++;
            this.FormClosed += (s, e) => instanceCount--;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            var primaryScreen = Screen.PrimaryScreen.WorkingArea;
            int width = primaryScreen.Width / 2;
            int height = primaryScreen.Height / 2;

            this.Size = new Size(width, height);

            // 根据窗口数量计算位置，确保垂直错开
            int yOffset = _myIndex * 10;
            int xOffset = (_myIndex % 3) * 20;

            int x = (primaryScreen.Width - width) / 2 + xOffset;
            int y = (primaryScreen.Height - height) / 2 + yOffset;

            // 确保窗口不会超出屏幕范围
            if (y + height > primaryScreen.Height)
            {
                y = primaryScreen.Height - height - 20;
            }

            this.Location = new Point(x, y);
        }

        private void ReminderNotifyForm_Load(object sender, EventArgs e)
        {
            messageLabel.Text = _reminder.Message;
            timeLabel.Text = $"提醒时间: {_reminder.RemindTime:yyyy-MM-dd HH:mm:ss}";
        }

        private void completeButton_Click(object sender, EventArgs e)
        {
            // 已经被标记为显示，这里保持完成状态，不需要额外操作
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void laterButton_Click(object sender, EventArgs e)
        {
            // 重新启用提醒，设置为稍后10分钟
            _reminder.RemindTime = DateTime.Now.AddMinutes(10);
            _reminder.IsEnabled = true;
            ReminderHelper.UpdateReminder(_reminder);
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
