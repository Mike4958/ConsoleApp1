namespace DeviceControl.Shared
{
    public static class LoopTiming
    {
        public static TimeSpan DelayForSeconds(double seconds)
        {
            if (double.IsNaN(seconds) || double.IsInfinity(seconds) || seconds < DevicePropertyValidator.MinFloatSpeed)
            {
                seconds = DevicePropertyValidator.MinFloatSpeed;
            }

            double maxSeconds = (int.MaxValue - 1) / 1000d;
            if (seconds > maxSeconds)
            {
                seconds = maxSeconds;
            }

            return TimeSpan.FromSeconds(seconds);
        }
    }
}
