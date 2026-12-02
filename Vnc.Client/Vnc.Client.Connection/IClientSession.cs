using Vnc.Common.Connection.Messages;

namespace Vnc.Client.Connection;

public interface IClientSession
{
    bool IsConnected { get; }

    Task SendMessageAsync<T>(T message, CancellationToken cancellationToken = default) where T : IMessage;

    Task ReportStatusAsync(string message, bool isError = false);

    void RemoveReverseProxyClient(int connectionId);
}
