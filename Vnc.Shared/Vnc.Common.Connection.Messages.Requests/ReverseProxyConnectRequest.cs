#nullable disable

namespace Vnc.Common.Connection.Messages.Requests;

public class ReverseProxyConnectRequest : IMessage
{
	public string Host { get; set; }

	public int Port { get; set; }

	public int ConnectionId { get; set; }
}
