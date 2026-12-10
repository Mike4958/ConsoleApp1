namespace DeviceControl.Shared
{
    public static class DevicePropertyNames
    {
        public const string EnableEmailAlerts = "EnableEmailAlerts";
        public const string FloatSpeed = "FloatSpeed";
        public const string WhileSpeed = "WhileSpeed";
        public const string MyTaskDelay = "MyTaskDelay";
        public const string BtnToggleLowIsChecked = "btnToggleLowIsChecked";
        public const string BtnToggleMiddleIsChecked = "btnToggleMiddleIsChecked";
        public const string BtnToggleHighIsChecked = "btnToggleHighIsChecked";
        public const string FloatSwitchEmailMsg = "floatSwitchEmailMsg";
        public const string TextBlockString = "TextBlockString";

        public static readonly IReadOnlyList<string> All = new[]
        {
            EnableEmailAlerts,
            FloatSpeed,
            WhileSpeed,
            MyTaskDelay,
            BtnToggleLowIsChecked,
            BtnToggleMiddleIsChecked,
            BtnToggleHighIsChecked,
            FloatSwitchEmailMsg,
            TextBlockString
        };

        public static string? Canonical(string? propertyName)
        {
            if (string.IsNullOrWhiteSpace(propertyName))
            {
                return null;
            }

            string trimmed = propertyName.Trim();
            foreach (string candidate in All)
            {
                if (string.Equals(candidate, trimmed, StringComparison.OrdinalIgnoreCase))
                {
                    return candidate;
                }
            }

            return null;
        }

        public static bool IsText(string? propertyName)
        {
            string? canonical = Canonical(propertyName);
            return canonical == FloatSwitchEmailMsg || canonical == TextBlockString;
        }
    }
}
