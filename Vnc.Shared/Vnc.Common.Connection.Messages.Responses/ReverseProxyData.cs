#nullable disable

namespace Vnc.Common.Connection.Messages.Responses;

public class ReverseProxyData : IMessage
{
	public int ConnectionId { get; set; }

	public byte[] Data { get; set; }
}
