namespace Vnc.Common.Connection.Messages.Responses;

public class ReverseProxyConnectResponse : IMessage
{
	public int ConnectionId { get; set; }

	public bool IsConnected { get; set; }
}
