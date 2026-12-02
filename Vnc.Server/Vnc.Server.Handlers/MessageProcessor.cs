using System.Windows.Forms;
using Vnc.Common.Connection.Messages;
using Vnc.Common.Connection.Messages.Responses;
using Vnc.Common.Helpers;
using Vnc.Server.Connection;

namespace Vnc.Server.Handlers;

public sealed class MessageProcessor
{
    private readonly IServerEvents _events;

    public MessageProcessor(IServerEvents events)
    {
        _events = events;
    }

    public async Task ExecuteAsync(Client client, IMessage message)
    {
        switch (message)
        {
            case AuthResponse response:
                _events.AddClientToListView(client, response);
                break;
            case DesktopResponse response:
                UpdateControl(client.HiddenDesktop, form => form.picBox.UpdateImage(response.ImageData));
                break;
            case GetMonitorsResponse response:
                UpdateControl(client.Monitors, form => form.AddMonitors(response));
                break;
            case ReverseProxyConnectResponse response:
                if (client.SocksServer?.GetSocksClient(response.ConnectionId) is { } connectingClient)
                {
                    await connectingClient.SendConnectionStatus(response.IsConnected);
                }
                break;
            case ReverseProxyData response:
                if (client.SocksServer?.GetSocksClient(response.ConnectionId) is { } dataClient)
                {
                    await dataClient.SendAsync(response.Data);
                }
                break;
            case ReverseProxyDisconnect response:
                client.SocksServer?.RemoveClient(response.ConnectionId);
                break;
            case DoUpdateStatusResponse response:
                UpdateControl(client.HiddenDesktop, form => form.UpdateStatus(response.Message, response.IsError));
                break;
            case GetClipboardResponse response:
                WindowsClipboard.SetText(response.Text);
                break;
        }
    }

    private static void UpdateControl<TControl>(TControl? control, Action<TControl> update) where TControl : Control
    {
        if (control == null || control.IsDisposed || control.Disposing || !control.IsHandleCreated)
        {
            return;
        }

        if (control.InvokeRequired)
        {
            control.BeginInvoke(update, control);
        }
        else
        {
            update(control);
        }
    }
}
