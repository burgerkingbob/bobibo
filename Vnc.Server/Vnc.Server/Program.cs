using System;
using System.Windows.Forms;

namespace Vnc.Server;

internal static class Program
{
	[STAThread]
	private static void Main()
	{
		Application.Run(new Frm_Main());
	}
}
