using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using Vnc.Client.Helper;
using Vnc.Client.ReverseProxy;
using Vnc.Common.Connection;
using Vnc.Common.Connection.Messages;
using Vnc.Common.Connection.Messages.Responses;

namespace Vnc.Client.Connection;

public sealed class HvncClient : IClientSession, IDisposable
{
    private readonly IPAddress _address;
    private readonly int _port;
    private readonly Func<IMessage, Task> _onMessage;
    private readonly ConcurrentDictionary<int, ReverseProxyClient> _reverseProxyClients = new();
    private TcpClient? _tcpClient;
    private MessageTransport? _transport;

    public HvncClient(IPAddress address, int port, Func<IMessage, Task> onMessage)
    {
        _address = address;
        _port = port;
        _onMessage = onMessage;
    }

    public bool IsConnected => _tcpClient?.Connected == true && _transport != null;

    public async Task ConnectAsync(CancellationToken cancellationToken)
    {
        Disconnect();
        var tcpClient = new TcpClient
        {
            SendBufferSize = 1048576,
            ReceiveBufferSize = 1048576
        };

        try
        {
            await tcpClient.ConnectAsync(_address, _port).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();
            _tcpClient = tcpClient;
            _transport = new MessageTransport(tcpClient);
            await SendMessageAsync(UserInfoHelper.GetAuthResponse(), cancellationToken).ConfigureAwait(false);
            await _transport.ReceiveAsync(_onMessage, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            if (!ReferenceEquals(_tcpClient, tcpClient))
            {
                tcpClient.Dispose();
            }

            Disconnect();
        }
    }

    public Task SendMessageAsync<T>(T message, CancellationToken cancellationToken = default) where T : IMessage
    {
        MessageTransport transport = _transport ?? throw new InvalidOperationException("The client is not connected.");
        return transport.SendAsync(message, cancellationToken);
    }

    public Task SendMessageAsync<T>(CancellationToken cancellationToken = default) where T : IMessage, new()
    {
        return SendMessageAsync(new T(), cancellationToken);
    }

    public Task ReportStatusAsync(string message, bool isError = false)
    {
        return SendMessageAsync(new DoUpdateStatusResponse
        {
            Message = message,
            IsError = isError
        });
    }

    public void AddReverseProxyClient(ReverseProxyClient client)
    {
        _reverseProxyClients[client.ConnectionId] = client;
    }

    public ReverseProxyClient? GetReverseProxyClient(int connectionId)
    {
        _reverseProxyClients.TryGetValue(connectionId, out ReverseProxyClient? client);
        return client;
    }

    public void RemoveReverseProxyClient(int connectionId)
    {
        _reverseProxyClients.TryRemove(connectionId, out _);
    }

    public void Disconnect()
    {
        _transport?.Dispose();
        _transport = null;
        _tcpClient?.Dispose();
        _tcpClient = null;
    }

    public void Dispose()
    {
        Disconnect();
        foreach (ReverseProxyClient client in _reverseProxyClients.Values)
        {
            client.Dispose();
        }

        _reverseProxyClients.Clear();
    }
}
