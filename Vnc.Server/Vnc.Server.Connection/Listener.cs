using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using Vnc.Server.Handlers;

namespace Vnc.Server.Connection;

public sealed class Listener : IDisposable
{
    private readonly TcpListener _listener;
    private readonly IServerEvents _events;
    private readonly CancellationTokenSource _cancellationTokenSource = new();
    private readonly ConcurrentDictionary<int, Client> _clients = new();
    private int _nextClientId;

    public Listener(IPAddress address, int port, IServerEvents events)
    {
        _listener = new TcpListener(address, port);
        _events = events;
    }

    public async Task StartListening()
    {
        _listener.Start();
        CancellationToken cancellationToken = _cancellationTokenSource.Token;
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                TcpClient tcpClient = await _listener.AcceptTcpClientAsync();
                var client = new Client(tcpClient, _events);
                int id = Interlocked.Increment(ref _nextClientId);
                _clients[id] = client;
                _ = ReceiveClientAsync(id, client, cancellationToken);
            }
        }
        catch (SocketException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (ObjectDisposedException) when (cancellationToken.IsCancellationRequested)
        {
        }
    }

    private async Task ReceiveClientAsync(int id, Client client, CancellationToken cancellationToken)
    {
        try
        {
            await client.ReceiveAsync(cancellationToken);
        }
        finally
        {
            _clients.TryRemove(id, out _);
        }
    }

    public void Dispose()
    {
        _cancellationTokenSource.Cancel();
        _listener.Stop();
        foreach (Client client in _clients.Values)
        {
            client.Dispose();
        }

        _clients.Clear();
        _cancellationTokenSource.Dispose();
    }
}
