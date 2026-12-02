#nullable disable

namespace Vnc.Common.Connection.Messages.Requests;

public class DoSetClipboardRequest : IMessage
{
	public string Text { get; set; }
}
