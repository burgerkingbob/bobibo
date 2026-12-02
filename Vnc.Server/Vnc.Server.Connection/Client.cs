using System.Net;
using System.Net.Sockets;
using Vnc.Common.Connection;
using Vnc.Common.Connection.Messages;
using Vnc.Server.Forms;
using Vnc.Server.Handlers;
using Vnc.Server.ReverseProxy;

namespace Vnc.Server.Connection;

public sealed class Client : IDisposable
{
    private readonly TcpClient _tcpClient;
    private readonly MessageTransport _transport;
    private readonly MessageProcessor _messageProcessor;
    private readonly IServerEvents _events;

    public Client(TcpClient tcpClient, IServerEvents events)
    {
        _tcpClient = tcpClient;
        _events = events;
        _transport = new MessageTransport(tcpClient);
        _messageProcessor = new MessageProcessor(events);
        IpAddress = ((IPEndPoint)tcpClient.Client.RemoteEndPoint!).Address.ToString();
    }

    public string IpAddress { get; }

    public string? Username { get; set; }

    public Frm_HiddenDesktop? HiddenDesktop { get; set; }

    public Frm_Monitors? Monitors { get; set; }

    public SocksServer? SocksServer { get; set; }

    public async Task ReceiveAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _transport.ReceiveAsync(message => _messageProcessor.ExecuteAsync(this, message), cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Client connection error: {exception.Message}");
        }
        finally
        {
            Dispose();
        }
    }

    public Task SendMessageAsync<T>(T message, CancellationToken cancellationToken = default) where T : IMessage
    {
        return _transport.SendAsync(message, cancellationToken);
    }

    public Task SendMessageAsync<T>(CancellationToken cancellationToken = default) where T : IMessage, new()
    {
        return SendMessageAsync(new T(), cancellationToken);
    }

    public void Dispose()
    {
        _transport.Dispose();
        _tcpClient.Dispose();
        _events.DeleteClientFromListView(this);
    }
}
