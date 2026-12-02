#nullable disable

using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Vnc.Common.Connection.Messages.Requests;
using Vnc.Common.Helpers;
using Monitor = Vnc.Common.Models.Monitor;
using Vnc.Server.Connection;
using Vnc.Server.Controls;
using Vnc.Server.Native;

namespace Vnc.Server.Forms;

public class Frm_HiddenDesktop : Form
{
	private readonly Client _client;

	private readonly Monitor _monitor;

	private readonly IContainer components = new Container();

	private new MenuStrip Menu;

	private ToolStripMenuItem ChromeToolStripMenuItem;

	private ToolStripMenuItem EdgeToolStripMenuItem;

	private ToolStripMenuItem ExplorerToolStripMenuItem;

	private ToolStripMenuItem startToolStripMenuItem;

	private ToolStripMenuItem startWithProfileToolStripMenuItem;

	private ToolStripMenuItem startToolStripMenuItem1;

	private ToolStripMenuItem startWithProfileToolStripMenuItem1;

	private ToolStripMenuItem startExplorerToolStripMenuItem2;

	private ToolStripMenuItem firFoxToolStripMenuItem;

	private ToolStripMenuItem startFirefoxToolStripMenuItem;

	private ToolStripMenuItem killProcessToolStripMenuItem;

	private ToolStripMenuItem chromeToolStripMenuItem1;

	private ToolStripMenuItem edgeToolStripMenuItem1;

	private ToolStripMenuItem firefoxToolStripMenuItem;

	private ToolStripMenuItem byNameToolStripMenuItem;

	private ToolStripMenuItem fpsModeToolStripMenuItem;

	private ToolStripMenuItem normalToolStripMenuItem;

	private ToolStripMenuItem fpsToolStripMenuItem;

	private ToolStripMenuItem fpsToolStripMenuItem1;

	private ToolStripMenuItem fpsToolStripMenuItem2;

	private ToolStripMenuItem fpsToolStripMenuItem3;

	private ToolStripMenuItem fpsToolStripMenuItem4;

	private ToolStripMenuItem outlookToolStripMenuItem;

	private ToolStripMenuItem startToolStripMenuItem2;

	private ToolStripMenuItem killToolStripMenuItem;

	private ToolStripMenuItem commandsToolStripMenuItem;

	private ToolStripMenuItem powerShellToolStripMenuItem;

	private ToolStripMenuItem cMDToolStripMenuItem;

	private ToolStripMenuItem killPowerShellToolStripMenuItem;

	private ToolStripMenuItem killCmdToolStripMenuItem;

	private ToolStripMenuItem inputModeToolStripMenuItem;

	private ToolStripMenuItem legacyToolStripMenuItem;

	private ToolStripMenuItem newToolStripMenuItem;

	private ToolStripMenuItem killToolStripMenuItem1;

	private ToolStripMenuItem killToolStripMenuItem2;

	private ToolStripMenuItem killToolStripMenuItem3;

	private ToolStripMenuItem killToolStripMenuItem4;

	private ToolStripMenuItem startWithEdgeProfileToolStripMenuItem;

	private ToolStripMenuItem installToolStripMenuItem;

	private Panel PanelBottom;

	private Panel panel1;

	public PictureBoxEx picBox;

	private StatusStrip statusStrip1;

	private ToolStripStatusLabel textStatus;

	private ToolStripMenuItem clipboardToolStripMenuItem;

	private ToolStripMenuItem getTextToolStripMenuItem;

	private ToolStripMenuItem setTextToolStripMenuItem;

	public Frm_HiddenDesktop(Client client, Monitor monitor)
	{
		InitializeComponent();
		_client = client;
		_monitor = monitor;
	}

	private async void Frm_HiddenDesktop_Load(object sender, EventArgs e)
	{
		picBox.Focus();
		ActiveControl = picBox;
		Text = $"{_client.Username} - fps {0}";
		await _client.SendMessageAsync<StartHvncRequest>();
	}

	private async void Frm_HiddenDesktop_FormClosing(object sender, FormClosingEventArgs e)
	{
		await _client.SendMessageAsync<StopHvncRequest>();
	}

