#nullable disable

namespace Vnc.Common.Models;

public class Monitor
{
	public string Name { get; set; }

	public int DisplayIndex { get; set; }

	public int Width { get; set; }

	public int Height { get; set; }

	public bool IsPrimary { get; set; }
}
