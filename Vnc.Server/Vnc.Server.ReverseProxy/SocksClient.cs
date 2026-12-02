using System.Net;
using System.Net.Sockets;
using System.Text;
using Vnc.Common.Connection.Messages.Requests;
using Vnc.Common.Connection.Messages.Responses;
using Vnc.Server.Connection;

namespace Vnc.Server.ReverseProxy;

public sealed class SocksClient : IDisposable
{
    private const byte Socks5Version = 5;
    private const byte NoAuthentication = 0;
    private const byte ConnectionRefused = 5;
    private const int BufferSize = 8192;
    private readonly TcpClient _tcpClient;
    private readonly NetworkStream _stream;
    private readonly Client _client;
    private readonly SocksServer _socksServer;
    private SocksRequest? _request;
    private int _disconnectSent;
    private bool _disposed;

    public SocksClient(TcpClient tcpClient, Client client, SocksServer server)
    {
        _tcpClient = tcpClient;
        _stream = tcpClient.GetStream();
        _client = client;
        _socksServer = server;
    }

    public int ConnectionId => _tcpClient.Client.Handle.ToInt32();

    public async Task Handle()
    {
        try
        {
            byte[] greeting = await ReadExactAsync(2);
            if (greeting[0] != Socks5Version)
            {
                return;
            }

            byte[] methods = await ReadExactAsync(greeting[1]);
            if (!methods.Contains(NoAuthentication))
            {
                return;
            }

            await _stream.WriteAsync(new[] { Socks5Version, NoAuthentication }, 0, 2);
            _request = await ReadRequestAsync();
            if (_request == null)
            {
                return;
            }

            await _client.SendMessageAsync(new ReverseProxyConnectRequest
            {
                ConnectionId = ConnectionId,
                Host = _request.Address.ToString(),
                Port = _request.Port
            });
        }
        catch
        {
            Dispose();
        }
        finally
        {
            if (_request == null)
            {
                Dispose();
                _socksServer.RemoveClient(ConnectionId);
            }
        }
    }

    public async Task SendAsync(byte[] bytes)
    {
        try
        {
            await _stream.WriteAsync(bytes, 0, bytes.Length);
        }
        catch
        {
            await DisconnectAsync();
        }
    }

    public async Task SendConnectionStatus(bool connected)
    {
        try
        {
            if (_request == null)
            {
                return;
            }

            byte[] response = connected ? CreateSuccessResponse(_request) : new byte[] { Socks5Version, ConnectionRefused, 0, 1, 0, 0, 0, 0, 0, 0 };
            await _stream.WriteAsync(response, 0, response.Length);
            if (connected)
            {
                _ = ReceiveAsync();
            }
            else
            {
                await DisconnectAsync();
            }
        }
        catch
        {
            await DisconnectAsync();
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _stream.Dispose();
        _tcpClient.Dispose();
        GC.SuppressFinalize(this);
    }

    private async Task<SocksRequest?> ReadRequestAsync()
    {
        byte[] header = await ReadExactAsync(4);
        if (header[0] != Socks5Version || header[1] != 1)
        {
            return null;
        }

        IPAddress? address = await ReadAddressAsync(header[3]);
        if (address == null)
        {
            return null;
        }

        byte[] portBytes = await ReadExactAsync(2);
        int port = (portBytes[0] << 8) | portBytes[1];
        return new SocksRequest { Address = address, Port = port };
    }

    private async Task<IPAddress?> ReadAddressAsync(byte addressType)
    {
        switch (addressType)
        {
            case 1:
                return new IPAddress(await ReadExactAsync(4));
            case 3:
                byte[] length = await ReadExactAsync(1);
                string domain = Encoding.ASCII.GetString(await ReadExactAsync(length[0]));
                return (await Dns.GetHostEntryAsync(domain)).AddressList[0];
            default:
                return null;
        }
    }

    private async Task ReceiveAsync()
    {
        byte[] buffer = new byte[BufferSize];
        try
        {
            while (true)
            {
                int read = await _stream.ReadAsync(buffer, 0, buffer.Length);
                if (read <= 0)
                {
                    break;
                }

                byte[] data = new byte[read];
                Array.Copy(buffer, data, read);
                await _client.SendMessageAsync(new ReverseProxyData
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
                await _client.SendMessageAsync(new ReverseProxyDisconnect { ConnectionId = ConnectionId });
            }
        }
        finally
        {
            _socksServer.RemoveClient(ConnectionId);
        }
    }

    private async Task<byte[]> ReadExactAsync(int count)
    {
        byte[] buffer = new byte[count];
        int offset = 0;
        while (offset < count)
        {
            int read = await _stream.ReadAsync(buffer, offset, count - offset);
            if (read == 0)
            {
                throw new EndOfStreamException();
            }

            offset += read;
        }

        return buffer;
    }

    private static byte[] CreateSuccessResponse(SocksRequest request)
    {
        byte[] address = request.Address.GetAddressBytes();
        return new[]
        {
            Socks5Version, (byte)0, (byte)0, (byte)1,
            address[0], address[1], address[2], address[3],
            (byte)(request.Port >> 8), (byte)request.Port
        };
    }

    private sealed class SocksRequest
    {
        public IPAddress Address { get; set; } = null!;

        public int Port { get; set; }
    }
}
