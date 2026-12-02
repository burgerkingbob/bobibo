namespace Vnc.Common.Connection.Messages.Requests;

public class DoUpdateFramesModeRequest : IMessage
{
	public int Mode { get; set; }
}
