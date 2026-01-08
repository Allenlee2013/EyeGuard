using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Timers;

namespace EyeGuard
{
    public static class ReminderHelper
    {
        private static List<ReminderItem> _reminders;
        private static readonly string RemindersFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "EyeGuard",
            "reminders.dat");

        public static event EventHandler<ReminderItem> ReminderDue;

        public static List<ReminderItem> Reminders
        {
            get
            {
                if (_reminders == null)
                {
                    LoadReminders();
                    ScheduleReminders();
                }
                return _reminders;
            }
        }

        private static Timer _scheduleTimer;
        private static readonly object _scheduleLock = new object();

        private static void ScheduleReminders()
        {
            lock (_scheduleLock)
            {
                // 清除现有定时器
                if (_scheduleTimer != null)
                {
                    _scheduleTimer.Stop();
                    _scheduleTimer.Dispose();
                    _scheduleTimer = null;
                }

                // 找到最近的未到期提醒
                var nextReminder = _reminders
                    .Where(r => r.IsEnabled && r.RemindTime > DateTime.Now)
                    .OrderBy(r => r.RemindTime)
                    .FirstOrDefault();

                if (nextReminder != null)
                {
                    var delay = (int)(nextReminder.RemindTime - DateTime.Now).TotalMilliseconds;
                    if (delay > 0)
                    {
                        _scheduleTimer = new Timer(delay);
                        _scheduleTimer.AutoReset = false;
                        _scheduleTimer.Elapsed += (s, e) =>
                        {
                            var dueReminders = GetDueReminders();
                            if (dueReminders.Count > 0)
                            {
                                foreach (var reminder in dueReminders)
                                {
                                    ReminderDue?.Invoke(null, reminder);
                                    MarkReminderAsTriggered(reminder);
                                }
                            }
                            // 重新调度下一个提醒
                            ScheduleReminders();
                        };
                        _scheduleTimer.Start();
                    }
                }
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
            PersistAndSchedule();
        }

        public static void RemoveReminder(ReminderItem reminder)
        {
            Reminders.Remove(reminder);
            PersistAndSchedule();
        }

        public static void UpdateReminder(ReminderItem reminder)
        {
            PersistAndSchedule();
        }

        private static void PersistAndSchedule()
        {
            SaveReminders();
            ScheduleReminders();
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
