namespace Vnc.Common.Connection.Messages.Requests;

public class DoStartChromiumRequest : IMessage
{
	public bool IsChrome { get; set; }

	public bool IsEdge { get; set; }

	public bool WithProfile { get; set; }

	public bool WithEdgeProfile { get; set; }

	public string Name { get; set; } = string.Empty;
}
