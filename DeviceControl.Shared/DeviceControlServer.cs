using System.IO.Pipes;
using System.Text.Json;

namespace DeviceControl.Shared
{
    public sealed class DeviceControlServer : IAsyncDisposable
    {
        private readonly IDeviceProperties _properties;
        private readonly string _pipeName;
        private readonly TaskCompletionSource _listening = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private int _listeningSet;

        public DeviceControlServer(IDeviceProperties properties, string? pipeName = null)
        {
            _properties = properties ?? throw new ArgumentNullException(nameof(properties));
            _pipeName = string.IsNullOrWhiteSpace(pipeName) ? DeviceControlProtocol.PipeName : pipeName.Trim();
        }

        public string PipeName => _pipeName;

        public Task Listening => _listening.Task;

        public async Task RunAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                NamedPipeServerStream? server = null;
                try
                {
                    server = CreateServer();
                    if (Interlocked.Exchange(ref _listeningSet, 1) == 0)
                    {
                        Console.WriteLine("Control pipe listening as " + _pipeName);
                        _listening.TrySetResult();
                    }

                    await server.WaitForConnectionAsync(cancellationToken).ConfigureAwait(false);
                    Console.WriteLine("Control pipe client connected.");
                    await HandleConnectionAsync(server, cancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    if (Volatile.Read(ref _listeningSet) == 0)
                    {
                        _listening.TrySetException(ex);
                    }

                    Console.WriteLine("Control pipe: " + ex.Message);
                    try
                    {
                        await Task.Delay(500, cancellationToken).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                }
                finally
                {
                    if (server != null)
                    {
                        await server.DisposeAsync().ConfigureAwait(false);
                    }
                }
            }

            _listening.TrySetCanceled(cancellationToken);
        }

        public async ValueTask DisposeAsync()
        {
            _listening.TrySetCanceled();
            await Task.CompletedTask;
        }

        public static ControlResponse Dispatch(IDeviceProperties properties, ControlRequest? request)
        {
            if (properties == null)
            {
                return new ControlResponse { Ok = false, Error = "Device properties are unavailable." };
            }

            if (request == null || string.IsNullOrWhiteSpace(request.Op))
            {
                return Fail(properties, "Missing op. Use get or set.");
            }

            string op = request.Op.Trim();
            if (op.Equals("get", StringComparison.OrdinalIgnoreCase) || op.Equals("ping", StringComparison.OrdinalIgnoreCase))
            {
                return Ok(properties);
            }

            if (!op.Equals("set", StringComparison.OrdinalIgnoreCase))
            {
                return Fail(properties, "Unknown op '" + request.Op + "'. Use get or set.");
            }

            if (string.IsNullOrWhiteSpace(request.Property))
            {
                return Fail(properties, "Missing property name.");
            }

            if (!DevicePropertyValidator.TryCanonicalize(request.Property, request.Value, out string canonical, out string error))
            {
                return Fail(properties, error);
            }

            try
            {
                properties.Apply(request.Property.Trim(), canonical);
            }
            catch (Exception ex)
            {
                return Fail(properties, ex.Message);
            }

            return Ok(properties);
        }

        private async Task HandleConnectionAsync(NamedPipeServerStream server, CancellationToken cancellationToken)
        {
            try
            {
                while (!cancellationToken.IsCancellationRequested && server.IsConnected)
                {
                    ControlRequest? request;
                    try
                    {
                        request = await PipeFraming.ReadJsonAsync<ControlRequest>(server, cancellationToken).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                    {
                        break;
                    }
                    catch (EndOfStreamException)
                    {
                        break;
                    }
                    catch (InvalidDataException ex)
                    {
                        Console.WriteLine("Control pipe rejected a message: " + ex.Message);
                        break;
                    }
                    catch (JsonException ex)
                    {
                        await WriteResponseAsync(server, Fail(_properties, "Invalid message: " + ex.Message), cancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    ControlResponse response;
                    try
                    {
                        response = Dispatch(_properties, request);
                    }
                    catch (Exception ex)
                    {
                        response = Fail(_properties, ex.Message);
                    }

                    await WriteResponseAsync(server, response, cancellationToken).ConfigureAwait(false);
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
            }
            catch (EndOfStreamException)
            {
            }
            catch (IOException ex)
            {
                Console.WriteLine("Control pipe client disconnected: " + ex.Message);
            }

            Console.WriteLine("Control pipe client disconnected.");
        }

        private static async Task WriteResponseAsync(Stream stream, ControlResponse response, CancellationToken cancellationToken)
        {
            await PipeFraming.WriteJsonAsync(stream, response, cancellationToken).ConfigureAwait(false);
        }

        private NamedPipeServerStream CreateServer()
        {
            return new NamedPipeServerStream(
                _pipeName,
                PipeDirection.InOut,
                1,
                PipeTransmissionMode.Byte,
                PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
        }

        private static ControlResponse Ok(IDeviceProperties properties)
        {
            return new ControlResponse { Ok = true, State = SafeRead(properties) };
        }

        private static ControlResponse Fail(IDeviceProperties properties, string error)
        {
            return new ControlResponse { Ok = false, Error = error, State = SafeRead(properties) };
        }

        private static PropertySnapshot? SafeRead(IDeviceProperties properties)
        {
            try
            {
                return properties.Read();
            }
            catch
            {
                return null;
            }
        }
    }
}
