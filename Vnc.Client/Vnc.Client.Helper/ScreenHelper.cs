using System.Collections.Generic;
using System.Windows.Forms;
using Monitor = Vnc.Common.Models.Monitor;

namespace Vnc.Client.Helper;

public class ScreenHelper
{
	public static Monitor[] GetMonitors()
	{
		List<Monitor> list = new List<Monitor>();
		Screen[] allScreens = Screen.AllScreens;
		for (int i = 0; i < allScreens.Length; i++)
		{
			Screen screen = allScreens[i];
			list.Add(new Monitor
			{
				DisplayIndex = i,
				Height = screen.Bounds.Height,
				Width = screen.Bounds.Width,
				IsPrimary = screen.Primary,
				Name = screen.DeviceName
			});
		}
		return list.ToArray();
	}
}
