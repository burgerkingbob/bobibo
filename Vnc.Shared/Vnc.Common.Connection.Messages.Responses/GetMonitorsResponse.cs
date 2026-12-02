#nullable disable

using Monitor = Vnc.Common.Models.Monitor;

namespace Vnc.Common.Connection.Messages.Responses;

public class GetMonitorsResponse : IMessage
{
	public Monitor[] Monitors { get; set; }

	public GetMonitorsResponse(Monitor[] Monitors)
	{
		this.Monitors = Monitors;
	}

	public GetMonitorsResponse()
	{
	}
}
