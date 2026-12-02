namespace Vnc.Common.Connection.Messages.Requests;

public class DoMouseInputRequest : IMessage
{
	public int Msg { get; set; }

	public int WParam { get; set; }

	public int X { get; set; }

	public int Y { get; set; }

	public DoMouseInputRequest(int Msg, int WParam, int X, int Y)
	{
		this.Msg = Msg;
		this.WParam = WParam;
		this.X = X;
		this.Y = Y;
	}

	public DoMouseInputRequest()
	{
	}
}
