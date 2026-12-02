using System;
using System.IO;

namespace Vnc.Client.Helper;

public class BrowsersHelper
{
	public const string Chrome = "chrome.exe";

	public const string MsEdge = "msedge.exe";

	public static string ChromeProfilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Google", "Chrome", "User Data");

	public static string EdgeProfilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "Edge", "User Data");
}