	private async void startChromeWithProfileToolStripMenuItem_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<DoStartChromiumRequest>(new DoStartChromiumRequest
		{
			IsChrome = true,
			WithProfile = true
		});
	}

	private async void startChromeToolStripMenuItem_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<DoStartChromiumRequest>(new DoStartChromiumRequest
		{
			IsChrome = true
		});
	}

	private async void startEdgeToolStripMenuItem_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<DoStartChromiumRequest>(new DoStartChromiumRequest
		{
			IsEdge = true
		});
	}

	private async void startEdgeWithProfileToolStripMenuItem_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<DoStartChromiumRequest>(new DoStartChromiumRequest
		{
			IsEdge = true,
			WithProfile = true
		});
	}

	private async void startExplorerToolStripMenuItem2_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<StartExplorerRequest>(new StartExplorerRequest());
	}

	private async void startFirefoxToolStripMenuItem_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<StartFirefoxRequest>();
	}

	private async void picBox_KeyReceivied(int Msg, int key)
	{
		await _client.SendMessageAsync<DoKeyboardInputRequest>(new DoKeyboardInputRequest(Msg, key));
	}

	private async void picBox_MouseDown(object sender, MouseEventArgs e)
	{
		if (e.Button != MouseButtons.XButton1 && e.Button != MouseButtons.XButton2)
		{
			Point point = CalcPoint(e.X, e.Y);
			int num = 0;
			switch (e.Button)
			{
			case MouseButtons.Left:
				num = 513;
				break;
			case MouseButtons.Right:
				num = 516;
				break;
			case MouseButtons.Middle:
				num = 519;
				break;
			}
			int num2 = Constants.EventwParam[num];
			await _client.SendMessageAsync<DoMouseInputRequest>(new DoMouseInputRequest(num, num2, point.X, point.Y));
		}
	}

	private async void picBox_MouseUp(object sender, MouseEventArgs e)
	{
		if (!((e.Button == MouseButtons.XButton1) | (e.Button == MouseButtons.XButton2)))
		{
			Point point = CalcPoint(e.X, e.Y);
			int num = 0;
			switch (e.Button)
			{
			case MouseButtons.Left:
				num = 514;
				break;
			case MouseButtons.Right:
				num = 517;
				break;
			case MouseButtons.Middle:
				num = 520;
				break;
			}
			int num2 = Constants.EventwParam[num];
			await _client.SendMessageAsync<DoMouseInputRequest>(new DoMouseInputRequest(num, num2, point.X, point.Y));
		}
	}

	private async void picBox_MouseMove(object sender, MouseEventArgs e)
	{
		CalcPoint(e.X, e.Y);
		_ = Constants.EventwParam[512];
	}

	private async void picBox_MouseDoubleClick(object sender, MouseEventArgs e)
	{
		if (e.Button != MouseButtons.XButton1 && e.Button != MouseButtons.XButton2)
		{
			Point point = CalcPoint(e.X, e.Y);
			int num = 0;
			switch (e.Button)
			{
			case MouseButtons.Left:
				num = 515;
				break;
			case MouseButtons.Right:
				num = 518;
				break;
			case MouseButtons.Middle:
				num = 521;
				break;
			}
			int num2 = Constants.EventwParam[num];
			await _client.SendMessageAsync<DoMouseInputRequest>(new DoMouseInputRequest(num, num2, point.X, point.Y));
		}
	}

	private Point CalcPoint(int x, int y)
	{
		if (x == 0 || y == 0)
		{
			return new Point(0, 0);
		}
		return new Point(x * _monitor.Width / picBox.Width, y * _monitor.Height / picBox.Height);
	}

	private void picBox_OnFpsChanged(int fps)
	{
		Text = $"{_client.Username} - fps {fps}";
	}

	private async void chromeToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<KillProcessRequest>(new KillProcessRequest
		{
			Name = "chrome"
		});
	}

	private async void edgeToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<KillProcessRequest>(new KillProcessRequest
		{
			Name = "msedge"
		});
	}

	private async void firefoxToolStripMenuItem_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<KillProcessRequest>(new KillProcessRequest
		{
			Name = "firefox"
		});
	}

	private async void byNameToolStripMenuItem_Click(object sender, EventArgs e)
	{
		string input = string.Empty;
		InputBox.ShowInputDialog("Enter Process Name", ref input);
		await _client.SendMessageAsync<KillProcessRequest>(new KillProcessRequest
		{
			Name = input
		});
	}

	private async void normalToolStripMenuItem_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<DoUpdateFramesModeRequest>(new DoUpdateFramesModeRequest
		{
			Mode = 0
		});
	}

	private async void fpsToolStripMenuItem_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<DoUpdateFramesModeRequest>(new DoUpdateFramesModeRequest
		{
			Mode = 1
		});
	}

	private async void fpsToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<DoUpdateFramesModeRequest>(new DoUpdateFramesModeRequest
		{
			Mode = 2
		});
	}

	private async void fpsToolStripMenuItem2_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<DoUpdateFramesModeRequest>(new DoUpdateFramesModeRequest
		{
			Mode = 3
		});
	}

	private async void fpsToolStripMenuItem3_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<DoUpdateFramesModeRequest>(new DoUpdateFramesModeRequest
		{
			Mode = 4
		});
	}

	private async void fpsToolStripMenuItem4_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<DoUpdateFramesModeRequest>(new DoUpdateFramesModeRequest
		{
			Mode = 5
		});
	}

	private async void startToolStripMenuItem2_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<DoStartProgram>(new DoStartProgram
		{
			Name = "outlook.exe"
		});
	}

	private async void killToolStripMenuItem_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<KillProcessRequest>(new KillProcessRequest
		{
			Name = "OUTLOOK"
		});
	}

	private async void powerShellToolStripMenuItem_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<DoStartProgram>(new DoStartProgram
		{
			Name = "powershell.exe"
		});
	}

	private async void cMDToolStripMenuItem_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<DoStartProgram>(new DoStartProgram
		{
			Name = "cmd.exe"
		});
	}

	private async void killPowerShellToolStripMenuItem_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<KillProcessRequest>(new KillProcessRequest
		{
			Name = "powershell"
		});
	}

	private async void killCmdToolStripMenuItem_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<KillProcessRequest>(new KillProcessRequest
		{
			Name = "cmd"
		});
	}

	private async void legacyToolStripMenuItem_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<DoUpdateInputMode>(new DoUpdateInputMode
		{
			IsLegacy = true
		});
	}

	private async void newToolStripMenuItem_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<DoUpdateInputMode>(new DoUpdateInputMode
		{
			IsLegacy = false
		});
	}

	private void ExplorerToolStripMenuItem_Click(object sender, EventArgs e)
	{
	}

	private async void killToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<KillProcessRequest>(new KillProcessRequest
		{
			Name = "explorer"
		});
	}

	private async void killToolStripMenuItem2_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<KillProcessRequest>(new KillProcessRequest
		{
			Name = "firefox"
		});
	}

	private async void killToolStripMenuItem3_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<KillProcessRequest>(new KillProcessRequest
		{
			Name = "msedge"
		});
	}

	private async void killToolStripMenuItem4_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<KillProcessRequest>(new KillProcessRequest
		{
			Name = "chrome"
		});
	}

	private async void startWithEdgeProfileToolStripMenuItem_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<DoStartChromiumRequest>(new DoStartChromiumRequest
		{
			IsChrome = true,
			WithEdgeProfile = true
		});
	}

	private async void installToolStripMenuItem_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<DoInstallChromeRequest>();
	}

	public void UpdateStatus(string text, bool error)
	{
		textStatus.Text = text;
		textStatus.ForeColor = Color.Black;
		if (error)
		{
			textStatus.ForeColor = Color.Red;
		}
	}

	private async void getTextToolStripMenuItem_Click(object sender, EventArgs e)
	{
		await _client.SendMessageAsync<GetClipboardRequest>();
	}

	private async void setTextToolStripMenuItem_Click(object sender, EventArgs e)
	{
		string text = WindowsClipboard.GetText();
		await _client.SendMessageAsync<DoSetClipboardRequest>(new DoSetClipboardRequest
		{
			Text = text
		});
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.Menu = new System.Windows.Forms.MenuStrip();
		this.ChromeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.startToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.startWithProfileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.startWithEdgeProfileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.installToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.killToolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
		this.EdgeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.startToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.startWithProfileToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.killToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
		this.firFoxToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.startFirefoxToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.killToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
		this.ExplorerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.startExplorerToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
		this.killToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.killProcessToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.chromeToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.edgeToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.firefoxToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.byNameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.fpsModeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.normalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.fpsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.fpsToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.fpsToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
		this.fpsToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
		this.fpsToolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
		this.outlookToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.startToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
		this.killToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.commandsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.powerShellToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.cMDToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.killPowerShellToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.killCmdToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.inputModeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.legacyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.PanelBottom = new System.Windows.Forms.Panel();
		this.statusStrip1 = new System.Windows.Forms.StatusStrip();
		this.textStatus = new System.Windows.Forms.ToolStripStatusLabel();
		this.panel1 = new System.Windows.Forms.Panel();
		this.clipboardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.getTextToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.setTextToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.picBox = new Vnc.Server.Controls.PictureBoxEx();
		this.Menu.SuspendLayout();
		this.PanelBottom.SuspendLayout();
		this.statusStrip1.SuspendLayout();
		this.panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.picBox).BeginInit();
		base.SuspendLayout();
		this.Menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[10] { this.ChromeToolStripMenuItem, this.EdgeToolStripMenuItem, this.firFoxToolStripMenuItem, this.ExplorerToolStripMenuItem, this.killProcessToolStripMenuItem, this.fpsModeToolStripMenuItem, this.outlookToolStripMenuItem, this.commandsToolStripMenuItem, this.inputModeToolStripMenuItem, this.clipboardToolStripMenuItem });
		this.Menu.Location = new System.Drawing.Point(0, 0);
		this.Menu.Name = "Menu";
		this.Menu.Size = new System.Drawing.Size(800, 24);
		this.Menu.TabIndex = 1;
		this.Menu.Text = "menuStrip1";
		this.ChromeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[5] { this.startToolStripMenuItem, this.startWithProfileToolStripMenuItem, this.startWithEdgeProfileToolStripMenuItem, this.installToolStripMenuItem, this.killToolStripMenuItem4 });
		this.ChromeToolStripMenuItem.Name = "ChromeToolStripMenuItem";
		this.ChromeToolStripMenuItem.Size = new System.Drawing.Size(62, 20);
		this.ChromeToolStripMenuItem.Text = "Chrome";
		this.startToolStripMenuItem.Name = "startToolStripMenuItem";
		this.startToolStripMenuItem.Size = new System.Drawing.Size(192, 22);
		this.startToolStripMenuItem.Text = "Start";
		this.startToolStripMenuItem.Click += new System.EventHandler(this.startChromeToolStripMenuItem_Click);
		this.startWithProfileToolStripMenuItem.Name = "startWithProfileToolStripMenuItem";
		this.startWithProfileToolStripMenuItem.Size = new System.Drawing.Size(192, 22);
		this.startWithProfileToolStripMenuItem.Text = "Start With Profile";
		this.startWithProfileToolStripMenuItem.Click += new System.EventHandler(this.startChromeWithProfileToolStripMenuItem_Click);
		this.startWithEdgeProfileToolStripMenuItem.Name = "startWithEdgeProfileToolStripMenuItem";
		this.startWithEdgeProfileToolStripMenuItem.Size = new System.Drawing.Size(192, 22);
		this.startWithEdgeProfileToolStripMenuItem.Text = "Start With Edge Profile";
		this.startWithEdgeProfileToolStripMenuItem.Click += new System.EventHandler(this.startWithEdgeProfileToolStripMenuItem_Click);
		this.installToolStripMenuItem.Name = "installToolStripMenuItem";
		this.installToolStripMenuItem.Size = new System.Drawing.Size(192, 22);
		this.installToolStripMenuItem.Text = "Install";
		this.installToolStripMenuItem.Click += new System.EventHandler(this.installToolStripMenuItem_Click);
		this.killToolStripMenuItem4.Name = "killToolStripMenuItem4";
		this.killToolStripMenuItem4.Size = new System.Drawing.Size(192, 22);
		this.killToolStripMenuItem4.Text = "Kill";
		this.killToolStripMenuItem4.Click += new System.EventHandler(this.killToolStripMenuItem4_Click);
		this.EdgeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.startToolStripMenuItem1, this.startWithProfileToolStripMenuItem1, this.killToolStripMenuItem3 });
		this.EdgeToolStripMenuItem.Name = "EdgeToolStripMenuItem";
		this.EdgeToolStripMenuItem.Size = new System.Drawing.Size(45, 20);
		this.EdgeToolStripMenuItem.Text = "Edge";
		this.startToolStripMenuItem1.Name = "startToolStripMenuItem1";
		this.startToolStripMenuItem1.Size = new System.Drawing.Size(163, 22);
		this.startToolStripMenuItem1.Text = "Start";
		this.startToolStripMenuItem1.Click += new System.EventHandler(this.startEdgeToolStripMenuItem_Click);
		this.startWithProfileToolStripMenuItem1.Name = "startWithProfileToolStripMenuItem1";
		this.startWithProfileToolStripMenuItem1.Size = new System.Drawing.Size(163, 22);
		this.startWithProfileToolStripMenuItem1.Text = "Start With Profile";
		this.startWithProfileToolStripMenuItem1.Click += new System.EventHandler(this.startEdgeWithProfileToolStripMenuItem_Click);
		this.killToolStripMenuItem3.Name = "killToolStripMenuItem3";
		this.killToolStripMenuItem3.Size = new System.Drawing.Size(163, 22);
		this.killToolStripMenuItem3.Text = "Kill";
		this.killToolStripMenuItem3.Click += new System.EventHandler(this.killToolStripMenuItem3_Click);
		this.firFoxToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.startFirefoxToolStripMenuItem, this.killToolStripMenuItem2 });
		this.firFoxToolStripMenuItem.Name = "firFoxToolStripMenuItem";
		this.firFoxToolStripMenuItem.Size = new System.Drawing.Size(56, 20);
		this.firFoxToolStripMenuItem.Text = "FireFox";
		this.startFirefoxToolStripMenuItem.Name = "startFirefoxToolStripMenuItem";
		this.startFirefoxToolStripMenuItem.Size = new System.Drawing.Size(98, 22);
		this.startFirefoxToolStripMenuItem.Text = "Start";
		this.startFirefoxToolStripMenuItem.Click += new System.EventHandler(this.startFirefoxToolStripMenuItem_Click);
		this.killToolStripMenuItem2.Name = "killToolStripMenuItem2";
		this.killToolStripMenuItem2.Size = new System.Drawing.Size(98, 22);
		this.killToolStripMenuItem2.Text = "Kill";
		this.killToolStripMenuItem2.Click += new System.EventHandler(this.killToolStripMenuItem2_Click);
		this.ExplorerToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.startExplorerToolStripMenuItem2, this.killToolStripMenuItem1 });
		this.ExplorerToolStripMenuItem.Name = "ExplorerToolStripMenuItem";
		this.ExplorerToolStripMenuItem.Size = new System.Drawing.Size(61, 20);
		this.ExplorerToolStripMenuItem.Text = "Explorer";
		this.ExplorerToolStripMenuItem.Click += new System.EventHandler(this.ExplorerToolStripMenuItem_Click);
		this.startExplorerToolStripMenuItem2.Name = "startExplorerToolStripMenuItem2";
		this.startExplorerToolStripMenuItem2.Size = new System.Drawing.Size(98, 22);
		this.startExplorerToolStripMenuItem2.Text = "Start";
		this.startExplorerToolStripMenuItem2.Click += new System.EventHandler(this.startExplorerToolStripMenuItem2_Click);
		this.killToolStripMenuItem1.Name = "killToolStripMenuItem1";
		this.killToolStripMenuItem1.Size = new System.Drawing.Size(98, 22);
		this.killToolStripMenuItem1.Text = "Kill";
		this.killToolStripMenuItem1.Click += new System.EventHandler(this.killToolStripMenuItem1_Click);
		this.killProcessToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this.chromeToolStripMenuItem1, this.edgeToolStripMenuItem1, this.firefoxToolStripMenuItem, this.byNameToolStripMenuItem });
		this.killProcessToolStripMenuItem.Name = "killProcessToolStripMenuItem";
		this.killProcessToolStripMenuItem.Size = new System.Drawing.Size(78, 20);
		this.killProcessToolStripMenuItem.Text = "Kill Process";
		this.chromeToolStripMenuItem1.Name = "chromeToolStripMenuItem1";
		this.chromeToolStripMenuItem1.Size = new System.Drawing.Size(122, 22);
		this.chromeToolStripMenuItem1.Text = "Chrome";
		this.chromeToolStripMenuItem1.Click += new System.EventHandler(this.chromeToolStripMenuItem1_Click);
		this.edgeToolStripMenuItem1.Name = "edgeToolStripMenuItem1";
		this.edgeToolStripMenuItem1.Size = new System.Drawing.Size(122, 22);
		this.edgeToolStripMenuItem1.Text = "Edge";
		this.edgeToolStripMenuItem1.Click += new System.EventHandler(this.edgeToolStripMenuItem1_Click);
		this.firefoxToolStripMenuItem.Name = "firefoxToolStripMenuItem";
		this.firefoxToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
		this.firefoxToolStripMenuItem.Text = "Firefox";
		this.firefoxToolStripMenuItem.Click += new System.EventHandler(this.firefoxToolStripMenuItem_Click);
		this.byNameToolStripMenuItem.Name = "byNameToolStripMenuItem";
		this.byNameToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
		this.byNameToolStripMenuItem.Text = "By Name";
		this.byNameToolStripMenuItem.Click += new System.EventHandler(this.byNameToolStripMenuItem_Click);
		this.fpsModeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[6] { this.normalToolStripMenuItem, this.fpsToolStripMenuItem, this.fpsToolStripMenuItem1, this.fpsToolStripMenuItem2, this.fpsToolStripMenuItem3, this.fpsToolStripMenuItem4 });
		this.fpsModeToolStripMenuItem.Name = "fpsModeToolStripMenuItem";
		this.fpsModeToolStripMenuItem.Size = new System.Drawing.Size(71, 20);
		this.fpsModeToolStripMenuItem.Text = "Fps Mode";
		this.normalToolStripMenuItem.Name = "normalToolStripMenuItem";
		this.normalToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
		this.normalToolStripMenuItem.Text = "Normal";
		this.normalToolStripMenuItem.Click += new System.EventHandler(this.normalToolStripMenuItem_Click);
		this.fpsToolStripMenuItem.Name = "fpsToolStripMenuItem";
		this.fpsToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
		this.fpsToolStripMenuItem.Text = "1 Fps";
		this.fpsToolStripMenuItem.Click += new System.EventHandler(this.fpsToolStripMenuItem_Click);
		this.fpsToolStripMenuItem1.Name = "fpsToolStripMenuItem1";
		this.fpsToolStripMenuItem1.Size = new System.Drawing.Size(114, 22);
		this.fpsToolStripMenuItem1.Text = "2 Fps";
		this.fpsToolStripMenuItem1.Click += new System.EventHandler(this.fpsToolStripMenuItem1_Click);
		this.fpsToolStripMenuItem2.Name = "fpsToolStripMenuItem2";
		this.fpsToolStripMenuItem2.Size = new System.Drawing.Size(114, 22);
		this.fpsToolStripMenuItem2.Text = "3 Fps";
		this.fpsToolStripMenuItem2.Click += new System.EventHandler(this.fpsToolStripMenuItem2_Click);
		this.fpsToolStripMenuItem3.Name = "fpsToolStripMenuItem3";
		this.fpsToolStripMenuItem3.Size = new System.Drawing.Size(114, 22);
		this.fpsToolStripMenuItem3.Text = "4 Fps";
		this.fpsToolStripMenuItem3.Click += new System.EventHandler(this.fpsToolStripMenuItem3_Click);
		this.fpsToolStripMenuItem4.Name = "fpsToolStripMenuItem4";
		this.fpsToolStripMenuItem4.Size = new System.Drawing.Size(114, 22);
		this.fpsToolStripMenuItem4.Text = "5 Fps";
		this.fpsToolStripMenuItem4.Click += new System.EventHandler(this.fpsToolStripMenuItem4_Click);
		this.outlookToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.startToolStripMenuItem2, this.killToolStripMenuItem });
		this.outlookToolStripMenuItem.Name = "outlookToolStripMenuItem";
		this.outlookToolStripMenuItem.Size = new System.Drawing.Size(62, 20);
		this.outlookToolStripMenuItem.Text = "Outlook";
		this.startToolStripMenuItem2.Name = "startToolStripMenuItem2";
		this.startToolStripMenuItem2.Size = new System.Drawing.Size(97, 22);
		this.startToolStripMenuItem2.Text = "start";
		this.startToolStripMenuItem2.Click += new System.EventHandler(this.startToolStripMenuItem2_Click);
		this.killToolStripMenuItem.Name = "killToolStripMenuItem";
		this.killToolStripMenuItem.Size = new System.Drawing.Size(97, 22);
		this.killToolStripMenuItem.Text = "kill";
		this.killToolStripMenuItem.Click += new System.EventHandler(this.killToolStripMenuItem_Click);
		this.commandsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this.powerShellToolStripMenuItem, this.cMDToolStripMenuItem, this.killPowerShellToolStripMenuItem, this.killCmdToolStripMenuItem });
		this.commandsToolStripMenuItem.Name = "commandsToolStripMenuItem";
		this.commandsToolStripMenuItem.Size = new System.Drawing.Size(81, 20);
		this.commandsToolStripMenuItem.Text = "Commands";
		this.powerShellToolStripMenuItem.Name = "powerShellToolStripMenuItem";
		this.powerShellToolStripMenuItem.Size = new System.Drawing.Size(151, 22);
		this.powerShellToolStripMenuItem.Text = "PowerShell";
		this.powerShellToolStripMenuItem.Click += new System.EventHandler(this.powerShellToolStripMenuItem_Click);
		this.cMDToolStripMenuItem.Name = "cMDToolStripMenuItem";
		this.cMDToolStripMenuItem.Size = new System.Drawing.Size(151, 22);
		this.cMDToolStripMenuItem.Text = "CMD";
		this.cMDToolStripMenuItem.Click += new System.EventHandler(this.cMDToolStripMenuItem_Click);
		this.killPowerShellToolStripMenuItem.Name = "killPowerShellToolStripMenuItem";
		this.killPowerShellToolStripMenuItem.Size = new System.Drawing.Size(151, 22);
		this.killPowerShellToolStripMenuItem.Text = "Kill PowerShell";
		this.killPowerShellToolStripMenuItem.Click += new System.EventHandler(this.killPowerShellToolStripMenuItem_Click);
		this.killCmdToolStripMenuItem.Name = "killCmdToolStripMenuItem";
		this.killCmdToolStripMenuItem.Size = new System.Drawing.Size(151, 22);
		this.killCmdToolStripMenuItem.Text = "Kill Cmd";
		this.killCmdToolStripMenuItem.Click += new System.EventHandler(this.killCmdToolStripMenuItem_Click);
		this.inputModeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.legacyToolStripMenuItem, this.newToolStripMenuItem });
		this.inputModeToolStripMenuItem.Name = "inputModeToolStripMenuItem";
		this.inputModeToolStripMenuItem.Size = new System.Drawing.Size(81, 20);
		this.inputModeToolStripMenuItem.Text = "Input Mode";
		this.legacyToolStripMenuItem.Name = "legacyToolStripMenuItem";
		this.legacyToolStripMenuItem.Size = new System.Drawing.Size(111, 22);
		this.legacyToolStripMenuItem.Text = "Legacy";
		this.legacyToolStripMenuItem.Click += new System.EventHandler(this.legacyToolStripMenuItem_Click);
		this.newToolStripMenuItem.Name = "newToolStripMenuItem";
		this.newToolStripMenuItem.Size = new System.Drawing.Size(111, 22);
		this.newToolStripMenuItem.Text = "New";
		this.newToolStripMenuItem.Click += new System.EventHandler(this.newToolStripMenuItem_Click);
		this.PanelBottom.Controls.Add(this.statusStrip1);
		this.PanelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.PanelBottom.Location = new System.Drawing.Point(0, 427);
		this.PanelBottom.Name = "PanelBottom";
		this.PanelBottom.Size = new System.Drawing.Size(800, 23);
		this.PanelBottom.TabIndex = 3;
		this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.textStatus });
		this.statusStrip1.Location = new System.Drawing.Point(0, 1);
		this.statusStrip1.Name = "statusStrip1";
		this.statusStrip1.Size = new System.Drawing.Size(800, 22);
		this.statusStrip1.TabIndex = 0;
		this.statusStrip1.Text = "statusStrip1";
		this.textStatus.Name = "textStatus";
		this.textStatus.Size = new System.Drawing.Size(0, 17);
		this.panel1.Controls.Add(this.picBox);
		this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.panel1.Location = new System.Drawing.Point(0, 24);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(800, 403);
		this.panel1.TabIndex = 4;
		this.clipboardToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.getTextToolStripMenuItem, this.setTextToolStripMenuItem });
		this.clipboardToolStripMenuItem.Name = "clipboardToolStripMenuItem";
		this.clipboardToolStripMenuItem.Size = new System.Drawing.Size(71, 20);
		this.clipboardToolStripMenuItem.Text = "Clipboard";
		this.getTextToolStripMenuItem.Name = "getTextToolStripMenuItem";
		this.getTextToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
		this.getTextToolStripMenuItem.Text = "Get Text";
		this.getTextToolStripMenuItem.Click += new System.EventHandler(this.getTextToolStripMenuItem_Click);
		this.setTextToolStripMenuItem.Name = "setTextToolStripMenuItem";
		this.setTextToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
		this.setTextToolStripMenuItem.Text = "Set Text";
		this.setTextToolStripMenuItem.Click += new System.EventHandler(this.setTextToolStripMenuItem_Click);
		this.picBox.BackColor = System.Drawing.Color.FromArgb(11, 7, 17);
		this.picBox.Dock = System.Windows.Forms.DockStyle.Fill;
		this.picBox.Location = new System.Drawing.Point(0, 0);
		this.picBox.Name = "picBox";
		this.picBox.Size = new System.Drawing.Size(800, 403);
		this.picBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.picBox.TabIndex = 1;
		this.picBox.TabStop = false;
		this.picBox.OnFpsChanged += new Vnc.Server.Controls.PictureBoxEx.FpsDelegate(this.picBox_OnFpsChanged);
		this.picBox.KeyReceivied += new Vnc.Server.Controls.PictureBoxEx.KeyReceiviedDelegate(this.picBox_KeyReceivied);
		this.picBox.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.picBox_MouseDoubleClick);
		this.picBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.picBox_MouseDown);
		this.picBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.picBox_MouseMove);
		this.picBox.MouseUp += new System.Windows.Forms.MouseEventHandler(this.picBox_MouseUp);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(800, 450);
		base.Controls.Add(this.panel1);
		base.Controls.Add(this.PanelBottom);
		base.Controls.Add(this.Menu);
		base.MainMenuStrip = this.Menu;
		base.Name = "Frm_HiddenDesktop";
		base.ShowIcon = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Frm_HiddenDesktop";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Frm_HiddenDesktop_FormClosing);
		base.Load += new System.EventHandler(this.Frm_HiddenDesktop_Load);
		this.Menu.ResumeLayout(false);
		this.Menu.PerformLayout();
		this.PanelBottom.ResumeLayout(false);
		this.PanelBottom.PerformLayout();
		this.statusStrip1.ResumeLayout(false);
		this.statusStrip1.PerformLayout();
		this.panel1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.picBox).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
