using System.IO.Pipes;
using DeviceControl.Shared;

namespace DeviceControl.Tests
{
    public class PipeServerTests
    {
        [Fact]
        public async Task ClientReadsAndUpdatesPropertiesAcrossReconnects()
        {
            string pipeName = "ConsoleApp1.Control.Test." + Guid.NewGuid().ToString("N");
            var store = new MemoryProperties();
            await using var server = new DeviceControlServer(store, pipeName);
            using var shutdown = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            Task serverTask = server.RunAsync(shutdown.Token);
            await server.Listening.WaitAsync(shutdown.Token);

            await using (var first = new DeviceControlClient(pipeName, TimeSpan.FromSeconds(5)))
            {
                ControlResponse initial = await first.GetAsync(shutdown.Token);
                Assert.True(initial.Ok, initial.Error);
                Assert.Equal(120, initial.State!.MyTaskDelay);

                ControlResponse updated = await first.SetAsync(DevicePropertyNames.WhileSpeed, "4", shutdown.Token);
                Assert.True(updated.Ok, updated.Error);
                Assert.Equal(4, updated.State!.WhileSpeed);

                ControlResponse rejected = await first.SetAsync(DevicePropertyNames.FloatSpeed, "abc", shutdown.Token);
                Assert.False(rejected.Ok);
                Assert.Equal(10, rejected.State!.FloatSpeed);
                Assert.Equal(4, store.Snapshot.WhileSpeed);
            }

            await using var second = new DeviceControlClient(pipeName, TimeSpan.FromSeconds(5));
            ControlResponse afterRestart = await second.GetAsync(shutdown.Token);
            Assert.True(afterRestart.Ok, afterRestart.Error);
            Assert.Equal(4, afterRestart.State!.WhileSpeed);

            shutdown.Cancel();
            await serverTask.WaitAsync(TimeSpan.FromSeconds(5));
        }

        [Fact]
        public async Task ClientReportsNotRunningWhenTheServerIsDown()
        {
            string pipeName = "ConsoleApp1.Control.Missing." + Guid.NewGuid().ToString("N");
            await using var client = new DeviceControlClient(pipeName, TimeSpan.FromMilliseconds(300));
            ControlResponse response = await client.GetAsync(CancellationToken.None);
            Assert.False(response.Ok);
            Assert.Contains("not running", response.Error, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task BadFrameDoesNotStopTheServer()
        {
            string pipeName = "ConsoleApp1.Control.Bad." + Guid.NewGuid().ToString("N");
            var store = new MemoryProperties();
            await using var server = new DeviceControlServer(store, pipeName);
            using var shutdown = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            Task serverTask = server.RunAsync(shutdown.Token);
            await server.Listening.WaitAsync(shutdown.Token);

            using (var bad = new NamedPipeClientStream(".", pipeName, PipeDirection.InOut, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly))
            {
                await bad.ConnectAsync(shutdown.Token);
                await bad.WriteAsync(new byte[] { 0xFF, 0xFF, 0xFF, 0x7F }, shutdown.Token);
                await bad.FlushAsync(shutdown.Token);
            }

            await using var client = new DeviceControlClient(pipeName, TimeSpan.FromSeconds(2));
            ControlResponse response = new() { Ok = false, Error = "not attempted" };
            for (int attempt = 0; attempt < 8 && !response.Ok; attempt++)
            {
                response = await client.GetAsync(shutdown.Token);
                if (!response.Ok)
                {
                    await Task.Delay(150, shutdown.Token);
                }
            }

            Assert.True(response.Ok, response.Error);

            shutdown.Cancel();
            await serverTask.WaitAsync(TimeSpan.FromSeconds(5));
        }

        private sealed class MemoryProperties : IDeviceProperties
        {
            public PropertySnapshot Snapshot { get; } = new();

            public PropertySnapshot Read() => Snapshot.Clone();

            public void Apply(string propertyName, string canonicalValue)
            {
                Snapshot.ApplyCanonical(propertyName, canonicalValue);
            }
        }
    }
}
