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

            // 根据窗口数量计算位置，确保垂直错开
            int yOffset = _myIndex * 10;
            int xOffset = (_myIndex % 3) * 10;

            int x = (Screen.PrimaryScreen.WorkingArea.Width - this.Width) / 2 + xOffset;
            int y = (Screen.PrimaryScreen.WorkingArea.Height - this.Height) / 2 + yOffset;

            // 确保窗口不会超出屏幕范围
            if (y + this.Height > Screen.PrimaryScreen.WorkingArea.Height)
            {
                y = Screen.PrimaryScreen.WorkingArea.Height - this.Height - 20;
            }

            this.Location = new Point(x, y);
        }

        private void ReminderNotifyForm_Load(object sender, EventArgs e)
        {
            messageLabel.Text = _reminder.Message;
            this.Text = $"提醒 - {_reminder.RemindTime:yyyy-MM-dd HH:mm:ss}";
        }

        private void completeButton_Click(object sender, EventArgs e)
        {
            // 已经被标记为显示，这里保持完成状态，不需要额外操作
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void laterButton_Click(object sender, EventArgs e)
        {
            // 重新启用提醒，设置为下拉框选择的分钟后提醒
            int minutes = 10;
            if (int.TryParse(laterMinutesComboBox.Text, out int parsedMinutes) && parsedMinutes > 0)
            {
                minutes = parsedMinutes;
            }
            _reminder.RemindTime = DateTime.Now.AddMinutes(minutes);
            _reminder.IsEnabled = true;
            ReminderHelper.UpdateReminder(_reminder);
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
