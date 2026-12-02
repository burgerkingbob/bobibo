namespace Vnc.Common.Connection.Messages.Responses;

public class ReverseProxyDisconnect : IMessage
{
	public int ConnectionId { get; set; }
}
