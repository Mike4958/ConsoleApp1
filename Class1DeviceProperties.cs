using DeviceControl.Shared;
using System;
using System.Globalization;

namespace ConsoleApp1
{
    internal sealed class Class1DeviceProperties : IDeviceProperties
    {
        private readonly Class1 _device;

        public Class1DeviceProperties(Class1 device)
        {
            _device = device ?? throw new ArgumentNullException(nameof(device));
        }

        public PropertySnapshot Read()
        {
            return new PropertySnapshot
            {
                EnableEmailAlerts = _device.EnableEmailAlerts,
                FloatSpeed = _device.FloatSpeed,
                WhileSpeed = _device.WhileSpeed,
                MyTaskDelay = _device.MyTaskDelay,
                BtnToggleLowIsChecked = _device.BtnToggleLowIsChecked,
                BtnToggleMiddleIsChecked = _device.BtnToggleMiddleIsChecked,
                BtnToggleHighIsChecked = _device.BtnToggleHighIsChecked,
                FloatSwitchEmailMsg = _device.FloatSwitchEmailMsg ?? "",
                TextBlockString = _device.TextBlockString ?? ""
            };
        }

        public void Apply(string propertyName, string canonicalValue)
        {
            string canonicalName = DevicePropertyNames.Canonical(propertyName);
            switch (canonicalName)
            {
                case DevicePropertyNames.EnableEmailAlerts:
                    _device.EnableEmailAlerts = canonicalValue == "true";
                    break;
                case DevicePropertyNames.FloatSpeed:
                    _device.FloatSpeed = double.Parse(canonicalValue, CultureInfo.InvariantCulture);
                    break;
                case DevicePropertyNames.WhileSpeed:
                    _device.WhileSpeed = int.Parse(canonicalValue, CultureInfo.InvariantCulture);
                    break;
                case DevicePropertyNames.MyTaskDelay:
                    _device.MyTaskDelay = double.Parse(canonicalValue, CultureInfo.InvariantCulture);
                    break;
                case DevicePropertyNames.BtnToggleLowIsChecked:
                    _device.BtnToggleLowIsChecked = canonicalValue == "true";
                    break;
                case DevicePropertyNames.BtnToggleMiddleIsChecked:
                    _device.BtnToggleMiddleIsChecked = canonicalValue == "true";
                    break;
                case DevicePropertyNames.BtnToggleHighIsChecked:
                    _device.BtnToggleHighIsChecked = canonicalValue == "true";
                    break;
                case DevicePropertyNames.FloatSwitchEmailMsg:
                    _device.FloatSwitchEmailMsg = canonicalValue ?? "";
                    break;
                case DevicePropertyNames.TextBlockString:
                    _device.TextBlockString = canonicalValue ?? "";
                    break;
                default:
                    throw new InvalidOperationException("Unknown property '" + propertyName + "'.");
            }

            Console.WriteLine("Control: " + canonicalName + " = " + canonicalValue);
        }
    }
}
