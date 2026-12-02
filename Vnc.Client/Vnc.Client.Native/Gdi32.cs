using System;
using System.Runtime.InteropServices;

namespace Vnc.Client.Native;

public class Gdi32
{
	public const int SRCCOPY = 13369376;

	[DllImport("gdi32.dll")]
	public static extern bool BitBlt(IntPtr hObject, int nXDest, int nYDest, int nWidth, int nHeight, IntPtr hObjectSource, int nXSrc, int nYSrc, int dwRop);
}
