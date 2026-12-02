#nullable disable

namespace Vnc.Common.Connection.Messages.Requests;

public class KillProcessRequest : IMessage
{
	public string Name { get; set; }
}
