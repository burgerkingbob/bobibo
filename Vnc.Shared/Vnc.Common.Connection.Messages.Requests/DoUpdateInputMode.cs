namespace Vnc.Common.Connection.Messages.Requests;

public class DoUpdateInputMode : IMessage
{
	public bool IsLegacy { get; set; }
}
