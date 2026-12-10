using System.Globalization;
using System.Text.Json.Serialization;

namespace DeviceControl.Shared
{
    public sealed class PropertySnapshot
    {
        [JsonPropertyName(DevicePropertyNames.EnableEmailAlerts)]
        public bool EnableEmailAlerts { get; set; } = true;

        [JsonPropertyName(DevicePropertyNames.FloatSpeed)]
        public double FloatSpeed { get; set; } = 10;

        [JsonPropertyName(DevicePropertyNames.WhileSpeed)]
        public int WhileSpeed { get; set; } = 1;

        [JsonPropertyName(DevicePropertyNames.MyTaskDelay)]
        public double MyTaskDelay { get; set; } = 120;

        [JsonPropertyName(DevicePropertyNames.BtnToggleLowIsChecked)]
        public bool BtnToggleLowIsChecked { get; set; }

        [JsonPropertyName(DevicePropertyNames.BtnToggleMiddleIsChecked)]
        public bool BtnToggleMiddleIsChecked { get; set; }

        [JsonPropertyName(DevicePropertyNames.BtnToggleHighIsChecked)]
        public bool BtnToggleHighIsChecked { get; set; }

        [JsonPropertyName(DevicePropertyNames.FloatSwitchEmailMsg)]
        public string FloatSwitchEmailMsg { get; set; } = "";

        [JsonPropertyName(DevicePropertyNames.TextBlockString)]
        public string TextBlockString { get; set; } = "";

        public PropertySnapshot Clone()
        {
            return new PropertySnapshot
            {
                EnableEmailAlerts = EnableEmailAlerts,
                FloatSpeed = FloatSpeed,
                WhileSpeed = WhileSpeed,
                MyTaskDelay = MyTaskDelay,
                BtnToggleLowIsChecked = BtnToggleLowIsChecked,
                BtnToggleMiddleIsChecked = BtnToggleMiddleIsChecked,
                BtnToggleHighIsChecked = BtnToggleHighIsChecked,
                FloatSwitchEmailMsg = FloatSwitchEmailMsg ?? "",
                TextBlockString = TextBlockString ?? ""
            };
        }

        public string Format(string propertyName)
        {
            switch (DevicePropertyNames.Canonical(propertyName))
            {
                case DevicePropertyNames.EnableEmailAlerts:
                    return EnableEmailAlerts ? "true" : "false";
                case DevicePropertyNames.FloatSpeed:
                    return FloatSpeed.ToString("0.###", CultureInfo.InvariantCulture);
                case DevicePropertyNames.WhileSpeed:
                    return WhileSpeed.ToString(CultureInfo.InvariantCulture);
                case DevicePropertyNames.MyTaskDelay:
                    return MyTaskDelay.ToString("0.###", CultureInfo.InvariantCulture);
                case DevicePropertyNames.BtnToggleLowIsChecked:
                    return BtnToggleLowIsChecked ? "true" : "false";
                case DevicePropertyNames.BtnToggleMiddleIsChecked:
                    return BtnToggleMiddleIsChecked ? "true" : "false";
                case DevicePropertyNames.BtnToggleHighIsChecked:
                    return BtnToggleHighIsChecked ? "true" : "false";
                case DevicePropertyNames.FloatSwitchEmailMsg:
                    return string.IsNullOrEmpty(FloatSwitchEmailMsg) ? "(empty)" : FloatSwitchEmailMsg;
                case DevicePropertyNames.TextBlockString:
                    return string.IsNullOrEmpty(TextBlockString) ? "(empty)" : TextBlockString;
                default:
                    return "";
            }
        }

        public void ApplyCanonical(string propertyName, string canonicalValue)
        {
            switch (DevicePropertyNames.Canonical(propertyName))
            {
                case DevicePropertyNames.EnableEmailAlerts:
                    EnableEmailAlerts = canonicalValue == "true";
                    break;
                case DevicePropertyNames.FloatSpeed:
                    FloatSpeed = double.Parse(canonicalValue, CultureInfo.InvariantCulture);
                    break;
                case DevicePropertyNames.WhileSpeed:
                    WhileSpeed = int.Parse(canonicalValue, CultureInfo.InvariantCulture);
                    break;
                case DevicePropertyNames.MyTaskDelay:
                    MyTaskDelay = double.Parse(canonicalValue, CultureInfo.InvariantCulture);
                    break;
                case DevicePropertyNames.BtnToggleLowIsChecked:
                    BtnToggleLowIsChecked = canonicalValue == "true";
                    break;
                case DevicePropertyNames.BtnToggleMiddleIsChecked:
                    BtnToggleMiddleIsChecked = canonicalValue == "true";
                    break;
                case DevicePropertyNames.BtnToggleHighIsChecked:
                    BtnToggleHighIsChecked = canonicalValue == "true";
                    break;
                case DevicePropertyNames.FloatSwitchEmailMsg:
                    FloatSwitchEmailMsg = canonicalValue ?? "";
                    break;
                case DevicePropertyNames.TextBlockString:
                    TextBlockString = canonicalValue ?? "";
                    break;
                default:
                    throw new InvalidOperationException("Unknown property '" + propertyName + "'.");
            }
        }
    }
}
