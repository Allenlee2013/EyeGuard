using System;

namespace EyeGuard
{
    [Serializable]
    public class ReminderItem
    {
        public string Message { get; set; }
        public DateTime RemindTime { get; set; }
        public bool IsEnabled { get; set; }

        public ReminderItem()
        {
        }

        public ReminderItem(string message, DateTime remindTime)
        {
            Message = message;
            RemindTime = remindTime;
            IsEnabled = true;
        }

        public override string ToString()
        {
            return $"{RemindTime:yyyy-MM-dd HH:mm:ss} - {Message}";
        }
    }
}
