namespace EyeGuard
{
    public static class TimeHelper
    {
        public static int MinutesToMilliseconds(int minutes)
        {
            return minutes * 60 * 1000;
        }

        public static int SecondsToMilliseconds(int seconds)
        {
            return seconds * 1000;
        }

        public static int MinutesToSeconds(int minutes)
        {
            return minutes * 60;
        }
    }
}