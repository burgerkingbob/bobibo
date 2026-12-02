#nullable disable

namespace Vnc.Common.Connection.Messages.Responses;

public class DesktopResponse : IMessage
{
	public byte[] ImageData { get; set; }

	public DesktopResponse(byte[] imageData)
	{
		ImageData = imageData;
	}

	public DesktopResponse()
	{
	}
}
