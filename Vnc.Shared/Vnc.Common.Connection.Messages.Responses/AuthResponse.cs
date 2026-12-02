#nullable disable

namespace Vnc.Common.Connection.Messages.Responses;

public class AuthResponse : IMessage
{
	public string Username { get; set; }

	public string Architecture { get; set; }

	public string Processname { get; set; }
}
