using System;
using System.Windows.Forms;

namespace EyeGuard
{
    public partial class AddEditReminderDialog : Form
    {
        public string Message { get; private set; }
        public DateTime RemindTime { get; private set; }

        public AddEditReminderDialog()
        {
            InitializeComponent();
            InitializeDefaults();
        }

        public AddEditReminderDialog(ReminderItem reminder)
            : this()
        {
            Message = reminder.Message;
            RemindTime = reminder.RemindTime;
            messageTextBox.Text = reminder.Message;
            dateTimePicker.Value = reminder.RemindTime;
            timePicker.Value = reminder.RemindTime;
            this.Text = "编辑提醒";
        }

        private void InitializeDefaults()
        {
            var dt = DateTime.Now.AddMinutes(20);
            dateTimePicker.Value = dt;
            timePicker.Value = dt;
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(messageTextBox.Text))
            {
                CustomMessageBox.Show(this, "请输入提醒内容", "提示", MessageBoxButtons.OK, CustomMessageBox.CustomMessageBoxIcon.Warning);
                messageTextBox.Focus();
                return;
            }

            // 合并日期和时间
            var selectedTime = dateTimePicker.Value.Date + timePicker.Value.TimeOfDay;

            if (selectedTime < DateTime.Now)
            {
                CustomMessageBox.Show(this, "提醒时间不能早于当前时间", "提示", MessageBoxButtons.OK, CustomMessageBox.CustomMessageBoxIcon.Warning);
                return;
            }

            Message = messageTextBox.Text.Trim();
            RemindTime = selectedTime;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
