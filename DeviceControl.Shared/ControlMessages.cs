namespace DeviceControl.Shared
{
    public static class DeviceControlProtocol
    {
        public const string PipeName = "ConsoleApp1.Control";
        public const int MaxPayloadBytes = 64 * 1024;
    }

    public sealed class ControlRequest
    {
        public string? Op { get; set; }
        public string? Property { get; set; }
        public string? Value { get; set; }
    }

    public sealed class ControlResponse
    {
        public bool Ok { get; set; }
        public string? Error { get; set; }
        public PropertySnapshot? State { get; set; }
    }

    public interface IDeviceProperties
    {
        PropertySnapshot Read();
        void Apply(string propertyName, string canonicalValue);
    }
}
