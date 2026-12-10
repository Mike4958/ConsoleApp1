using System.Globalization;

namespace DeviceControl.Shared
{
    public static class DevicePropertyValidator
    {
        public const int MinWhileSpeed = 1;
        public const int MaxWhileSpeed = 3600;
        public const double MinFloatSpeed = 0.05;
        public const double MaxFloatSpeed = 3600;
        public const double MinMyTaskDelay = 1;
        public const double MaxMyTaskDelay = 86400;
        public const int MaxTextLength = 500;

        public static bool TryCanonicalize(string? propertyName, string? rawValue, out string canonicalValue, out string error)
        {
            canonicalValue = "";
            string? canonicalName = DevicePropertyNames.Canonical(propertyName);
            if (canonicalName == null)
            {
                error = "Unknown property '" + (propertyName ?? "") + "'.";
                return false;
            }

            string value = rawValue ?? "";
            switch (canonicalName)
            {
                case DevicePropertyNames.EnableEmailAlerts:
                case DevicePropertyNames.BtnToggleLowIsChecked:
                case DevicePropertyNames.BtnToggleMiddleIsChecked:
                case DevicePropertyNames.BtnToggleHighIsChecked:
                    if (!TryParseBool(value, out bool flag))
                    {
                        error = canonicalName + " must be true or false. yes/no, on/off, and 1/0 are also accepted.";
                        return false;
                    }

                    canonicalValue = flag ? "true" : "false";
                    error = "";
                    return true;

                case DevicePropertyNames.WhileSpeed:
                    if (!TryParseInt(value, out int whole) || whole < MinWhileSpeed || whole > MaxWhileSpeed)
                    {
                        error = "WhileSpeed must be a whole number from " + MinWhileSpeed + " to " + MaxWhileSpeed + ".";
                        return false;
                    }

                    canonicalValue = whole.ToString(CultureInfo.InvariantCulture);
                    error = "";
                    return true;

                case DevicePropertyNames.FloatSpeed:
                    if (!TryParseDouble(value, out double floatSpeed) || floatSpeed < MinFloatSpeed || floatSpeed > MaxFloatSpeed)
                    {
                        error = "FloatSpeed must be a number from " + MinFloatSpeed.ToString("0.##", CultureInfo.InvariantCulture) + " to " + MaxFloatSpeed + ".";
                        return false;
                    }

                    canonicalValue = floatSpeed.ToString("0.###", CultureInfo.InvariantCulture);
                    error = "";
                    return true;

                case DevicePropertyNames.MyTaskDelay:
                    if (!TryParseDouble(value, out double delay) || delay < MinMyTaskDelay || delay > MaxMyTaskDelay)
                    {
                        error = "MyTaskDelay must be a number of seconds from " + MinMyTaskDelay.ToString("0.##", CultureInfo.InvariantCulture) + " to " + MaxMyTaskDelay + ".";
                        return false;
                    }

                    canonicalValue = delay.ToString("0.###", CultureInfo.InvariantCulture);
                    error = "";
                    return true;

                case DevicePropertyNames.FloatSwitchEmailMsg:
                case DevicePropertyNames.TextBlockString:
                    string text = value.Trim();
                    if (text.Length > MaxTextLength)
                    {
                        error = canonicalName + " must be " + MaxTextLength + " characters or fewer.";
                        return false;
                    }

                    canonicalValue = text;
                    error = "";
                    return true;

                default:
                    error = "Unknown property '" + canonicalName + "'.";
                    return false;
            }
        }

        public static bool TryParseBool(string rawValue, out bool value)
        {
            string text = (rawValue ?? "").Trim();
            if (text.Equals("true", StringComparison.OrdinalIgnoreCase)
                || text.Equals("yes", StringComparison.OrdinalIgnoreCase)
                || text.Equals("on", StringComparison.OrdinalIgnoreCase)
                || text == "1")
            {
                value = true;
                return true;
            }

            if (text.Equals("false", StringComparison.OrdinalIgnoreCase)
                || text.Equals("no", StringComparison.OrdinalIgnoreCase)
                || text.Equals("off", StringComparison.OrdinalIgnoreCase)
                || text == "0")
            {
                value = false;
                return true;
            }

            value = false;
            return false;
        }

        private static bool TryParseInt(string rawValue, out int value)
        {
            string text = (rawValue ?? "").Trim();
            if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
            {
                return true;
            }

            return int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out value);
        }

        private static bool TryParseDouble(string rawValue, out double value)
        {
            string text = (rawValue ?? "").Trim();
            if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
            {
                return true;
            }

            return double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value);
        }
    }
}
