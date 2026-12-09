using System.IO.Pipes;

namespace DeviceControl.Shared
{
    public sealed class DeviceControlClient : IAsyncDisposable
    {
        private readonly string _pipeName;
        private readonly TimeSpan _connectTimeout;
        private NamedPipeClientStream? _stream;

        public DeviceControlClient(string? pipeName = null, TimeSpan? connectTimeout = null)
        {
            _pipeName = string.IsNullOrWhiteSpace(pipeName) ? DeviceControlProtocol.PipeName : pipeName.Trim();
            _connectTimeout = connectTimeout ?? TimeSpan.FromSeconds(2);
        }

        public bool IsConnected => _stream != null && _stream.IsConnected;

        public Task<ControlResponse> GetAsync(CancellationToken cancellationToken)
        {
            return SendAsync(new ControlRequest { Op = "get" }, cancellationToken);
        }

        public Task<ControlResponse> SetAsync(string propertyName, string? value, CancellationToken cancellationToken)
        {
            return SendAsync(new ControlRequest { Op = "set", Property = propertyName, Value = value ?? "" }, cancellationToken);
        }

        public async ValueTask DisposeAsync()
        {
            await DisconnectAsync().ConfigureAwait(false);
        }

        private async Task<ControlResponse> SendAsync(ControlRequest request, CancellationToken cancellationToken)
        {
            Exception? lastError = null;
            for (int attempt = 1; attempt <= 5; attempt++)
            {
                try
                {
                    await EnsureConnectedAsync(cancellationToken).ConfigureAwait(false);
                    if (_stream == null)
                    {
                        return NotConnected(null);
                    }

                    await PipeFraming.WriteJsonAsync(_stream, request, cancellationToken).ConfigureAwait(false);
                    ControlResponse? response = await PipeFraming.ReadJsonAsync<ControlResponse>(_stream, cancellationToken).ConfigureAwait(false);
                    if (response == null)
                    {
                        Disconnect();
                        lastError = new IOException("Empty response.");
                    }
                    else
                    {
                        return response;
                    }
                }
                catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
                {
                    Disconnect();
                    return NotConnected(null);
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    Disconnect();
                    lastError = ex;
                }

                if (attempt < 5)
                {
                    try
                    {
                        await Task.Delay(100, cancellationToken).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException)
                    {
                        throw;
                    }
                }
            }

            return NotConnected(lastError?.Message);
        }

        private async Task EnsureConnectedAsync(CancellationToken cancellationToken)
        {
            if (_stream != null && _stream.IsConnected)
            {
                return;
            }

            Disconnect();
            var pipe = new NamedPipeClientStream(
                ".",
                _pipeName,
                PipeDirection.InOut,
                PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
            try
            {
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                timeout.CancelAfter(_connectTimeout);
                await pipe.ConnectAsync(timeout.Token).ConfigureAwait(false);
                _stream = pipe;
            }
            catch
            {
                await pipe.DisposeAsync().ConfigureAwait(false);
                throw;
            }
        }

        private void Disconnect()
        {
            NamedPipeClientStream? stream = _stream;
            _stream = null;
            if (stream == null)
            {
                return;
            }

            try
            {
                stream.Dispose();
            }
            catch (ObjectDisposedException)
            {
            }
        }

        private async Task DisconnectAsync()
        {
            NamedPipeClientStream? stream = _stream;
            _stream = null;
            if (stream != null)
            {
                await stream.DisposeAsync().ConfigureAwait(false);
            }
        }

        private static ControlResponse NotConnected(string? detail)
        {
            string error = "ConsoleApp1 is not running. Start it and refresh.";
            if (!string.IsNullOrWhiteSpace(detail))
            {
                error += " " + detail;
            }

            return new ControlResponse { Ok = false, Error = error };
        }
    }
}
