using System.Net.Sockets;
using Vnc.Client.Connection;
using Vnc.Common.Connection.Messages.Requests;
using Vnc.Common.Connection.Messages.Responses;

namespace Vnc.Client.ReverseProxy;

public sealed class ReverseProxyClient : IDisposable
{
    private const int BufferSize = 8192;
    private readonly ReverseProxyConnectRequest _request;
    private readonly IClientSession _session;
    private readonly TcpClient _tcpClient = new();
    private NetworkStream? _stream;
    private int _disconnectSent;

    public ReverseProxyClient(ReverseProxyConnectRequest request, IClientSession session)
    {
        _request = request;
        _session = session;
    }

    public int ConnectionId => _request.ConnectionId;

    public async Task StartAsync()
    {
        var response = new ReverseProxyConnectResponse { ConnectionId = ConnectionId };
        try
        {
            await _tcpClient.ConnectAsync(_request.Host, _request.Port);
            _stream = _tcpClient.GetStream();
            response.IsConnected = true;
            _ = ReceiveAsync();
        }
        catch
        {
            response.IsConnected = false;
            Disconnect();
        }

        await _session.SendMessageAsync(response);
    }

    public async Task SendAsync(byte[] bytes)
    {
        try
        {
            if (_stream == null)
            {
                throw new InvalidOperationException("The reverse proxy is not connected.");
            }

            await _stream.WriteAsync(bytes, 0, bytes.Length);
        }
        catch
        {
            await DisconnectAsync();
        }
    }

    public void Disconnect()
    {
        _stream?.Dispose();
        _tcpClient.Close();
        _session.RemoveReverseProxyClient(ConnectionId);
    }

    public void Dispose()
    {
        Disconnect();
    }

    private async Task ReceiveAsync()
    {
        byte[] buffer = new byte[BufferSize];
        try
        {
            while (_stream != null)
            {
                int read = await _stream.ReadAsync(buffer, 0, buffer.Length);
                if (read <= 0)
                {
                    break;
                }

                byte[] data = new byte[read];
                Array.Copy(buffer, data, read);
                await _session.SendMessageAsync(new ReverseProxyData
                {
                    ConnectionId = ConnectionId,
                    Data = data
                });
            }
        }
        catch
        {
        }

        await DisconnectAsync();
    }

    private async Task DisconnectAsync()
    {
        try
        {
            if (Interlocked.Exchange(ref _disconnectSent, 1) == 0)
            {
                await _session.SendMessageAsync(new ReverseProxyDisconnect { ConnectionId = ConnectionId });
            }
        }
        finally
        {
            Disconnect();
        }
    }
}
