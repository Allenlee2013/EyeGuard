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
        }

        private void InitializeDefaults()
        {
            dateTimePicker.Value = DateTime.Now.AddMinutes(30);
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(messageTextBox.Text))
            {
                MessageBox.Show("请输入提醒内容", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                messageTextBox.Focus();
                return;
            }

            if (dateTimePicker.Value < DateTime.Now)
            {
                MessageBox.Show("提醒时间不能早于当前时间", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Message = messageTextBox.Text.Trim();
            RemindTime = dateTimePicker.Value;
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
