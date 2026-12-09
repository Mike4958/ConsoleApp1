using DeviceControl.Shared;

namespace DeviceControl.Tests
{
    public class ProtocolTests
    {
        [Theory]
        [InlineData("true", true)]
        [InlineData(" YES ", true)]
        [InlineData("on", true)]
        [InlineData("1", true)]
        [InlineData("false", false)]
        [InlineData("No", false)]
        [InlineData("off", false)]
        [InlineData("0", false)]
        public void BoolValuesAcceptCommonWords(string raw, bool expected)
        {
            Assert.True(DevicePropertyValidator.TryParseBool(raw, out bool value));
            Assert.Equal(expected, value);
        }

        [Theory]
        [InlineData("maybe")]
        [InlineData("")]
        [InlineData("2")]
        public void BoolValuesRejectGarbage(string raw)
        {
            Assert.False(DevicePropertyValidator.TryParseBool(raw, out _));
        }

        [Fact]
        public void WhileSpeedRejectsZeroFractionsAndText()
        {
            Assert.False(DevicePropertyValidator.TryCanonicalize(DevicePropertyNames.WhileSpeed, "0", out _, out string zero));
            Assert.Contains("whole number", zero);
            Assert.False(DevicePropertyValidator.TryCanonicalize(DevicePropertyNames.WhileSpeed, "1.5", out _, out _));
            Assert.False(DevicePropertyValidator.TryCanonicalize(DevicePropertyNames.WhileSpeed, "abc", out _, out _));
            Assert.False(DevicePropertyValidator.TryCanonicalize(DevicePropertyNames.WhileSpeed, "3601", out _, out _));
            Assert.True(DevicePropertyValidator.TryCanonicalize(DevicePropertyNames.WhileSpeed, " 4 ", out string canonical, out string error));
            Assert.Equal("", error);
            Assert.Equal("4", canonical);
        }

        [Fact]
        public void FloatSpeedAndTaskDelayStayInRange()
        {
            Assert.True(DevicePropertyValidator.TryCanonicalize(DevicePropertyNames.FloatSpeed, "0.05", out string slow, out _));
            Assert.Equal("0.05", slow);
            Assert.False(DevicePropertyValidator.TryCanonicalize(DevicePropertyNames.FloatSpeed, "0", out _, out _));
            Assert.True(DevicePropertyValidator.TryCanonicalize(DevicePropertyNames.MyTaskDelay, "30.5", out string delay, out _));
            Assert.Equal("30.5", delay);
            Assert.False(DevicePropertyValidator.TryCanonicalize(DevicePropertyNames.MyTaskDelay, "-2", out _, out _));
        }

        [Fact]
        public void TextAllowsEmptyAndRejectsOverlongInput()
        {
            Assert.True(DevicePropertyValidator.TryCanonicalize(DevicePropertyNames.TextBlockString, "  ", out string cleared, out _));
            Assert.Equal("", cleared);
            Assert.True(DevicePropertyValidator.TryCanonicalize(DevicePropertyNames.FloatSwitchEmailMsg, "pump check", out string subject, out _));
            Assert.Equal("pump check", subject);
            Assert.False(DevicePropertyValidator.TryCanonicalize(DevicePropertyNames.TextBlockString, new string('x', 501), out _, out string error));
            Assert.Contains("500", error);
        }

        [Fact]
        public void UnknownPropertyDoesNotThrow()
        {
            Assert.False(DevicePropertyValidator.TryCanonicalize("NotAProperty", "1", out _, out string error));
            Assert.Contains("Unknown property", error);
        }

        [Fact]
        public void NamesMatchIgnoringCase()
        {
            Assert.Equal(DevicePropertyNames.BtnToggleLowIsChecked, DevicePropertyNames.Canonical("BTNTOGGLELOWISCHECKED"));
        }

        [Fact]
        public void DelayClampStopsBusyLoopsAndOverflow()
        {
            Assert.Equal(TimeSpan.FromSeconds(0.05), LoopTiming.DelayForSeconds(0));
            Assert.Equal(TimeSpan.FromSeconds(0.05), LoopTiming.DelayForSeconds(-4));
            Assert.Equal(TimeSpan.FromSeconds(0.05), LoopTiming.DelayForSeconds(double.NaN));
            Assert.Equal(TimeSpan.FromSeconds(10), LoopTiming.DelayForSeconds(10));
            Assert.True(LoopTiming.DelayForSeconds(double.PositiveInfinity) < TimeSpan.FromMilliseconds(int.MaxValue));
        }

        [Fact]
        public async Task FramingRoundTripsARequest()
        {
            using var stream = new MemoryStream();
            var request = new ControlRequest { Op = "set", Property = DevicePropertyNames.WhileSpeed, Value = "4" };
            await PipeFraming.WriteJsonAsync(stream, request, CancellationToken.None);
            stream.Position = 0;
            ControlRequest? read = await PipeFraming.ReadJsonAsync<ControlRequest>(stream, CancellationToken.None);
            Assert.NotNull(read);
            Assert.Equal("set", read!.Op);
            Assert.Equal(DevicePropertyNames.WhileSpeed, read.Property);
            Assert.Equal("4", read.Value);
        }

        [Fact]
        public async Task FramingRejectsAHugeLengthWithoutAllocatingTheBuffer()
        {
            using var stream = new MemoryStream(new byte[] { 0xFF, 0xFF, 0xFF, 0x7F });
            await Assert.ThrowsAsync<InvalidDataException>(() => PipeFraming.ReadJsonAsync<ControlRequest>(stream, CancellationToken.None));
        }

        [Fact]
        public void DispatchRejectsBadValuesWithoutApplyingThem()
        {
            var store = new MemoryProperties();
            ControlResponse response = DeviceControlServer.Dispatch(store, new ControlRequest
            {
                Op = "set",
                Property = DevicePropertyNames.WhileSpeed,
                Value = "nope"
            });

            Assert.False(response.Ok);
            Assert.Equal(0, store.ApplyCount);
            Assert.NotNull(response.State);
            Assert.Equal(1, response.State!.WhileSpeed);
        }

        [Fact]
        public void DispatchAppliesAValidChange()
        {
            var store = new MemoryProperties();
            ControlResponse response = DeviceControlServer.Dispatch(store, new ControlRequest
            {
                Op = "set",
                Property = "enablEemailalerts",
                Value = "off"
            });

            Assert.True(response.Ok);
            Assert.False(store.Snapshot.EnableEmailAlerts);
            Assert.False(response.State!.EnableEmailAlerts);
        }

        private sealed class MemoryProperties : IDeviceProperties
        {
            public PropertySnapshot Snapshot { get; } = new();
            public int ApplyCount { get; private set; }

            public PropertySnapshot Read() => Snapshot.Clone();

            public void Apply(string propertyName, string canonicalValue)
            {
                ApplyCount++;
                Snapshot.ApplyCanonical(propertyName, canonicalValue);
            }
        }
    }
}
