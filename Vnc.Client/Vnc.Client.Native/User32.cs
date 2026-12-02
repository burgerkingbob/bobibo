#nullable disable

using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Vnc.Client.Native;

public class User32
{
	public enum DESKTOP_ACCESS : uint
	{
		DESKTOP_NONE = 0u,
		DESKTOP_READOBJECTS = 1u,
		DESKTOP_CREATEWINDOW = 2u,
		DESKTOP_CREATEMENU = 4u,
		DESKTOP_HOOKCONTROL = 8u,
		DESKTOP_JOURNALRECORD = 16u,
		DESKTOP_JOURNALPLAYBACK = 32u,
		DESKTOP_ENUMERATE = 64u,
		DESKTOP_WRITEOBJECTS = 128u,
		DESKTOP_SWITCHDESKTOP = 256u,
		GENERIC_ALL = 511u
	}

	public struct Rectangle
	{
		public int left;

		public int top;

		public int right;

		public int bottom;

		public int Width => right - left;

		public int Height => bottom - top;

		public bool Contains(Rectangle rectangle)
		{
			if (left <= rectangle.left && top <= rectangle.top && right >= rectangle.right)
			{
				return bottom >= rectangle.bottom;
			}
			return false;
		}
	}

	public struct PROCESS_INFORMATION
	{
		public IntPtr hProcess;

		public IntPtr hThread;

		public int dwProcessId;

		public int dwThreadId;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct STARTUPINFO
	{
		public int cb;

		public string lpReserved;

		public string lpDesktop;

		public string lpTitle;

		public int dwX;

		public int dwY;

		public int dwXSize;

		public int dwYSize;

		public int dwXCountChars;

		public int dwYCountChars;

		public int dwFillAttribute;

		public int dwFlags;

		public short wShowWindow;

		public short cbReserved2;

		public IntPtr lpReserved2;

		public IntPtr hStdInput;

		public IntPtr hStdOutput;

		public IntPtr hStdError;
	}

	public struct Point(int x, int y)
	{
		public int X = x;

		public int Y = y;
	}

	public enum HitTest
	{
		HTERROR = -2,
		HTTRANSPARENT = -1,
		HTNOWHERE = 0,
		HTCLIENT = 1,
		HTCAPTION = 2,
		HTSYSMENU = 3,
		HTGROWBOX = 4,
		HTSIZE = HTGROWBOX,
		HTMENU = 5,
		HTHSCROLL = 6,
		HTVSCROLL = 7,
		HTMINBUTTON = 8,
		HTMAXBUTTON = 9,
		HTLEFT = 10,
		HTRIGHT = 11,
		HTTOP = 12,
		HTTOPLEFT = 13,
		HTTOPRIGHT = 14,
		HTBOTTOM = 15,
		HTBOTTOMLEFT = 16,
		HTBOTTOMRIGHT = 17,
		HTBORDER = 18
	}

	public struct WINDOWPLACEMENT
	{
		public int Length;

		public int Flags;

		public ShowWindowCommands ShowCmd;

		public Point MinPosition;

		public Point MaxPosition;

		public Rectangle NormalPosition;

		public static WINDOWPLACEMENT Default
		{
			get
			{
				WINDOWPLACEMENT wINDOWPLACEMENT = default;
				wINDOWPLACEMENT.Length = Marshal.SizeOf(wINDOWPLACEMENT);
				return wINDOWPLACEMENT;
			}
		}
	}

	public enum ShowWindowCommands
	{
		Hide = 0,
		Normal = 1,
		ShowMinimized = 2,
		Maximize = 3,
		ShowMaximized = Maximize,
		ShowNoActivate = 4,
		Show = 5,
		Minimize = 6,
		ShowMinNoActive = 7,
		ShowNA = 8,
		Restore = 9,
		ShowDefault = 10,
		ForceMinimize = 11
	}

	public const int WM_LBUTTONUP = 514;

	public const int WM_NCHITTEST = 132;

	public const int WM_SYSCOMMAND = 274;

	public const int WM_CLOSE = 16;

	public const int SC_MINIMIZE = 61472;

	public const int SC_RESTORE = 61728;

	public const int SC_MAXIMIZE = 61488;

	public const int SW_SHOWMAXIMIZED = 3;

	public const int HTCLOSE = 20;

	public const int HTMINBUTTON = 8;

	public const int HTMAXBUTTON = 9;

	public const int CWP_ALL = 0;

	public const int CWP_SKIPINVISIBLE = 1;

	public const int CWP_SKIPDISABLED = 2;

	public const int CWP_SKIPTRANSPARENT = 4;

	public const int WM_LBUTTONDOWN = 513;

	public const int WM_NCLBUTTONDOWN = 161;

	public const uint GA_PARENT = 1u;

	public const uint GA_ROOT = 2u;

	public const uint GA_ROOTOWNER = 3u;

