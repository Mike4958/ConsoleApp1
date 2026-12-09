using System.Text.Json;

namespace DeviceControl.Shared
{
    public static class PipeFraming
    {
        public static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = false
        };

        public static async Task WriteJsonAsync<T>(Stream stream, T value, CancellationToken cancellationToken)
        {
            byte[] payload = JsonSerializer.SerializeToUtf8Bytes(value, JsonOptions);
            if (payload.Length > DeviceControlProtocol.MaxPayloadBytes)
            {
                throw new InvalidOperationException("Control message is too large.");
            }

            byte[] header = new byte[4];
            header[0] = (byte)payload.Length;
            header[1] = (byte)(payload.Length >> 8);
            header[2] = (byte)(payload.Length >> 16);
            header[3] = (byte)(payload.Length >> 24);
            await stream.WriteAsync(header, cancellationToken).ConfigureAwait(false);
            await stream.WriteAsync(payload, cancellationToken).ConfigureAwait(false);
            await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
        }

        public static async Task<T?> ReadJsonAsync<T>(Stream stream, CancellationToken cancellationToken)
        {
            byte[] header = new byte[4];
            await ReadExactAsync(stream, header, cancellationToken).ConfigureAwait(false);
            int length = header[0] | (header[1] << 8) | (header[2] << 16) | (header[3] << 24);
            if (length <= 0 || length > DeviceControlProtocol.MaxPayloadBytes)
            {
                throw new InvalidDataException("Invalid control message length.");
            }

            byte[] payload = new byte[length];
            await ReadExactAsync(stream, payload, cancellationToken).ConfigureAwait(false);
            return JsonSerializer.Deserialize<T>(payload, JsonOptions);
        }

        public static async Task ReadExactAsync(Stream stream, Memory<byte> buffer, CancellationToken cancellationToken)
        {
            int readTotal = 0;
            while (readTotal < buffer.Length)
            {
                int read = await stream.ReadAsync(buffer.Slice(readTotal), cancellationToken).ConfigureAwait(false);
                if (read == 0)
                {
                    throw new EndOfStreamException("Control pipe closed.");
                }

                readTotal += read;
            }
        }
    }
}
