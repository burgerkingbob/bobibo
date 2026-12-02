#nullable disable

namespace Vnc.Common.Connection.Messages.Requests;

public class DoStartProgram : IMessage
{
	public string Name { get; set; }
}
