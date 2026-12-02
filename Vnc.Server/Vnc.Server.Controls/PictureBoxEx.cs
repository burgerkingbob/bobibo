#nullable disable

using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Vnc.Server.Controls;

public class PictureBoxEx : PictureBox
{
	public delegate void FpsDelegate(int fps);

	public delegate void KeyReceiviedDelegate(int Msg, int key);

	private const int WM_CHAR = 258;

	private const int WM_KEYDOWN = 256;

	private Stopwatch Stopwatch = new Stopwatch();

	private static int fpsCounter;

	public event FpsDelegate OnFpsChanged;

	public event KeyReceiviedDelegate KeyReceivied;

	public PictureBoxEx()
	{
		Stopwatch.Start();
	}

	public void UpdateImage(byte[] img)
	{
		if (Stopwatch.ElapsedMilliseconds >= 1000)
		{
			OnFpsChanged?.Invoke(fpsCounter);
			fpsCounter = 0;
			Stopwatch.Restart();
		}
		else
		{
			fpsCounter++;
		}
		using MemoryStream stream = new MemoryStream(img);
		using Image source = Image.FromStream(stream);
		var newImage = new Bitmap(source);
		Image previousImage = Image;
		Image = newImage;
		previousImage?.Dispose();
	}

	protected override void DefWndProc(ref Message m)
	{
		switch (m.Msg)
		{
		case 258:
			if (!char.IsControl((char)(int)m.WParam))
			{
				KeyReceivied?.Invoke(258, (int)m.WParam);
			}
			break;
		case 256:
			if (char.IsControl((char)(int)m.WParam))
			{
				KeyReceivied?.Invoke(256, (int)m.WParam);
			}
			break;
		}
		base.DefWndProc(ref m);
	}
}
