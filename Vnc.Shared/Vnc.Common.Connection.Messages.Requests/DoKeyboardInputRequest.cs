namespace Vnc.Common.Connection.Messages.Requests;

public class DoKeyboardInputRequest : IMessage
{
	public int Msg { get; set; }

	public int Key { get; set; }

	public DoKeyboardInputRequest()
	{
	}

	public DoKeyboardInputRequest(int Msg, int Key)
	{
		this.Msg = Msg;
		this.Key = Key;
	}
}
