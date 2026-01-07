using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;

namespace EyeGuard
{
    public static class ReminderHelper
    {
        private static List<ReminderItem> _reminders;
        private static readonly string RemindersFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "EyeGuard",
            "reminders.dat");

        public static List<ReminderItem> Reminders
        {
            get
            {
                if (_reminders == null)
                {
                    LoadReminders();
                }
                return _reminders;
            }
        }

        public static void LoadReminders()
        {
            try
            {
                if (File.Exists(RemindersFilePath))
                {
                    using (var stream = File.OpenRead(RemindersFilePath))
                    {
                        var formatter = new BinaryFormatter();
                        _reminders = (List<ReminderItem>)formatter.Deserialize(stream);
                    }
                }
                else
                {
                    _reminders = new List<ReminderItem>();
                }
            }
            catch
            {
                _reminders = new List<ReminderItem>();
            }
        }

        public static void SaveReminders()
        {
            try
            {
                var directory = Path.GetDirectoryName(RemindersFilePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                using (var stream = File.Create(RemindersFilePath))
                {
                    var formatter = new BinaryFormatter();
                    formatter.Serialize(stream, _reminders);
                }
            }
            catch
            {
            }
        }

        public static void AddReminder(ReminderItem reminder)
        {
            Reminders.Add(reminder);
            SaveReminders();
        }

        public static void RemoveReminder(ReminderItem reminder)
        {
            Reminders.Remove(reminder);
            SaveReminders();
        }

        public static void UpdateReminder(ReminderItem reminder)
        {
            SaveReminders();
        }

        public static List<ReminderItem> GetDueReminders()
        {
            var now = DateTime.Now;
            return Reminders.Where(r => r.IsEnabled && r.RemindTime <= now).ToList();
        }

        public static void MarkReminderAsTriggered(ReminderItem reminder)
        {
            reminder.IsEnabled = false;
            SaveReminders();
        }

        public static void MarkRemindersAsShown(List<ReminderItem> reminders)
        {
            foreach (var reminder in reminders)
            {
                reminder.IsEnabled = false;
            }
            SaveReminders();
        }

        public static void ClearExpiredReminders()
        {
            var expired = Reminders.Where(r => !r.IsEnabled && r.RemindTime < DateTime.Now.AddDays(-1)).ToList();
            foreach (var item in expired)
            {
                Reminders.Remove(item);
            }
            SaveReminders();
        }
    }
}
