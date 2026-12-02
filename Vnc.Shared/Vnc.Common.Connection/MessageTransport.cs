using System.Net.Sockets;
using Vnc.Common.BinaryConverter;
using Vnc.Common.Connection.Messages;

namespace Vnc.Common.Connection;

public sealed class MessageTransport : IDisposable
{
    private readonly NetworkStream _stream;
    private readonly SemaphoreSlim _sendLock = new(1, 1);
    private bool _disposed;

    public MessageTransport(TcpClient client)
    {
        _stream = client.GetStream();
    }

    public async Task ReceiveAsync(Func<IMessage, Task> onMessage, CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            byte[] header = new byte[sizeof(int)];
            if (!await ReadExactAsync(header, cancellationToken).ConfigureAwait(false))
            {
                break;
            }

            int payloadLength = BitConverter.ToInt32(header, 0);
            if (payloadLength < 0)
            {
                throw new InvalidDataException("The message payload length cannot be negative.");
            }

            byte[] payload = new byte[payloadLength];
            if (payloadLength > 0 && !await ReadExactAsync(payload, cancellationToken).ConfigureAwait(false))
            {
                throw new EndOfStreamException("The connection ended during a message payload.");
            }

            var message = (IMessage)BinaryConverter.BinaryConverter.DeserializeObject(payload);
            await onMessage(message).ConfigureAwait(false);
        }
    }

    public async Task SendAsync<T>(T message, CancellationToken cancellationToken = default) where T : IMessage
    {
        byte[] payload = BinaryConverter.BinaryConverter.SerializeObject(message);
        byte[] header = BitConverter.GetBytes(payload.Length);

        await _sendLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await _stream.WriteAsync(header, 0, header.Length, cancellationToken).ConfigureAwait(false);
            await _stream.WriteAsync(payload, 0, payload.Length, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _sendLock.Release();
        }
    }

    private async Task<bool> ReadExactAsync(byte[] buffer, CancellationToken cancellationToken)
    {
        int offset = 0;
        while (offset < buffer.Length)
        {
            int read = await _stream.ReadAsync(buffer, offset, buffer.Length - offset, cancellationToken).ConfigureAwait(false);
            if (read == 0)
            {
                if (offset == 0)
                {
                    return false;
                }

                throw new EndOfStreamException("The connection ended during a message header.");
            }

            offset += read;
        }

        return true;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _stream.Dispose();
        _sendLock.Dispose();
    }
}
