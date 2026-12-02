#nullable disable

namespace Vnc.Common.Connection.Messages.Responses;

public class GetClipboardResponse : IMessage
{
	public string Text { get; set; }
}
