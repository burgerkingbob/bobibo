using System.Collections.Generic;

namespace Vnc.Server.Native;

public class Constants
{
	public const int WM_CHAR = 258;

	public const int KEYDOWN = 256;

	public const int WM_KEYUP = 257;

	public const int WM_COMMAND = 273;

	public const int WM_MOUSEMOVE = 512;

	public const int WM_LBUTTONDOWN = 513;

	public const int WM_LBUTTONUP = 514;

	public const int WM_LBUTTONDBLCLK = 515;

	public const int WM_RBUTTONDOWN = 516;

	public const int WM_RBUTTONUP = 517;

	public const int WM_RBUTTONDBLCLK = 518;

	public const int WM_MBUTTONDOWN = 519;

	public const int WM_MBUTTONUP = 520;

	public const int WM_MBUTTONDBLCLK = 521;

	public const int WM_MOUSEWHEEL = 522;

	public static Dictionary<int, int> EventwParam = new Dictionary<int, int>
	{
		{ 512, 1 },
		{ 513, 1 },
		{ 514, 0 },
		{ 515, 1 },
		{ 516, 2 },
		{ 517, 0 },
		{ 518, 2 },
		{ 519, 16 },
		{ 521, 1 },
		{ 520, 0 }
	};
}
