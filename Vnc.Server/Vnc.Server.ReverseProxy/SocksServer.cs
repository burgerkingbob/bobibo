using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using Vnc.Server.Connection;

namespace Vnc.Server.ReverseProxy;

public sealed class SocksServer : IDisposable
{
    private readonly TcpListener _tcpListener;
    private readonly ConcurrentDictionary<int, SocksClient> _socksClients = new();
    private readonly CancellationTokenSource _cancellationTokenSource = new();

    public SocksServer(int port, Client client)
    {
        _tcpListener = new TcpListener(IPAddress.Any, port);
        Client = client;
        Port = port;
        SocksServers.Add(this);
    }

    public static List<SocksServer> SocksServers { get; } = new();

    public Client Client { get; }

    public int Port { get; }

    public bool IsDisposed { get; private set; }

    public async Task StartListening()
    {
        _tcpListener.Start();
        CancellationToken cancellationToken = _cancellationTokenSource.Token;
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                TcpClient tcpClient = await _tcpListener.AcceptTcpClientAsync();
                var client = new SocksClient(tcpClient, Client, this);
                _socksClients[client.ConnectionId] = client;
                _ = client.Handle();
            }
        }
        catch (SocketException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (ObjectDisposedException) when (cancellationToken.IsCancellationRequested)
        {
        }
    }

    public void Stop()
    {
        Dispose();
    }

    public SocksClient? GetSocksClient(int connectionId)
    {
        _socksClients.TryGetValue(connectionId, out SocksClient? client);
        return client;
    }

    public void RemoveClient(int connectionId)
    {
        if (_socksClients.TryRemove(connectionId, out SocksClient? client))
        {
            client.Dispose();
        }
    }

    public void Dispose()
    {
        if (IsDisposed)
        {
            return;
        }

        IsDisposed = true;
        _cancellationTokenSource.Cancel();
        _tcpListener.Stop();
        foreach (int connectionId in _socksClients.Keys)
        {
            RemoveClient(connectionId);
        }

        SocksServers.Remove(this);
        _cancellationTokenSource.Dispose();
        GC.SuppressFinalize(this);
    }
}