	public const int WM_NCLBUTTONUP = 162;

	public const int HTCAPTION = 2;

	public const int HTSYSMENU = 3;

	public const int WM_MOUSEMOVE = 512;

	public const uint GW_HWNDLAST = 1u;

	public const uint GW_HWNDPREV = 3u;

	public const uint PW_RENDERFULLCONTENT = 2u;

	[DllImport("user32.dll", SetLastError = true)]
	public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

	public static string GetProcessNameFromWindow(IntPtr hWnd)
	{
		if (hWnd == IntPtr.Zero)
		{
			return null;
		}
		GetWindowThreadProcessId(hWnd, out var lpdwProcessId);
		if (lpdwProcessId == 0)
		{
			return null;
		}
		try
		{
			return Process.GetProcessById((int)lpdwProcessId).ProcessName;
		}
		catch
		{
			return null;
		}
	}

	[DllImport("user32.dll")]
	public static extern IntPtr ChildWindowFromPointEx(IntPtr hWndParent, Point pt, uint uFlags);

	[DllImport("user32.dll", ExactSpelling = true)]
	public static extern IntPtr GetAncestor(IntPtr hwnd, uint flags);

	public static bool TryGetCursorHitTest(out HitTest hit, Point pt, IntPtr hwnd)
	{
		hit = HitTest.HTERROR;
		IntPtr lParam = MakeLParam(pt.X, pt.Y);
		int num = SendMessage(hwnd, 132, 0u, lParam);
		hit = (HitTest)num;
		return true;
	}

	public static bool IsClientAreaAtCursor(Point pt, IntPtr hwnd)
	{
		if (!TryGetCursorHitTest(out var hit, pt, hwnd))
		{
			return false;
		}
		return hit == HitTest.HTCLIENT;
	}

	[DllImport("user32.dll", ExactSpelling = true)]
	public static extern int MapWindowPoints(IntPtr hWndFrom, IntPtr hWndTo, ref Point lpPoints, int cPoints);

	[DllImport("user32.dll")]
	public static extern bool PtInRect([In] ref Rectangle lprc, Point pt);

	[DllImport("user32.dll")]
	public static extern IntPtr GetDesktopWindow();

	[DllImport("user32.dll", SetLastError = true)]
	public static extern IntPtr GetThreadDesktop(uint dwThreadId);

	[DllImport("user32.dll")]
	public static extern IntPtr GetWindowRect(IntPtr hWnd, out Rectangle rect);

	[DllImport("user32.dll", EntryPoint = "GetWindowRect")]
	public static extern bool GetWindowRectEx(IntPtr hWnd, out Rectangle rect);

	[DllImport("user32.dll")]
	public static extern IntPtr GetWindow(IntPtr hwnd, uint cmd);

	[DllImport("user32.dll")]
	public static extern IntPtr GetTopWindow(IntPtr hwnd);

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool PrintWindow(IntPtr hwnd, IntPtr hDC, uint nFlags);

	[DllImport("user32.dll")]
	public static extern bool IsWindowVisible(IntPtr hwnd);

	[DllImport("user32.dll")]
	public static extern bool SetThreadDesktop(IntPtr hDesktop);

	[DllImport("user32.dll")]
	public static extern IntPtr CreateDesktop(string lpszDesktop, IntPtr lpszDevice, IntPtr pDevmode, int dwFlags, long dwDesiredAccess, IntPtr lpsa);

	[DllImport("user32.dll")]
	public static extern IntPtr OpenDesktop(string lpszDesktop, uint dwFlags, bool fInherit, uint dwDesiredAccess);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool CreateProcess(string lpApplicationName, string lpCommandLine, IntPtr lpProcessAttributes, IntPtr lpThreadAttributes, bool bInheritHandles, uint dwCreationFlags, IntPtr lpEnvironment, string lpCurrentDirectory, [In] ref STARTUPINFO lpStartupInfo, out PROCESS_INFORMATION lpProcessInformation);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern IntPtr WindowFromPoint(Point p);

	[DllImport("user32.dll")]
	public static extern bool PostMessage(IntPtr hWnd, int Msg, int wParam, IntPtr lParam);

	[DllImport("user32.dll")]
	public static extern int SendMessage(IntPtr hWnd, int Msg, uint wParam, IntPtr lParam);

	public static IntPtr MakeLParam(int x, int y)
	{
		return (IntPtr)((y << 16) | (x & 0xFFFF));
	}

	[DllImport("user32.dll")]
	public static extern IntPtr ChildWindowFromPoint(IntPtr hWndParent, Point Point);

	[DllImport("user32.dll")]
	public static extern bool ScreenToClient(IntPtr hWnd, ref Point lpPoint);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern bool SetProcessDPIAware();

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetWindowPlacement(IntPtr hWnd, ref WINDOWPLACEMENT lpwndpl);
}
