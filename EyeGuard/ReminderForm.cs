using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EyeGuard
{
    public partial class ReminderForm : Form
    {
        public ReminderForm()
        {
            InitializeComponent();
        }

        private void ReminderForm_Load(object sender, EventArgs e)
        {
            LoadReminders();
            ClearExpiredReminders();
        }

        private void LoadReminders()
        {
            reminderListBox.Items.Clear();
            foreach (var reminder in ReminderHelper.Reminders.OrderBy(r => r.RemindTime))
            {
                reminderListBox.Items.Add(reminder);
            }
            UpdateUI();
        }

        private void ClearExpiredReminders()
        {
            ReminderHelper.ClearExpiredReminders();
        }

        private void UpdateUI()
        {
            bool hasSelection = reminderListBox.SelectedIndex >= 0;
            editButton.Enabled = hasSelection;
            deleteButton.Enabled = hasSelection;
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new AddEditReminderDialog())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    var reminder = new ReminderItem(dialog.Message, dialog.RemindTime);
                    ReminderHelper.AddReminder(reminder);
                    LoadReminders();
                }
            }
        }

        private void editButton_Click(object sender, EventArgs e)
        {
            if (reminderListBox.SelectedItem == null)
                return;

            var selectedReminder = (ReminderItem)reminderListBox.SelectedItem;
            using (var dialog = new AddEditReminderDialog(selectedReminder))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    selectedReminder.Message = dialog.Message;
                    selectedReminder.RemindTime = dialog.RemindTime;
                    selectedReminder.IsEnabled = true;
                    ReminderHelper.UpdateReminder(selectedReminder);
                    LoadReminders();
                }
            }
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (reminderListBox.SelectedItem == null)
                return;

            if (CustomMessageBox.Show(this, "确定要删除此提醒吗？", "确认删除",
                MessageBoxButtons.YesNo, CustomMessageBox.CustomMessageBoxIcon.Question) == DialogResult.Yes)
            {
                var selectedReminder = (ReminderItem)reminderListBox.SelectedItem;
                ReminderHelper.RemoveReminder(selectedReminder);
                LoadReminders();
            }
        }

        private void reminderListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateUI();
        }

        private void reminderListBox_DoubleClick(object sender, EventArgs e)
        {
            editButton_Click(sender, e);
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ReminderForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = false;
            }
        }
    }
}
