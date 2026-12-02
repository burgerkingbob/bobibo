using System.Net;
using Vnc.Client.Connection;
using Vnc.Client.Hvnc;
using Vnc.Client.Native;
using Vnc.Common.BinaryConverter;
using Vnc.Common.Connection.Messages;

namespace Vnc.Client;

public sealed class ClientApplication
{
    private static readonly TimeSpan ReconnectDelay = TimeSpan.FromSeconds(5);
    private readonly CancellationTokenSource _cancellationTokenSource = new();
    private readonly MessageReader _messageReader;

    public ClientApplication(IPAddress address, int port)
    {
        Client = new HvncClient(address, port, ExecuteMessageAsync);
        HiddenDesktop = new HiddenDesktop(Client);
        _messageReader = new MessageReader(this);
    }

    public HvncClient Client { get; }

    public HiddenDesktop HiddenDesktop { get; }

    public async Task RunAsync()
    {
        CancellationToken cancellationToken = _cancellationTokenSource.Token;
        User32.SetProcessDPIAware();
        BinaryConverter.RegisterTypes(typeof(IMessage));

        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                await Client.ConnectAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                Console.WriteLine($"Connection error: {exception.Message}");
            }

            if (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(ReconnectDelay, cancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
    }

    public Task ReportStatusAsync(string message, bool isError = false)
    {
        return Client.ReportStatusAsync(message, isError);
    }

    public void Exit()
    {
        HiddenDesktop.Stop();
        _cancellationTokenSource.Cancel();
        Client.Disconnect();
    }

    private Task ExecuteMessageAsync(IMessage message)
    {
        return _messageReader.ExecuteAsync(message);
    }
}
