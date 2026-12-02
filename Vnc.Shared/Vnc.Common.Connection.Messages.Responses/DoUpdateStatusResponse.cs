#nullable disable

namespace Vnc.Common.Connection.Messages.Responses;

public class DoUpdateStatusResponse : IMessage
{
	public bool IsError { get; set; }

	public string Message { get; set; }
}
