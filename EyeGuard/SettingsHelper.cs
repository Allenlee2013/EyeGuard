namespace EyeGuard
{
    public static class SettingsHelper
    {
        public static int WorkingMinutes
        {
            get { return Properties.Settings.Default.workingMinutes; }
            set { Properties.Settings.Default.workingMinutes = value; }
        }

        public static int RelaxMinutes
        {
            get { return Properties.Settings.Default.relaxMinutes; }
            set { Properties.Settings.Default.relaxMinutes = value; }
        }

        public static int DailyLimitHours
        {
            get { return Properties.Settings.Default.dailyLimitHours; }
            set { Properties.Settings.Default.dailyLimitHours = value; }
        }

        public static int DelayRelaxMinutes
        {
            get { return Properties.Settings.Default.delayRelaxMinutes; }
            set { Properties.Settings.Default.delayRelaxMinutes = value; }
        }

        public static bool ForceRelaxFlag
        {
            get { return Properties.Settings.Default.forceRestFlag; }
            set { Properties.Settings.Default.forceRestFlag = value; }
        }

        public static int WorkingSeconds
        {
            get { return TimeHelper.MinutesToSeconds(WorkingMinutes); }
        }
        public static int WorkingMilliseconds
        {
            get { return TimeHelper.MinutesToMilliseconds(WorkingMinutes); }
        }

        public static int RelaxSeconds
        {
            get { return TimeHelper.MinutesToSeconds(RelaxMinutes); }
        }

        public static int RelaxMilliseconds
        {
            get { return TimeHelper.MinutesToMilliseconds(RelaxMinutes); }
        }

        public static int DelayRelaxSeconds
        {
            get { return TimeHelper.MinutesToSeconds(DelayRelaxMinutes); }
        }

        public static int DelayRelaxMilliseconds
        {
            get { return TimeHelper.MinutesToMilliseconds(DelayRelaxMinutes); }
        }

        public static void Save()
        {
            Properties.Settings.Default.Save();
        }
    }
}