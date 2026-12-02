using System;
using System.Diagnostics;
using Vnc.Common.Connection.Messages.Responses;

namespace Vnc.Client.Helper;

public static class UserInfoHelper
{
	public static AuthResponse GetAuthResponse()
	{
		return new AuthResponse
		{
			Username = Environment.UserName,
			Architecture = (Environment.Is64BitProcess ? "x64" : "x86"),
			Processname = Process.GetCurrentProcess().MainModule.ModuleName
		};
	}
}
